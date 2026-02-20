using Microsoft.EntityFrameworkCore;
using DataManagement.Infrastructure.Data;
using DataManagement.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? 
                      "Server=localhost;Database=DataManagement;Integrated Security=true;TrustServerCertificate=true;MultipleActiveResultSets=true";

// Add Infrastructure services (includes DbContext and Repositories)
builder.Services.AddInfrastructure(connectionString);

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowDesktopApp", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add controllers with JSON options for camelCase
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Simple health check endpoint - add this early
app.MapGet("/api/health", () => "API is running");

// Optimize database initialization - make it faster
using (var scope = app.Services.CreateScope())
{
    try
    {
        var context = scope.ServiceProvider.GetRequiredService<DataManagementDbContext>();
        // Just check if we can connect, don't auto-create
        var canConnect = context.Database.CanConnect();
        
        if (canConnect)
        {
            Console.WriteLine("✅ Database connection verified");
        }
        else
        {
            Console.WriteLine("⚠️ Database connection failed - will use in-memory fallback");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️ Database check failed: {ex.Message}");
        // Don't crash the app, just continue
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Use CORS
app.UseCors("AllowDesktopApp");

// Add a database connectivity test endpoint
app.MapGet("/api/dbtest", async (DataManagementDbContext context) =>
{
    try
    {
        var canConnect = await context.Database.CanConnectAsync();
        return Results.Json(new { DatabaseConnected = canConnect, Message = canConnect ? "Database connection successful" : "Database connection failed" });
    }
    catch (Exception ex)
    {
        return Results.Json(new { DatabaseConnected = false, Message = ex.Message, Error = ex.ToString() });
    }
});

// Add API controllers
app.MapControllers();

app.Run();
