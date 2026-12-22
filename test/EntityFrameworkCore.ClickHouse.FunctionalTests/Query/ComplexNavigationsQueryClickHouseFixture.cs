using ClickHouse.EntityFrameworkCore.Diagnostics;
using ClickHouse.EntityFrameworkCore.Extensions;
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
#if NET11_0_OR_GREATER
using Microsoft.EntityFrameworkCore;
#endif
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class ComplexNavigationsQueryClickHouseFixture : ComplexNavigationsQueryRelationalFixtureBase
{
#if NET11_0_OR_GREATER
    protected override ITestStoreFactory TestStoreFactory
        => ClickHouseTestStoreFactory.WithSynchronousMutations;
#else
    protected override ITestStoreFactory TestStoreFactory
        => ClickHouseTestStoreFactory.Instance;
#endif

    protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
    {
        base.OnModelCreating(modelBuilder, context);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            entityType.SetMergeTreeTableEngine().SetOrderBy(["tuple()"]);
        }
    }

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
    {
        return base.AddOptions(builder).ConfigureWarnings(w => w
            .Ignore(RelationalEventId.MultipleCollectionIncludeWarning)
            .Ignore(ClickHouseEventId.ForeignKeyCreationIgnored)
            .Ignore(ClickHouseEventId.ForeignKeyRemovalIgnored));
    }
}
