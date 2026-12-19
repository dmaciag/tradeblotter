using TradeBlotter.Api.Constants;
using TradeBlotter.Api.Models;

namespace TradeBlotter.Tests;

public class TradeServiceTests
{
    [Theory]
    [InlineData("AAPL", "AAPL")]
    [InlineData("AAPL", "aapl")]
    [InlineData("AAPL", " aapl ")]
    public async Task AddTrade_ConcurrentSellsOfWholePosition_AcceptsOnlyOne(string firstSymbol, string secondSymbol)
    {
        var repository = new FakeTradeRepository { SaveDelay = TimeSpan.FromMilliseconds(100) };
        repository.Seed("AAPL", Side.BUY, 100, 10m);
        var service = TestServices.CreateTradeService(repository);

        var results = await Task.WhenAll(
            service.AddTradeAsync(Input(firstSymbol, Side.SELL, 100)),
            service.AddTradeAsync(Input(secondSymbol, Side.SELL, 100)));

        Assert.Single(results, result => result is null);
        Assert.Equal(2, repository.Saved.Count);
    }

    [Theory]
    [InlineData(100, 99, true)]
    [InlineData(100, 100, true)]
    [InlineData(100, 101, false)]
    [InlineData(0, 1, false)]
    public async Task AddTrade_Sell_IsLimitedToPosition(long held, long sold, bool accepted)
    {
        var repository = new FakeTradeRepository();

        if (held > 0)
        {
            repository.Seed("AAPL", Side.BUY, held, 10m);
        }

        var service = TestServices.CreateTradeService(repository);

        var rejectionReason = await service.AddTradeAsync(Input("AAPL", Side.SELL, sold));

        Assert.Equal(accepted, rejectionReason is null);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task AddTrade_PriceNotAboveZero_IsRejected(int price)
    {
        var repository = new FakeTradeRepository();
        var service = TestServices.CreateTradeService(repository);

        var rejectionReason = await service.AddTradeAsync(Input("AAPL", Side.BUY, 10, price));

        Assert.NotNull(rejectionReason);
        Assert.Empty(repository.Saved);
    }

    [Theory]
    [InlineData("aapl", "buy")]
    [InlineData(" AApl ", " Buy ")]
    public async Task AddTrade_SavesSymbolAndSideTrimmedAndUppercase(string symbol, string side)
    {
        var repository = new FakeTradeRepository();
        var service = TestServices.CreateTradeService(repository);

        var rejectionReason = await service.AddTradeAsync(Input(symbol, side, 10));

        Assert.Null(rejectionReason);
        var trade = Assert.Single(repository.Saved);
        Assert.Equal("AAPL", trade.Symbol);
        Assert.Equal(Side.BUY, trade.Side);
    }

    private static TradeRecordInput Input(string symbol, string side, long quantity, decimal price = 10m) =>
        new() { Symbol = symbol, Side = side, Quantity = quantity, Price = price };
}
