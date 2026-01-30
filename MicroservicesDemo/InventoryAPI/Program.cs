using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

// 配置 OpenTelemetry
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("inventory-service"))
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .SetSampler(new TraceIdRatioBasedSampler(1.0))
            .AddOtlpExporter(opt =>
            {
                opt.Endpoint = new Uri("http://localhost:4317");
            });
    });

var app = builder.Build();

app.MapGet("/", () => "Inventory Service is running");

app.MapGet("/api/inventory/check", async (string productId) =>
{
    // Simulate inventory check
    await Task.Delay(50);
    var stock = Random.Shared.Next(0, 100);
    
    return Results.Ok(new
    {
        ProductId = productId,
        Stock = stock,
        Available = stock > 0,
        Service = "inventory-service",
        Timestamp = DateTime.UtcNow
    });
});

app.Run("http://localhost:5003");
