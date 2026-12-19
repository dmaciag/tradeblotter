using Microsoft.AspNetCore.SignalR;
using TradeBlotter.Api.Constants;
using TradeBlotter.Api.Hubs;
using TradeBlotter.Api.Interfaces;
using TradeBlotter.Api.Models;

namespace TradeBlotter.Api.Services;

public class PositionService : IPositionService
{
    private readonly ITradeRepository _tradeRepository;
    private readonly IHubContext<PositionHub> _hubContext;
    private readonly ILogger<PositionService> _logger;

    public PositionService(ITradeRepository tradeRepository, IHubContext<PositionHub> hubContext, ILogger<PositionService> logger)
    {
        _tradeRepository = tradeRepository;
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task<IList<Position>> GetPositionsAsync()
    {
        var trades = await _tradeRepository.GetAllTradesAsync();
        var positions = CalculatePositions(trades);

        return positions;
    }

    public async Task<Position?> GetPositionAsync(string symbol)
    {
        var trades = await _tradeRepository.GetTradesAsync(symbol);
        var positions = CalculatePositions(trades);
        var symbolPosition = positions.FirstOrDefault(position => string.Equals(position.Symbol, symbol, StringComparison.OrdinalIgnoreCase));

        return symbolPosition;
    }

    public async Task PublishPositionUpdateAsync(string symbol, string side)
    {
        try
        {
            var position = await GetPositionAsync(symbol);

            if (position is null)
            {
                return;
            }

            await _hubContext.Clients.All.SendAsync(HubEvents.POSITION_UPDATED, position, side);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Trade was saved, but the position update for {Symbol} was not published", symbol);
        }
    }

    private IList<Position> CalculatePositions(IList<TradeRecord> trades)
    {
        var positionsBySymbol = new Dictionary<string, Position>(StringComparer.OrdinalIgnoreCase);

        foreach (var trade in trades)
        {
            if (!positionsBySymbol.TryGetValue(trade.Symbol, out var position))
            {
                position = new Position { Symbol = trade.Symbol, CurrentNetPosition = 0, AverageCost = 0 };
                positionsBySymbol.Add(trade.Symbol, position);
            }

            ApplyTrade(position, trade);
        }

        foreach (var position in positionsBySymbol.Values)
        {
            position.AverageCost = Math.Round(position.AverageCost, 4);
        }

        var positions = positionsBySymbol.Values.OrderBy(position => position.Symbol).ToList();

        return positions;
    }

    private void ApplyTrade(Position position, TradeRecord trade)
    {
        var tradeQuantity = string.Equals(trade.Side, Side.SELL, StringComparison.OrdinalIgnoreCase)
            ? -trade.Quantity
            : trade.Quantity;
        var currentQuantity = position.CurrentNetPosition;
        var newQuantity = currentQuantity + tradeQuantity;

        if (currentQuantity == 0 || Math.Sign(currentQuantity) == Math.Sign(tradeQuantity))
        {
            var totalCost = Math.Abs(currentQuantity) * position.AverageCost + Math.Abs(tradeQuantity) * trade.Price;
            position.AverageCost = newQuantity == 0 ? 0 : totalCost / Math.Abs(newQuantity);
        }
        else if (newQuantity == 0)
        {
            position.AverageCost = 0;
        }
        else if (Math.Sign(newQuantity) != Math.Sign(currentQuantity))
        {
            position.AverageCost = trade.Price;
        }

        position.CurrentNetPosition = newQuantity;
    }
}
