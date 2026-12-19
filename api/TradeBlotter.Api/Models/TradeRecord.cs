namespace TradeBlotter.Api.Models;

public class TradeRecord
{
    public int Id { get; set; }

    public required string Symbol { get; set; }

    public required string Side { get; set; }

    public required long Quantity { get; set; }

    public required decimal Price { get; set; }

    public required DateTime Timestamp { get; set; }
}
