using ClickHouse.EntityFrameworkCore.Extensions;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.BulkUpdates.Inheritance;

public class TPHFiltersInheritanceBulkUpdatesClickHouseFixture : TPHInheritanceBulkUpdatesClickHouseFixture
{
    public override bool EnableFilters
        => true;

    protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
    {
        base.OnModelCreating(modelBuilder, context);
        
        foreach (var mutableEntityType in modelBuilder.Model.GetEntityTypes())
        {
            mutableEntityType.SetMergeTreeTableEngine().SetOrderBy(["tuple()"]);
        }
    }
}
