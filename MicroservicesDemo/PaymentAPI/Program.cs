using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();

// 配置 OpenTelemetry
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("payment-service"))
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

app.MapGet("/", () => "Payment Service is running");

app.MapPost("/api/payment/process", async (PaymentRequest request, IHttpClientFactory factory) =>
{
    // 1. Check inventory
    var client = factory.CreateClient();
    var inventoryUrl = $"http://localhost:5003/api/inventory/check?productId={request.ProductId}";
    var inventoryResponse = await client.GetAsync(inventoryUrl);
    var inventoryData = await inventoryResponse.Content.ReadAsStringAsync();
    
    // 2. Process payment
    await Task.Delay(100);
    
    return Results.Ok(new
    {
        PaymentId = Guid.NewGuid().ToString(),
        Amount = request.Amount,
        Status = "Success",
        InventoryCheck = inventoryData,
        Service = "payment-service",
        Timestamp = DateTime.UtcNow
    });
});

app.Run("http://localhost:5002");

record PaymentRequest(string ProductId, decimal Amount);
