using System.Data;
using Microsoft.Data.SqlClient;

namespace TradeBlotter.Api.Interfaces;

public interface ISqlDbService
{
    Task<DataSet> LoadEntityAsync(string storedProcedureName, IList<SqlParameter> parameters);

    Task WriteEntityAsync(string storedProcedureName, IList<SqlParameter> parameters);
}
