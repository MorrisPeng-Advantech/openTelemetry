using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Text.Json;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();

// 配置 OpenTelemetry
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("order-service"))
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

app.MapGet("/", () => "Order Service is running");

app.MapPost("/api/orders/create", async (OrderRequest request, IHttpClientFactory factory) =>
{
    // 1. Create order
    var orderId = Guid.NewGuid().ToString();
    await Task.Delay(50);
    
    // 2. Call payment service
    var client = factory.CreateClient();
    var paymentRequest = new 
    { 
        ProductId = request.ProductId, 
        Amount = request.Amount 
    };
    
    var json = JsonSerializer.Serialize(paymentRequest);
    var content = new StringContent(json, Encoding.UTF8, "application/json");
    
    var paymentResponse = await client.PostAsync(
        "http://localhost:5002/api/payment/process", 
        content
    );
    var paymentData = await paymentResponse.Content.ReadAsStringAsync();
    
    return Results.Ok(new
    {
        OrderId = orderId,
        UserId = request.UserId,
        ProductId = request.ProductId,
        Amount = request.Amount,
        Status = "Created",
        PaymentResult = paymentData,
        Service = "order-service",
        Timestamp = DateTime.UtcNow
    });
});

app.Run("http://localhost:5001");

record OrderRequest(string UserId, string ProductId, decimal Amount);
