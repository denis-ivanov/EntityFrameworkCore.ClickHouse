using ClickHouse.EntityFrameworkCore.Diagnostics;
using ClickHouse.EntityFrameworkCore.Extensions;
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.BulkUpdates;
using Microsoft.EntityFrameworkCore.TestUtilities;
#if NET11_0_OR_GREATER
using Microsoft.EntityFrameworkCore.BulkUpdates.Inheritance;
#endif

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.BulkUpdates.Inheritance;

public class TPTInheritanceBulkUpdatesClickHouseFixture : TPTInheritanceBulkUpdatesFixture
{
    protected override ITestStoreFactory TestStoreFactory
        => ClickHouseTestStoreFactory.Instance;

    protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
    {
        base.OnModelCreating(modelBuilder, context);
        
        foreach (var mutableEntityType in modelBuilder.Model.GetEntityTypes())
        {
            mutableEntityType.SetMergeTreeTableEngine().SetOrderBy(["tuple()"]);
        }
    }
    
    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
    {
        return base.AddOptions(builder)
            .ConfigureWarnings(w => w
                .Ignore(ClickHouseEventId.ForeignKeyCreationIgnored)
                .Ignore(ClickHouseEventId.ForeignKeyRemovalIgnored));
    }
}
