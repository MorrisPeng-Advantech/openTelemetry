using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Volo.Abp.AspNetCore.Mvc;

namespace AbpOtelDemo.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomSpanController : AbpController
{
    private readonly ILogger<CustomSpanController> _logger;
    private static readonly ActivitySource ActivitySource = new("AbpOtelDemo.CustomSpan", "1.0.0");

    public CustomSpanController(ILogger<CustomSpanController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Demonstrates complete custom Span functionality
    /// </summary>
    [HttpGet("order-processing")]
    public async Task<IActionResult> ProcessOrder([FromQuery] string userId, [FromQuery] string orderId)
    {
        using var activity = ActivitySource.StartActivity("ProcessOrder", ActivityKind.Internal);
        activity?.SetTag("user.id", userId);
        activity?.SetTag("order.id", orderId);
        activity?.SetTag("operation.type", "order-processing");

        _logger.LogInformation("Starting order processing: UserId={UserId}, OrderId={OrderId}", userId, orderId);

        try
        {
            // 1. Validate order
            var validationResult = await ValidateOrder(orderId);
            activity?.SetTag("validation.result", validationResult);

            // 2. Calculate price
            var price = await CalculatePrice(orderId);
            activity?.SetTag("order.price", price);

            // 3. Process payment
            var paymentResult = await ProcessPayment(userId, price);
            activity?.SetTag("payment.status", paymentResult);

            // 4. Update inventory
            await UpdateInventory(orderId);

            // 5. Send notification
            await SendNotification(userId, orderId);

            activity?.SetTag("order.status", "completed");
            activity?.SetStatus(ActivityStatusCode.Ok, "Order processed successfully");

            return Ok(new
            {
                Message = "Order processing completed",
                UserId = userId,
                OrderId = orderId,
                Price = price,
                Status = "Success",
                Timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            activity?.SetTag("error", true);
            activity?.SetTag("error.message", ex.Message);
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            
            _logger.LogError(ex, "Order processing failed: {OrderId}", orderId);
            throw;
        }
    }

    /// <summary>
    /// Validate order - Custom Span
    /// </summary>
    private async Task<string> ValidateOrder(string orderId)
    {
        using var activity = ActivitySource.StartActivity("ValidateOrder", ActivityKind.Internal);
        activity?.SetTag("order.id", orderId);

        _logger.LogInformation("Validating order: {OrderId}", orderId);

        // Simulate validation logic
        await Task.Delay(50);

        // Add custom event
        activity?.AddEvent(new ActivityEvent("Order validation started"));
        
        var isValid = !string.IsNullOrEmpty(orderId);
        
        if (isValid)
        {
            activity?.AddEvent(new ActivityEvent("Order validation passed", 
                tags: new ActivityTagsCollection { { "validation.details", "Order format correct" } }));
            activity?.SetTag("validation.passed", true);
        }
        else
        {
            activity?.AddEvent(new ActivityEvent("Order validation failed"));
            activity?.SetTag("validation.passed", false);
        }

        return isValid ? "Valid" : "Invalid";
    }

    /// <summary>
    /// Calculate price - Nested Span
    /// </summary>
    private async Task<decimal> CalculatePrice(string orderId)
    {
        using var activity = ActivitySource.StartActivity("CalculatePrice", ActivityKind.Internal);
        activity?.SetTag("order.id", orderId);

        _logger.LogInformation("Calculating order price: {OrderId}", orderId);

        // Child Span 1: Query product price
        decimal basePrice;
        using (var queryActivity = ActivitySource.StartActivity("QueryProductPrice", ActivityKind.Internal))
        {
            queryActivity?.SetTag("database.operation", "query");
            queryActivity?.SetTag("database.table", "products");
            await Task.Delay(30);
            basePrice = 99.99m;
            queryActivity?.SetTag("product.base_price", basePrice);
        }

        // Child Span 2: Calculate discount
        decimal discount;
        using (var discountActivity = ActivitySource.StartActivity("CalculateDiscount", ActivityKind.Internal))
        {
            discountActivity?.SetTag("discount.type", "user-level");
            await Task.Delay(20);
            discount = 10.00m;
            discountActivity?.SetTag("discount.amount", discount);
            discountActivity?.AddEvent(new ActivityEvent("User discount applied"));
        }

        // Child Span 3: Calculate tax
        decimal tax;
        using (var taxActivity = ActivitySource.StartActivity("CalculateTax", ActivityKind.Internal))
        {
            taxActivity?.SetTag("tax.region", "US-CA");
            await Task.Delay(15);
            tax = (basePrice - discount) * 0.08m;
            taxActivity?.SetTag("tax.rate", 0.08);
            taxActivity?.SetTag("tax.amount", tax);
        }

        var finalPrice = basePrice - discount + tax;
        activity?.SetTag("price.final", finalPrice);
        activity?.SetTag("price.breakdown", $"Base:{basePrice}, Discount:-{discount}, Tax:+{tax}");

        return finalPrice;
    }

    /// <summary>
    /// Process payment - Span with retry logic
    /// </summary>
    private async Task<string> ProcessPayment(string userId, decimal amount)
    {
        using var activity = ActivitySource.StartActivity("ProcessPayment", ActivityKind.Internal);
        activity?.SetTag("user.id", userId);
        activity?.SetTag("payment.amount", amount);
        activity?.SetTag("payment.currency", "USD");

        _logger.LogInformation("Processing payment: UserId={UserId}, Amount={Amount}", userId, amount);

        int retryCount = 0;
        int maxRetries = 2;

        while (retryCount <= maxRetries)
        {
            using var attemptActivity = ActivitySource.StartActivity($"PaymentAttempt_{retryCount + 1}", ActivityKind.Internal);
            attemptActivity?.SetTag("attempt.number", retryCount + 1);

            try
            {
                // Simulate payment processing
                await Task.Delay(80);

                // Simulate occasional failure
                if (retryCount < 1 && new Random().Next(0, 3) == 0)
                {
                    throw new Exception("Payment gateway temporarily unavailable");
                }

                attemptActivity?.SetTag("payment.status", "success");
                attemptActivity?.AddEvent(new ActivityEvent("Payment successful"));
                activity?.SetTag("payment.result", "success");
                activity?.SetTag("payment.transaction_id", Guid.NewGuid().ToString());
                
                return "Success";
            }
            catch (Exception ex)
            {
                retryCount++;
                attemptActivity?.SetTag("payment.status", "failed");
                attemptActivity?.SetTag("error.message", ex.Message);
                attemptActivity?.AddEvent(new ActivityEvent("Payment failed, preparing to retry"));

                if (retryCount > maxRetries)
                {
                    activity?.SetTag("payment.result", "failed");
                    activity?.SetStatus(ActivityStatusCode.Error, "Payment failed, max retries reached");
                    throw;
                }

                await Task.Delay(100); // Retry delay
            }
        }

        return "Failed";
    }

    /// <summary>
    /// Update inventory - Span with metadata
    /// </summary>
    private async Task UpdateInventory(string orderId)
    {
        using var activity = ActivitySource.StartActivity("UpdateInventory", ActivityKind.Internal);
        activity?.SetTag("order.id", orderId);
        activity?.SetTag("inventory.operation", "decrement");

        _logger.LogInformation("Updating inventory: {OrderId}", orderId);

        // Simulate database update
        using (var dbActivity = ActivitySource.StartActivity("DatabaseUpdate", ActivityKind.Client))
        {
            dbActivity?.SetTag("db.system", "sqlite");
            dbActivity?.SetTag("db.operation", "update");
            dbActivity?.SetTag("db.table", "inventory");
            dbActivity?.SetTag("db.statement", "UPDATE inventory SET quantity = quantity - 1 WHERE product_id = ?");
            
            await Task.Delay(40);
            
            dbActivity?.SetTag("db.rows_affected", 1);
            dbActivity?.AddEvent(new ActivityEvent("Database update completed"));
        }

        activity?.SetTag("inventory.updated", true);
    }

    /// <summary>
    /// Send notification - External service Span
    /// </summary>
    private async Task SendNotification(string userId, string orderId)
    {
        using var activity = ActivitySource.StartActivity("SendNotification", ActivityKind.Producer);
        activity?.SetTag("messaging.system", "email");
        activity?.SetTag("messaging.destination", "order-notifications");
        activity?.SetTag("user.id", userId);
        activity?.SetTag("order.id", orderId);

        _logger.LogInformation("Sending notification: UserId={UserId}, OrderId={OrderId}", userId, orderId);

        // Simulate email sending
        using (var emailActivity = ActivitySource.StartActivity("SendEmail", ActivityKind.Client))
        {
            emailActivity?.SetTag("email.provider", "smtp");
            emailActivity?.SetTag("email.recipient", $"{userId}@example.com");
            emailActivity?.SetTag("email.subject", $"Order Confirmation - {orderId}");
            
            await Task.Delay(60);
            
            emailActivity?.SetTag("email.sent", true);
            emailActivity?.AddEvent(new ActivityEvent("Email sent successfully"));
        }

        activity?.SetTag("notification.sent", true);
    }

    /// <summary>
    /// Get API information
    /// </summary>
    [HttpGet("info")]
    public IActionResult GetInfo()
    {
        return Ok(new
        {
            Api = "CustomSpan",
            Description = "Demonstrates custom OpenTelemetry Span functionality",
            Features = new[]
            {
                "Manual Span creation",
                "Nested Spans",
                "Custom tags and events",
                "Error handling and status",
                "Retry logic tracking"
            },
            Endpoint = "/api/CustomSpan/order-processing?userId=<UserID>&orderId=<OrderID>"
        });
    }
}
