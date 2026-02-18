using OpenAIConnectMyDatabase.Tools;

namespace OpenAIConnectMyDatabase.Services
{
    public class McpToolRegistry
    {
        private readonly Dictionary<string, IMcpTool> _tools;

        public McpToolRegistry(IEnumerable<IMcpTool> tools)
        {
            _tools = tools.ToDictionary(t => t.Name, t => t);
        }

        public IEnumerable<IMcpTool> GetTools() => _tools.Values;

        public async Task<object> ExecuteAsync(string name, Dictionary<string, object> args)
        {
            if (_tools.TryGetValue(name, out var tool))
                return await tool.ExecuteAsync(args);

            return new { error = "Tool not found" };
        }
    }

}
