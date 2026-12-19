using System.Data;
using Microsoft.Data.SqlClient;
using TradeBlotter.Api.Interfaces;
using TradeBlotter.Api.Models;

namespace TradeBlotter.Api.Repositories;

public class TradeRepository : ITradeRepository
{
    private const string SP_TRADE_RECORDS_GET_ALL = "dbo.TradeRecordsGetAll_sp";
    private const string SP_TRADE_RECORDS_GET = "dbo.TradeRecordsGet_sp";
    private const string SP_TRADE_RECORD_INSERT = "dbo.TradeRecordInsert_sp";

    private readonly ISqlDbService _sqlDbService;

    public TradeRepository(ISqlDbService sqlDbService)
    {
        _sqlDbService = sqlDbService;
    }

    public async Task<IList<TradeRecord>> GetAllTradesAsync()
    {
        var ds = await _sqlDbService.LoadEntityAsync(SP_TRADE_RECORDS_GET_ALL, []);

        return MapTradeRecords(ds);
    }

    public async Task<IList<TradeRecord>> GetTradesAsync(string symbol)
    {
        var parameters = new List<SqlParameter>
        {
            new SqlParameter("@Symbol", SqlDbType.VarChar, 200) { Value = symbol }
        };

        var ds = await _sqlDbService.LoadEntityAsync(SP_TRADE_RECORDS_GET, parameters);

        return MapTradeRecords(ds);
    }

    public async Task<int> SaveTradeAsync(TradeRecord trade)
    {
        try
        {
            var id = new SqlParameter("@Id", SqlDbType.Int) { Direction = ParameterDirection.Output };
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Symbol", SqlDbType.VarChar, 200) { Value = trade.Symbol },
                new SqlParameter("@Side", SqlDbType.VarChar, 20) { Value = trade.Side },
                new SqlParameter("@Quantity", SqlDbType.BigInt) { Value = trade.Quantity },
                new SqlParameter("@Price", SqlDbType.Decimal) { Precision = 18, Scale = 4, Value = trade.Price },
                new SqlParameter("@Timestamp", SqlDbType.DateTime2) { Value = trade.Timestamp },
                id
            };

            await _sqlDbService.WriteEntityAsync(SP_TRADE_RECORD_INSERT, parameters);

            return (int)id.Value;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"Failed to insert trade. Symbol: {trade.Symbol}, Side: {trade.Side}, " +
                $"Quantity: {trade.Quantity}, Price: {trade.Price}, Timestamp: {trade.Timestamp:O}. {ex.Message}",
                ex);
        }
    }

    private IList<TradeRecord> MapTradeRecords(DataSet ds)
    {
        var trades = new List<TradeRecord>();

        if (ds.Tables.Count == 0)
        {
            return trades;
        }

        foreach (var row in ds.Tables[0].Rows.Cast<DataRow>())
        {
            trades.Add(new TradeRecord
            {
                Id = row.Field<int>("Id"),
                Symbol = row.Field<string>("Symbol")!,
                Side = row.Field<string>("Side")!,
                Quantity = row.Field<long>("Quantity"),
                Price = row.Field<decimal>("Price"),
                Timestamp = row.Field<DateTime>("Timestamp")
            });
        }

        return trades;
    }
}
