using Microsoft.EntityFrameworkCore;
using TodoApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Read environment variables
builder.Configuration.AddEnvironmentVariables();

// Build the connection string
string connectionString;

// Try to get the connection string from environment variable first
var envConnectionString = builder.Configuration["CONNECTION_STRING"];
if (!string.IsNullOrEmpty(envConnectionString))
{
    connectionString = envConnectionString;
}
else
{
    // Fallback: read from appsettings.json and replace placeholders safely
    var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection") ?? "";
    connectionString = defaultConnection
        .Replace("${DB_SERVER}", builder.Configuration["DB_SERVER"] ?? "localhost")
        .Replace("${DB_NAME}", builder.Configuration["DB_NAME"] ?? "TodoDb")
        .Replace("${DB_USER}", builder.Configuration["DB_USER"] ?? "sa")
        .Replace("${DB_PASSWORD}", builder.Configuration["DB_PASSWORD"] ?? "Your_password123");
}

// Add services
builder.Services.AddControllers();
builder.Services.AddDbContext<TodoContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
