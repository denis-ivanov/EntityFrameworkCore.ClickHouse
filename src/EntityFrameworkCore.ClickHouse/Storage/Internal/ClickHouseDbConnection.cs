using ClickHouse.Driver.ADO;
using System.Data;
using System.Data.Common;

namespace ClickHouse.EntityFrameworkCore.Storage.Internal;

public class ClickHouseDbConnection : ClickHouseConnection
{
    public ClickHouseDbConnection()
    {
    }

    public ClickHouseDbConnection(string connectionString) : base(connectionString)
    {
    }

    protected override DbTransaction BeginDbTransaction(IsolationLevel isolationLevel)
    {
        return new ClickHouseDbTransaction(this, isolationLevel);
    }
}
