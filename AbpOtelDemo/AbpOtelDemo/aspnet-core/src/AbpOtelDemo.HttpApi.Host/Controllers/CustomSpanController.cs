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
    /// 演示完整的自定义 Span 功能
    /// </summary>
    [HttpGet("order-processing")]
    public async Task<IActionResult> ProcessOrder([FromQuery] string userId, [FromQuery] string orderId)
    {
        using var activity = ActivitySource.StartActivity("ProcessOrder", ActivityKind.Internal);
        activity?.SetTag("user.id", userId);
        activity?.SetTag("order.id", orderId);
        activity?.SetTag("operation.type", "order-processing");

        _logger.LogInformation("开始处理订单: UserId={UserId}, OrderId={OrderId}", userId, orderId);

        try
        {
            // 1. 验证订单
            var validationResult = await ValidateOrder(orderId);
            activity?.SetTag("validation.result", validationResult);

            // 2. 计算价格
            var price = await CalculatePrice(orderId);
            activity?.SetTag("order.price", price);

            // 3. 处理支付
            var paymentResult = await ProcessPayment(userId, price);
            activity?.SetTag("payment.status", paymentResult);

            // 4. 更新库存
            await UpdateInventory(orderId);

            // 5. 发送通知
            await SendNotification(userId, orderId);

            activity?.SetTag("order.status", "completed");
            activity?.SetStatus(ActivityStatusCode.Ok, "订单处理成功");

            return Ok(new
            {
                Message = "订单处理完成",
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
            
            _logger.LogError(ex, "订单处理失败: {OrderId}", orderId);
            throw;
        }
    }

    /// <summary>
    /// 验证订单 - 自定义 Span
    /// </summary>
    private async Task<string> ValidateOrder(string orderId)
    {
        using var activity = ActivitySource.StartActivity("ValidateOrder", ActivityKind.Internal);
        activity?.SetTag("order.id", orderId);

        _logger.LogInformation("验证订单: {OrderId}", orderId);

        // 模拟验证逻辑
        await Task.Delay(50);

        // 添加自定义事件
        activity?.AddEvent(new ActivityEvent("订单验证开始"));
        
        var isValid = !string.IsNullOrEmpty(orderId);
        
        if (isValid)
        {
            activity?.AddEvent(new ActivityEvent("订单验证通过", 
                tags: new ActivityTagsCollection { { "validation.details", "订单格式正确" } }));
            activity?.SetTag("validation.passed", true);
        }
        else
        {
            activity?.AddEvent(new ActivityEvent("订单验证失败"));
            activity?.SetTag("validation.passed", false);
        }

        return isValid ? "Valid" : "Invalid";
    }

    /// <summary>
    /// 计算价格 - 嵌套 Span
    /// </summary>
    private async Task<decimal> CalculatePrice(string orderId)
    {
        using var activity = ActivitySource.StartActivity("CalculatePrice", ActivityKind.Internal);
        activity?.SetTag("order.id", orderId);

        _logger.LogInformation("计算订单价格: {OrderId}", orderId);

        // 子 Span 1: 查询商品价格
        decimal basePrice;
        using (var queryActivity = ActivitySource.StartActivity("QueryProductPrice", ActivityKind.Internal))
        {
            queryActivity?.SetTag("database.operation", "query");
            queryActivity?.SetTag("database.table", "products");
            await Task.Delay(30);
            basePrice = 99.99m;
            queryActivity?.SetTag("product.base_price", basePrice);
        }

        // 子 Span 2: 计算折扣
        decimal discount;
        using (var discountActivity = ActivitySource.StartActivity("CalculateDiscount", ActivityKind.Internal))
        {
            discountActivity?.SetTag("discount.type", "user-level");
            await Task.Delay(20);
            discount = 10.00m;
            discountActivity?.SetTag("discount.amount", discount);
            discountActivity?.AddEvent(new ActivityEvent("应用用户折扣"));
        }

        // 子 Span 3: 计算税费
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
    /// 处理支付 - 带重试的 Span
    /// </summary>
    private async Task<string> ProcessPayment(string userId, decimal amount)
    {
        using var activity = ActivitySource.StartActivity("ProcessPayment", ActivityKind.Internal);
        activity?.SetTag("user.id", userId);
        activity?.SetTag("payment.amount", amount);
        activity?.SetTag("payment.currency", "USD");

        _logger.LogInformation("处理支付: UserId={UserId}, Amount={Amount}", userId, amount);

        int retryCount = 0;
        int maxRetries = 2;

        while (retryCount <= maxRetries)
        {
            using var attemptActivity = ActivitySource.StartActivity($"PaymentAttempt_{retryCount + 1}", ActivityKind.Internal);
            attemptActivity?.SetTag("attempt.number", retryCount + 1);

            try
            {
                // 模拟支付处理
                await Task.Delay(80);

                // 模拟偶尔失败
                if (retryCount < 1 && new Random().Next(0, 3) == 0)
                {
                    throw new Exception("支付网关暂时不可用");
                }

                attemptActivity?.SetTag("payment.status", "success");
                attemptActivity?.AddEvent(new ActivityEvent("支付成功"));
                activity?.SetTag("payment.result", "success");
                activity?.SetTag("payment.transaction_id", Guid.NewGuid().ToString());
                
                return "Success";
            }
            catch (Exception ex)
            {
                retryCount++;
                attemptActivity?.SetTag("payment.status", "failed");
                attemptActivity?.SetTag("error.message", ex.Message);
                attemptActivity?.AddEvent(new ActivityEvent("支付失败，准备重试"));

                if (retryCount > maxRetries)
                {
                    activity?.SetTag("payment.result", "failed");
                    activity?.SetStatus(ActivityStatusCode.Error, "支付失败，已达最大重试次数");
                    throw;
                }

                await Task.Delay(100); // 重试延迟
            }
        }

        return "Failed";
    }

    /// <summary>
    /// 更新库存 - 带元数据的 Span
    /// </summary>
    private async Task UpdateInventory(string orderId)
    {
        using var activity = ActivitySource.StartActivity("UpdateInventory", ActivityKind.Internal);
        activity?.SetTag("order.id", orderId);
        activity?.SetTag("inventory.operation", "decrement");

        _logger.LogInformation("更新库存: {OrderId}", orderId);

        // 模拟数据库更新
        using (var dbActivity = ActivitySource.StartActivity("DatabaseUpdate", ActivityKind.Client))
        {
            dbActivity?.SetTag("db.system", "sqlite");
            dbActivity?.SetTag("db.operation", "update");
            dbActivity?.SetTag("db.table", "inventory");
            dbActivity?.SetTag("db.statement", "UPDATE inventory SET quantity = quantity - 1 WHERE product_id = ?");
            
            await Task.Delay(40);
            
            dbActivity?.SetTag("db.rows_affected", 1);
            dbActivity?.AddEvent(new ActivityEvent("数据库更新完成"));
        }

        activity?.SetTag("inventory.updated", true);
    }

    /// <summary>
    /// 发送通知 - 外部服务 Span
    /// </summary>
    private async Task SendNotification(string userId, string orderId)
    {
        using var activity = ActivitySource.StartActivity("SendNotification", ActivityKind.Producer);
        activity?.SetTag("messaging.system", "email");
        activity?.SetTag("messaging.destination", "order-notifications");
        activity?.SetTag("user.id", userId);
        activity?.SetTag("order.id", orderId);

        _logger.LogInformation("发送通知: UserId={UserId}, OrderId={OrderId}", userId, orderId);

        // 模拟邮件发送
        using (var emailActivity = ActivitySource.StartActivity("SendEmail", ActivityKind.Client))
        {
            emailActivity?.SetTag("email.provider", "smtp");
            emailActivity?.SetTag("email.recipient", $"{userId}@example.com");
            emailActivity?.SetTag("email.subject", $"订单确认 - {orderId}");
            
            await Task.Delay(60);
            
            emailActivity?.SetTag("email.sent", true);
            emailActivity?.AddEvent(new ActivityEvent("邮件发送成功"));
        }

        activity?.SetTag("notification.sent", true);
    }

    /// <summary>
    /// 获取 API 信息
    /// </summary>
    [HttpGet("info")]
    public IActionResult GetInfo()
    {
        return Ok(new
        {
            Api = "CustomSpan",
            Description = "演示自定义 OpenTelemetry Span 功能",
            Features = new[]
            {
                "手动创建 Span",
                "嵌套 Span",
                "自定义标签和事件",
                "错误处理和状态",
                "重试逻辑追踪"
            },
            Endpoint = "/api/CustomSpan/order-processing?userId=<用户ID>&orderId=<订单ID>"
        });
    }
}
