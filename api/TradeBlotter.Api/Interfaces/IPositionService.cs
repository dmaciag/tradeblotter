using TradeBlotter.Api.Models;

namespace TradeBlotter.Api.Interfaces;

public interface IPositionService
{
    Task<IList<Position>> GetPositionsAsync();

    Task<Position?> GetPositionAsync(string symbol);

    Task PublishPositionUpdateAsync(string symbol, string side);
}
