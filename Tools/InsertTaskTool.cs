namespace OpenAIConnectMyDatabase.Tools
{
    public class InsertTaskTool : IMcpTool
    {
        private readonly TaskRepository _repo;

        public InsertTaskTool(TaskRepository repo)
        {
            _repo = repo;
        }

        public string Name => "insert_task";
        public string Description => "Insert a new task";

        public object GetSchema() => new
        {
            type = "object",
            properties = new
            {
                title = new { type = "string" }
            },
            required = new[] { "title" }
        };

        public async Task<object> ExecuteAsync(Dictionary<string, object> args)
        {
            return await _repo.InsertTaskAsync(args["title"].ToString());
        }
    }

}
