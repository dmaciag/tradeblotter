using TradeBlotter.Api.Constants;

namespace TradeBlotter.Tests;

public class PositionServiceTests
{
    public static TheoryData<(string Side, long Quantity, int Price)[], long, string> Calculations => new()
    {
        { [(Side.BUY, 100, 10), (Side.BUY, 50, 13)], 150, "11" },
        { [(Side.BUY, 100, 150), (Side.SELL, 20, 250)], 80, "150" },
        { [(Side.BUY, 100, 10), (Side.SELL, 100, 12)], 0, "0" },
        { [(Side.BUY, 100, 10), (Side.SELL, 100, 12), (Side.BUY, 10, 20)], 10, "20" },
        { [(Side.BUY, 1, 10), (Side.BUY, 2, 11)], 3, "10.6667" },
        { [(Side.BUY, 100, 10), (Side.SELL, 150, 12)], -50, "12" }
    };

    [Theory]
    [MemberData(nameof(Calculations))]
    public async Task GetPosition_CalculatesNetPositionAndAverageCost(
        (string Side, long Quantity, int Price)[] trades,
        long expectedPosition,
        string expectedAverageCost)
    {
        var repository = new FakeTradeRepository();

        foreach (var (side, quantity, price) in trades)
        {
            repository.Seed("AAPL", side, quantity, price);
        }

        var position = await TestServices.CreatePositionService(repository).GetPositionAsync("AAPL");

        Assert.NotNull(position);
        Assert.Equal(expectedPosition, position.CurrentNetPosition);
        Assert.Equal(decimal.Parse(expectedAverageCost, System.Globalization.CultureInfo.InvariantCulture), position.AverageCost);
    }
}
