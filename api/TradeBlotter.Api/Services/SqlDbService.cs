using System.Data;
using Microsoft.Data.SqlClient;
using TradeBlotter.Api.Constants;
using TradeBlotter.Api.Interfaces;

namespace TradeBlotter.Api.Services;

public class SqlDbService : ISqlDbService
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionString;

    public SqlDbService(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString(ConnectionStrings.TRADE_BLOTTER_DB)
            ?? throw new InvalidOperationException($"Connection string '{ConnectionStrings.TRADE_BLOTTER_DB}' is not configured.");
    }

    public async Task<DataSet> LoadEntityAsync(string storedProcedureName, IList<SqlParameter> parameters)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = CreateCommand(connection, storedProcedureName, parameters);
            await connection.OpenAsync();
            await using var reader = await command.ExecuteReaderAsync();

            var ds = new DataSet { EnforceConstraints = false };

            while (!reader.IsClosed && reader.FieldCount > 0)
            {
                var table = ds.Tables.Add();
                table.Load(reader);
            }

            return ds;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Database reading error: {ex.Message}", ex);
        }
    }

    public async Task WriteEntityAsync(string storedProcedureName, IList<SqlParameter> parameters)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = CreateCommand(connection, storedProcedureName, parameters);
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Database saving error: {ex.Message}", ex);
        }
    }

    private static SqlCommand CreateCommand(SqlConnection connection, string storedProcedureName, IList<SqlParameter> parameters)
    {
        var command = new SqlCommand(storedProcedureName, connection) { CommandType = CommandType.StoredProcedure };
        command.Parameters.AddRange(parameters.ToArray());

        return command;
    }
}
