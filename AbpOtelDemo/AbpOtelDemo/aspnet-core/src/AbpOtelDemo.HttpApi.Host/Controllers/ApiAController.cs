using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Volo.Abp.AspNetCore.Mvc;

namespace AbpOtelDemo.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ApiAController : AbpController
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ApiAController> _logger;

    public ApiAController(
        IHttpClientFactory httpClientFactory,
        ILogger<ApiAController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet("call-chain")]
    public async Task<IActionResult> CallChain([FromQuery] string userId = "User001")
    {
        _logger.LogInformation("API-A: User {UserId} initiated call chain", userId);

        try
        {
            // API A calls API B
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:44368/api/ApiB/process?userId=" + userId);
            
            var result = await response.Content.ReadAsStringAsync();
            
            _logger.LogInformation("API-A: Received response from API-B");

            return Ok(new
            {
                Message = "API-A: Call chain completed",
                UserId = userId,
                Timestamp = DateTime.UtcNow,
                ResponseFromB = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "API-A: Error in call chain");
            throw;
        }
    }

    [HttpGet("info")]
    public IActionResult GetInfo()
    {
        return Ok(new
        {
            Api = "API-A",
            Description = "Entry point - calls API-B",
            Endpoint = "/api/ApiA/call-chain"
        });
    }
}
