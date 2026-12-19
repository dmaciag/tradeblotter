using Microsoft.AspNetCore.Mvc;
using TradeBlotter.Api.Interfaces;
using TradeBlotter.Api.Models;

namespace TradeBlotter.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TradeController : ControllerBase
{
    private readonly ITradeService _tradeService;
    private readonly ILogger<TradeController> _logger;

    public TradeController(ITradeService tradeService, ILogger<TradeController> logger)
    {
        _tradeService = tradeService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IList<TradeRecord>> GetTrades()
    {
        return await _tradeService.GetTradesAsync();
    }

    [HttpGet("rejection-reason")]
    public async Task<string?> GetRejectionReason(string symbol, string side, long quantity)
    {
        return await _tradeService.GetRejectionReasonAsync(symbol, side, quantity);
    }

    [HttpPost]
    public async Task<IActionResult> SubmitTrade(TradeRecordInput trade)
    {
        var rejectionReason = await _tradeService.AddTradeAsync(trade);

        if (rejectionReason is not null)
        {
            _logger.LogWarning("Trade rejected: {RejectionReason}", rejectionReason);

            return BadRequest(new { message = rejectionReason });
        }

        _logger.LogInformation(
            "Trade submitted: {Side} {Quantity} {Symbol} @ {Price}",
            trade.Side, trade.Quantity, trade.Symbol, trade.Price);

        return Ok(trade);
    }
}
