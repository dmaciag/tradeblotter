using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging.Abstractions;
using TradeBlotter.Api.Hubs;
using TradeBlotter.Api.Interfaces;
using TradeBlotter.Api.Models;
using TradeBlotter.Api.Services;

namespace TradeBlotter.Tests;

internal sealed class FakeTradeRepository : ITradeRepository
{
    private readonly List<TradeRecord> _trades = [];

    public TimeSpan SaveDelay { get; init; }

    public IList<TradeRecord> Saved
    {
        get
        {
            lock (_trades)
            {
                return _trades.ToList();
            }
        }
    }

    public void Seed(string symbol, string side, long quantity, decimal price)
    {
        Add(new TradeRecord
        {
            Symbol = symbol,
            Side = side,
            Quantity = quantity,
            Price = price,
            Timestamp = new DateTime(2026, 12, 17, 10, 0, 0)
        });
    }

    public Task<IList<TradeRecord>> GetAllTradesAsync() => Task.FromResult(Saved);

    public Task<IList<TradeRecord>> GetTradesAsync(string symbol)
    {
        IList<TradeRecord> trades = Saved
            .Where(trade => string.Equals(trade.Symbol, symbol, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Task.FromResult(trades);
    }

    public async Task<int> SaveTradeAsync(TradeRecord trade)
    {
        await Task.Delay(SaveDelay);

        return Add(trade);
    }

    private int Add(TradeRecord trade)
    {
        lock (_trades)
        {
            _trades.Add(trade);

            return _trades.Count;
        }
    }
}

internal sealed class FakeHubContext<THub> : IHubContext<THub>, IHubClients, IClientProxy
    where THub : Hub
{
    public IHubClients Clients => this;

    public IGroupManager Groups => throw new NotSupportedException();

    public IClientProxy All => this;

    public Task SendCoreAsync(string method, object?[] args, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    public IClientProxy AllExcept(IReadOnlyList<string> excludedConnectionIds) => throw new NotSupportedException();

    public IClientProxy Client(string connectionId) => throw new NotSupportedException();

    IClientProxy IHubClients<IClientProxy>.Clients(IReadOnlyList<string> connectionIds) => throw new NotSupportedException();

    public IClientProxy Group(string groupName) => throw new NotSupportedException();

    public IClientProxy GroupExcept(string groupName, IReadOnlyList<string> excludedConnectionIds) =>
        throw new NotSupportedException();

    IClientProxy IHubClients<IClientProxy>.Groups(IReadOnlyList<string> groupNames) => throw new NotSupportedException();

    public IClientProxy User(string userId) => throw new NotSupportedException();

    public IClientProxy Users(IReadOnlyList<string> userIds) => throw new NotSupportedException();
}

internal static class TestServices
{
    public static PositionService CreatePositionService(ITradeRepository repository) =>
        new(repository, new FakeHubContext<PositionHub>(), NullLogger<PositionService>.Instance);

    public static TradeService CreateTradeService(ITradeRepository repository) =>
        new(repository, CreatePositionService(repository), new FakeHubContext<TradeHub>(), NullLogger<TradeService>.Instance);
}
