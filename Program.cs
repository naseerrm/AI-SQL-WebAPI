using OpenAIConnectMyDatabase.Services;
using OpenAIConnectMyDatabase.Tools;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<TaskRepository>();
builder.Services.AddScoped<OpenAIService>();

builder.Services.AddScoped<IMcpTool, InsertTaskTool>();
//builder.Services.AddScoped<IMcpTool, ReadTasksTool>();
//builder.Services.AddScoped<IMcpTool, UpdateTaskTool>();

// Register Registry
builder.Services.AddScoped<McpToolRegistry>();

// Register OpenAI Agent
builder.Services.AddScoped<OpenAiMcpService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
