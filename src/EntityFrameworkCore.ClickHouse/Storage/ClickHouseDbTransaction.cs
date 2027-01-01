using System.Data;
using System.Data.Common;

namespace ClickHouse.EntityFrameworkCore.Storage;

public class ClickHouseDbTransaction : DbTransaction
{
    private readonly DbConnection _connection;

    public ClickHouseDbTransaction(DbConnection connection, IsolationLevel isolationLevel)
    {
        _connection = connection;
        IsolationLevel = isolationLevel;
    }

    public override void Commit()
    {
    }

    public override void Rollback()
    {
    }

    protected override DbConnection? DbConnection => _connection;

    public override IsolationLevel IsolationLevel { get; }
}
