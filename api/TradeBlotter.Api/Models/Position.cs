namespace TradeBlotter.Api.Models;

public class Position
{
    public required string Symbol { get; set; }

    public required long CurrentNetPosition { get; set; }

    public required decimal AverageCost { get; set; }
}
