var builder = DistributedApplication.CreateBuilder(args);

// Add Redis resource với port khác để tránh conflict
var redis = builder.AddRedis("redis", port: 6380);

// Add API service và reference đến Redis với OTLP endpoint configuration
var apiService = builder.AddProject<Projects.ApiService>("apiservice")
    .WithReference(redis)
    .WithEnvironment("OTEL_EXPORTER_OTLP_ENDPOINT", "http://localhost:18889");

// Add Frontend service và reference đến API
var frontend = builder.AddProject<Projects.WebFrontend>("frontend")
    .WithReference(apiService);

await builder.Build().RunAsync();
