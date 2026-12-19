namespace TradeBlotter.Api.Models;

public class TradeRecordInput
{
    public required string Symbol { get; set; }

    public required string Side { get; set; }

    public required long Quantity { get; set; }

    public required decimal Price { get; set; }
}
