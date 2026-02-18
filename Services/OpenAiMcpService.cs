using Azure.AI.OpenAI;
using Newtonsoft.Json;
using OpenAI.Chat;
using OpenAIConnectMyDatabase.Services;
using System.ClientModel;

public class OpenAiMcpService
{
    private readonly ChatClient _chatClient;
    private readonly McpToolRegistry _registry;

    public OpenAiMcpService(IConfiguration config, McpToolRegistry registry)
    {
        var endpoint = new Uri(config["AzureOpenAI:Endpoint"]);
        var key = config["AzureOpenAI:ApiKey"];
        var deployment = config["AzureOpenAI:ChatDeploymentName"];

        var client = new AzureOpenAIClient(endpoint, new ApiKeyCredential(key));
        _chatClient = client.GetChatClient(deployment);
        _registry = registry;
    }

    public async Task<object> ProcessAsync(string userMessage)
    {
        var messages = new List<ChatMessage>
        {
            new UserChatMessage(userMessage)
        };

        var options = new ChatCompletionOptions();

        // Convert MCP tools → OpenAI tools
        foreach (var tool in _registry.GetTools())
        {
            options.Tools.Add(
                ChatTool.CreateFunctionTool(
                    tool.Name,
                    tool.Description,
                    BinaryData.FromObjectAsJson(tool.GetSchema())
                )
            );
        }

        var response = await _chatClient.CompleteChatAsync(messages, options);
        var completion = response.Value;

        if (completion.ToolCalls.Count > 0)
        {
            var toolCall = completion.ToolCalls[0];

            var args = JsonConvert.DeserializeObject<Dictionary<string, object>>(
                toolCall.FunctionArguments.ToString()
            );

            var result = await _registry.ExecuteAsync(
                toolCall.FunctionName,
                args
            );

            return new
            {
                toolExecuted = toolCall.FunctionName,
                result
            };
        }

        return new
        {
            message = completion.Content[0].Text
        };
    }
}
