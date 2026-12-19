using Microsoft.AspNetCore.Mvc;
using TradeBlotter.Api.Interfaces;
using TradeBlotter.Api.Models;

namespace TradeBlotter.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PositionController : ControllerBase
{
    private readonly IPositionService _positionService;

    public PositionController(IPositionService positionService)
    {
        _positionService = positionService;
    }

    [HttpGet]
    public async Task<IList<Position>> GetPositions()
    {
        return await _positionService.GetPositionsAsync();
    }
}
