using ClickHouse.Driver.ADO;
using ClickHouse.EntityFrameworkCore.Extensions;
using ClickHouse.EntityFrameworkCore.Infrastructure.Internal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data.Common;

namespace ClickHouse.EntityFrameworkCore.Storage.Internal;

public class ClickHouseRelationalConnection : RelationalConnection, IClickHouseRelationalConnection
{
    public ClickHouseRelationalConnection(RelationalConnectionDependencies dependencies) : base(dependencies)
    {
    }

    protected override DbConnection CreateDbConnection()
    {
        return new ClickHouseDbConnection(ConnectionString!);
    }

    public IClickHouseRelationalConnection CreateReadOnlyConnection()
    {
        throw new System.NotImplementedException();
    }

    public IClickHouseRelationalConnection CreateAdminConnection()
    {
        var clickHouseOptions = Dependencies.ContextOptions.FindExtension<ClickHouseOptionsExtension>()!;

        var connectionStringBuilder = new ClickHouseConnectionStringBuilder(ConnectionString)
        {
            Database = clickHouseOptions.AdminDatabase
        };

        var contextOptions = new DbContextOptionsBuilder()
            .UseClickHouse(connectionStringBuilder.ConnectionString)
            .Options;

        return new ClickHouseRelationalConnection(Dependencies with { ContextOptions = contextOptions });
    }
}
