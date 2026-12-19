using TradeBlotter.Api.Models;

namespace TradeBlotter.Api.Interfaces;

public interface ITradeService
{
    Task<IList<TradeRecord>> GetTradesAsync();

    Task<string?> GetRejectionReasonAsync(string symbol, string side, long quantity);

    Task<string?> AddTradeAsync(TradeRecordInput trade);
}
