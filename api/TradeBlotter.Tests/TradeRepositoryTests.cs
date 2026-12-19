using System.Data;
using Microsoft.Data.SqlClient;
using TradeBlotter.Api.Constants;
using TradeBlotter.Api.Interfaces;
using TradeBlotter.Api.Repositories;

namespace TradeBlotter.Tests;

public class TradeRepositoryTests
{
    [Fact]
    public async Task GetAllTrades_CallsStoredProcedureWithNoParameters_AndMapsRows()
    {
        var table = new DataTable();
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Symbol", typeof(string));
        table.Columns.Add("Side", typeof(string));
        table.Columns.Add("Quantity", typeof(long));
        table.Columns.Add("Price", typeof(decimal));
        table.Columns.Add("Timestamp", typeof(DateTime));
        var timestamp = new DateTime(2026, 12, 17, 10, 30, 0);
        table.Rows.Add(1, "AAPL", Side.BUY, 100, 337.76m, timestamp);
        var sqlDbService = new FakeSqlDbService(table);

        var trades = await new TradeRepository(sqlDbService).GetAllTradesAsync();

        Assert.Equal("dbo.TradeRecordsGetAll_sp", sqlDbService.StoredProcedureName);
        Assert.Empty(sqlDbService.Parameters!);
        var trade = Assert.Single(trades);
        Assert.Equal("AAPL", trade.Symbol);
        Assert.Equal(Side.BUY, trade.Side);
        Assert.Equal(100, trade.Quantity);
        Assert.Equal(337.76m, trade.Price);
        Assert.Equal(timestamp, trade.Timestamp);
    }

    private sealed class FakeSqlDbService(DataTable table) : ISqlDbService
    {
        public string? StoredProcedureName { get; private set; }

        public IList<SqlParameter>? Parameters { get; private set; }

        public Task<DataSet> LoadEntityAsync(string storedProcedureName, IList<SqlParameter> parameters)
        {
            StoredProcedureName = storedProcedureName;
            Parameters = parameters;
            var ds = new DataSet();
            ds.Tables.Add(table);
            return Task.FromResult(ds);
        }

        public Task WriteEntityAsync(string storedProcedureName, IList<SqlParameter> parameters) =>
            throw new NotSupportedException();
    }
}
