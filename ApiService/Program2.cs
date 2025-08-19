using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using StackExchange.Redis;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Logs;
using OpenTelemetry;
using System.Diagnostics;

// Activity source cho manual tracing
var activitySource = new ActivitySource("ApiService");

var builder = WebApplication.CreateBuilder(args);

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add OpenTelemetry tracing
builder.Services.AddOpenTelemetry()
    .WithTracing(tracerProviderBuilder =>
    {
        tracerProviderBuilder
            .SetResourceBuilder(ResourceBuilder.CreateDefault()
                .AddService("ApiService", "1.0.0"))
            .AddAspNetCoreInstrumentation(options =>
            {
                options.RecordException = true;
            })
            .AddHttpClientInstrumentation()
            .AddSource("ApiService");

        // Export to OTLP endpoint (Aspire dashboard)
        tracerProviderBuilder.AddOtlpExporter(options =>
        {
            // Aspire thường inject OTEL_EXPORTER_OTLP_ENDPOINT
            var otlpEndpoint = builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"];
            if (!string.IsNullOrEmpty(otlpEndpoint))
            {
                options.Endpoint = new Uri(otlpEndpoint);
                Console.WriteLine($"Using OTLP endpoint from config: {otlpEndpoint}");
            }
            else
            {
                // Default Aspire OTLP endpoint
                options.Endpoint = new Uri("http://localhost:18889");
                Console.WriteLine("Using default OTLP endpoint: http://localhost:18889");
            }

            options.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
        });
    });

// Configure Redis with connection string from Aspire
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var loggerFactory = sp.GetRequiredService<ILoggerFactory>();
    var logger = loggerFactory.CreateLogger("Redis");

    try
    {
        var connectionString = builder.Configuration.GetConnectionString("redis");
        logger.LogInformation("Redis connection string found");

        if (string.IsNullOrEmpty(connectionString))
        {
            logger.LogWarning("Redis connection string is null or empty");
            throw new InvalidOperationException("Redis connection string not found");
        }

        var config = ConfigurationOptions.Parse(connectionString);
        config.AbortOnConnectFail = false;

        var multiplexer = ConnectionMultiplexer.Connect(config);
        logger.LogInformation("Redis connection established successfully");
        return multiplexer;
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to connect to Redis: {Error}", ex.Message);
        throw;
    }
});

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

// API endpoints
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", (ILoggerFactory loggerFactory) =>
{
    using var activity = activitySource.StartActivity("GetWeatherForecast");
    var logger = loggerFactory.CreateLogger("WeatherAPI");

    activity?.SetTag("endpoint", "/weatherforecast");
    logger.LogInformation("WeatherForecast endpoint called");

    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();

    activity?.SetTag("forecast.count", forecast.Length);
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

// Debug endpoint để xem configuration
app.MapGet("/debug/config", (IConfiguration config, ILoggerFactory loggerFactory) =>
{
    using var activity = activitySource.StartActivity("DebugConfig");
    var logger = loggerFactory.CreateLogger("Debug");

    logger.LogInformation("Debug config endpoint called");

    var debugInfo = new
    {
        Environment = app.Environment.EnvironmentName,
        OTEL_EXPORTER_OTLP_ENDPOINT = config["OTEL_EXPORTER_OTLP_ENDPOINT"] ?? "not set",
        ASPNETCORE_ENVIRONMENT = config["ASPNETCORE_ENVIRONMENT"] ?? "not set",
        RedisConnectionString = config.GetConnectionString("redis") != null ? "configured" : "not configured"
    };

    return debugInfo;
})
.WithName("DebugConfig")
.WithOpenApi();

// Redis test endpoint
app.MapGet("/redis-test", async (IConnectionMultiplexer redis, ILoggerFactory loggerFactory) =>
{
    using var activity = activitySource.StartActivity("RedisTest");
    var logger = loggerFactory.CreateLogger("Redis");

    try
    {
        var database = redis.GetDatabase();
        var key = $"test-key-{DateTime.Now:HHmmss}";
        var value = "hello from redis";

        activity?.SetTag("redis.operation", "SET");
        activity?.SetTag("redis.key", key);

        await database.StringSetAsync(key, value, TimeSpan.FromMinutes(5));
        var retrievedValue = await database.StringGetAsync(key);

        activity?.SetTag("redis.value", retrievedValue.ToString());

        var result = new
        {
            Key = key,
            OriginalValue = value,
            RetrievedValue = retrievedValue.ToString(),
            Success = true,
            Timestamp = DateTime.UtcNow
        };

        logger.LogInformation("Redis test completed successfully");
        return result;
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Redis test failed: {Error}", ex.Message);
        activity?.SetTag("error", ex.Message);
        return new { Error = ex.Message, Success = false, Timestamp = DateTime.UtcNow };
    }
})
.WithName("RedisTest")
.WithOpenApi();

await app.RunAsync();

public record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
