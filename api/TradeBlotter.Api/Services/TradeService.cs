using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;
using TradeBlotter.Api.Constants;
using TradeBlotter.Api.Hubs;
using TradeBlotter.Api.Interfaces;
using TradeBlotter.Api.Models;

namespace TradeBlotter.Api.Services;

public class TradeService : ITradeService
{
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> SymbolLocks = new(StringComparer.OrdinalIgnoreCase);

    private static readonly TimeZoneInfo EasternTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

    private readonly ITradeRepository _tradeRepository;
    private readonly IPositionService _positionService;
    private readonly IHubContext<TradeHub> _hubContext;
    private readonly ILogger<TradeService> _logger;

    public TradeService(
        ITradeRepository tradeRepository,
        IPositionService positionService,
        IHubContext<TradeHub> hubContext,
        ILogger<TradeService> logger)
    {
        _tradeRepository = tradeRepository;
        _positionService = positionService;
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task<IList<TradeRecord>> GetTradesAsync()
    {
        var trades = await _tradeRepository.GetAllTradesAsync();
        var newestFirst = trades.Reverse().ToList();

        return newestFirst;
    }

    public async Task<string?> GetRejectionReasonAsync(string symbol, string side, long quantity)
    {
        symbol = Normalize(symbol);
        side = Normalize(side);

        var isSell =string.Equals(side, Side.SELL, StringComparison.OrdinalIgnoreCase);

        if (!isSell && !string.Equals(side, Side.BUY, StringComparison.OrdinalIgnoreCase))
        {
            return $"Side must be {Side.BUY} or {Side.SELL}.";
        }

        if (quantity <= 0)
        {
            return "Quantity must be greater than 0.";
        }

        if (!isSell)
        {
            return null;
        }

        var position = await _positionService.GetPositionAsync(symbol);
        var available = Math.Max(0, position?.CurrentNetPosition ?? 0);

        var rejectionReason = quantity > available
            ? $"Cannot sell {quantity} {symbol}. Available position: {available}."
            : null;

        return rejectionReason;
    }

    public async Task<string?> AddTradeAsync(TradeRecordInput input)
    {
        input.Symbol = Normalize(input.Symbol);
        input.Side = Normalize(input.Side);

        if (input.Price <= 0)
        {
            return "Price must be greater than 0.";
        }

        var symbolLock = SymbolLocks.GetOrAdd(input.Symbol, _ => new SemaphoreSlim(1, 1));
        await symbolLock.WaitAsync();

        try
        {
            var rejectionReason = await GetRejectionReasonAsync(input.Symbol, input.Side, input.Quantity);

            if (rejectionReason is not null)
            {
                return rejectionReason;
            }

            var trade = new TradeRecord
            {
                Symbol = input.Symbol,
                Side = input.Side,
                Quantity = input.Quantity,
                Price = input.Price,
                Timestamp = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, EasternTimeZone)
            };

            trade.Id = await _tradeRepository.SaveTradeAsync(trade);
            await PublishTradeAsync(trade);
            await _positionService.PublishPositionUpdateAsync(trade.Symbol, trade.Side);

            return null;
        }
        finally
        {
            symbolLock.Release();
        }
    }

    private static string Normalize(string value) => value.Trim().ToUpperInvariant();

    private async Task PublishTradeAsync(TradeRecord trade)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync(HubEvents.TRADE_ADDED, trade);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Trade {Id} was saved, but was not published", trade.Id);
        }
    }
}
