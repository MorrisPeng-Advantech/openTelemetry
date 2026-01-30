using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Volo.Abp.AspNetCore.Mvc;

namespace AbpOtelDemo.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ApiCController : AbpController
{
    private readonly ILogger<ApiCController> _logger;

    public ApiCController(ILogger<ApiCController> logger)
    {
        _logger = logger;
    }

    [HttpGet("finalize")]
    public async Task<IActionResult> Finalize([FromQuery] string userId)
    {
        _logger.LogInformation("API-C: Finalizing request for user {UserId}", userId);

        // Simulate database operation or other processing
        await Task.Delay(150);

        _logger.LogInformation("API-C: Request finalized successfully");

        return Ok(new
        {
            Message = "API-C: Request finalized",
            UserId = userId,
            ProcessingTime = "150ms",
            Timestamp = DateTime.UtcNow,
            Status = "Success",
            Result = new
            {
                OrderId = Guid.NewGuid(),
                Amount = 99.99m,
                Currency = "USD"
            }
        });
    }

    [HttpGet("info")]
    public IActionResult GetInfo()
    {
        return Ok(new
        {
            Api = "API-C",
            Description = "Final endpoint - performs final processing",
            Endpoint = "/api/ApiC/finalize"
        });
    }
}
