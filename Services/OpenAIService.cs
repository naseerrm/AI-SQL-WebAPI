using Azure.AI.OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using Newtonsoft.Json;

public class OpenAIService
{
    private readonly ChatClient _chatClient;
    private readonly TaskRepository _repo;

    public OpenAIService(IConfiguration config, TaskRepository repo)
    {
        var endpoint = new Uri(config["AzureOpenAI:Endpoint"]);
        var key = config["AzureOpenAI:ApiKey"];
        var deployment = config["AzureOpenAI:ChatDeploymentName"];

        var client = new AzureOpenAIClient(
            endpoint,
            new ApiKeyCredential(key)
        );

        _chatClient = client.GetChatClient(deployment);
        _repo = repo;
    }

    public async Task<object> ChatAsync(string userMessage)
    {
        var tools = new List<ChatTool>
        {
            ChatTool.CreateFunctionTool(
                functionName: "read_tasks",
                functionDescription: "Read all tasks",
                functionParameters: BinaryData.FromObjectAsJson(new
                {
                    type = "object",
                    properties = new { }
                })
            ),

            ChatTool.CreateFunctionTool(
                functionName: "insert_task",
                functionDescription: "Insert a new task",
                functionParameters: BinaryData.FromObjectAsJson(new
                {
                    type = "object",
                    properties = new
                    {
                        title = new { type = "string" }
                    },
                    required = new[] { "title" }
                })
            ),
            ChatTool.CreateFunctionTool(
                functionName:"delete_task",
                functionDescription: "Delete a task",
                functionParameters : BinaryData.FromObjectAsJson(new
                {
                    type = "object",
                    properties = new
                    {
                        task_id = new { type = "integer" }
                    },
                     required = new[] { "task_id" }
                })
                )
        };

        var messages = new List<ChatMessage>
        {
            new UserChatMessage(userMessage)
        };

        var options = new ChatCompletionOptions();

        foreach (var tool in tools)
        {
            options.Tools.Add(tool);
        }

        var response = await _chatClient.CompleteChatAsync(messages, options);

        var completion = response.Value;

        if (completion.ToolCalls.Count > 0)
        {
            var toolCall = completion.ToolCalls[0];

            var functionName = toolCall.FunctionName;
            var args = JsonConvert.DeserializeObject<Dictionary<string, object>>(
                toolCall.FunctionArguments.ToString()
            );

            return functionName switch
            {
                "read_tasks" => await _repo.ReadTasksAsync(),
                "insert_task" => await _repo.InsertTaskAsync(args["title"].ToString()),
                "delete_task" => await _repo.DeleteTaskAsync(Convert.ToInt16(args["task_id"])),
                _ => new { error = "Unknown tool" }
            };
        }

        return new
        {
            message = completion.Content[0].Text
        };
    }
}
