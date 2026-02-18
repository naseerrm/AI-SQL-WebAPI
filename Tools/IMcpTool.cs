namespace OpenAIConnectMyDatabase.Tools
{
    public interface IMcpTool
    {
        string Name { get; }
        string Description { get; }
        object GetSchema();
        Task<object> ExecuteAsync(Dictionary<string, object> args);
    }

}
