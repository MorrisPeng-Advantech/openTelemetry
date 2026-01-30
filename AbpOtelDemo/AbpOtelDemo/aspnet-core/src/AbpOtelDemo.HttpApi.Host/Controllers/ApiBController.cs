using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Volo.Abp.AspNetCore.Mvc;

namespace AbpOtelDemo.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ApiBController : AbpController
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ApiBController> _logger;

    public ApiBController(
        IHttpClientFactory httpClientFactory,
        ILogger<ApiBController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet("process")]
    public async Task<IActionResult> Process([FromQuery] string userId)
    {
        _logger.LogInformation("API-B: Processing request for user {UserId}", userId);

        // Simulate some processing time
        await Task.Delay(100);

        try
        {
            // API B calls API C
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:44368/api/ApiC/finalize?userId=" + userId);
            
            var result = await response.Content.ReadAsStringAsync();
            
            _logger.LogInformation("API-B: Received response from API-C");

            return Ok(new
            {
                Message = "API-B: Processing completed",
                UserId = userId,
                ProcessingTime = "100ms",
                Timestamp = DateTime.UtcNow,
                ResponseFromC = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "API-B: Error processing request");
            throw;
        }
    }

    [HttpGet("info")]
    public IActionResult GetInfo()
    {
        return Ok(new
        {
            Api = "API-B",
            Description = "Middle layer - receives from API-A, calls API-C",
            Endpoint = "/api/ApiB/process"
        });
    }
}
