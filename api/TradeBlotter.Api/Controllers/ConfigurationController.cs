using Microsoft.AspNetCore.Mvc;
using TradeBlotter.Api.Constants;

namespace TradeBlotter.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConfigurationController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public ConfigurationController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet("{key}")]
    public string? GetValue(string key)
    {
        return _configuration.GetSection(ConfigurationSections.APP_CONFIG)[key];
    }
}
