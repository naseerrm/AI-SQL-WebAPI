using Microsoft.Data.SqlClient;

public class TaskRepository
{
    private readonly string _connectionString;

    public TaskRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection");
    }

    public async Task<object> ReadTasksAsync()
    {
        var list = new List<object>();

        using SqlConnection conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using SqlCommand cmd = new SqlCommand("SELECT * FROM Tasks", conn);
        using SqlDataReader reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(new
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1)
            });
        }

        return list;
    }

    public async Task<object> InsertTaskAsync(string title)
    {
        using SqlConnection conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using SqlCommand cmd = new SqlCommand("INSERT INTO Tasks (Title) VALUES (@title)", conn);
        cmd.Parameters.AddWithValue("@title", title);

        await cmd.ExecuteNonQueryAsync();

        return new { status = "inserted" };
    }

    public async Task<object> DeleteTaskAsync(int taskId)
    {
        using SqlConnection conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using SqlCommand cmd = new SqlCommand("DELETE FROM Tasks WHERE Id=@id", conn);
        cmd.Parameters.AddWithValue("@id", taskId);

        await cmd.ExecuteNonQueryAsync();

        return new { status = "deleted" };
    }
}
