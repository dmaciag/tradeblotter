using TradeBlotter.Api.Models;

namespace TradeBlotter.Api.Interfaces;

public interface ITradeRepository
{
    Task<IList<TradeRecord>> GetAllTradesAsync();

    Task<IList<TradeRecord>> GetTradesAsync(string symbol);

    Task<int> SaveTradeAsync(TradeRecord trade);
}
