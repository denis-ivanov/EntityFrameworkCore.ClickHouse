using ClickHouse.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.BulkUpdates.Inheritance;

public class TPCFiltersInheritanceBulkUpdatesClickHouseFixture : TPCInheritanceBulkUpdatesClickHouseFixture
{
    public override bool EnableFilters
        => true;

#if NET10_0
    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
    {
        return base.AddOptions(builder)
            .ConfigureWarnings(w => w
                .Ignore(ClickHouseEventId.ForeignKeyCreationIgnored)
                .Ignore(ClickHouseEventId.ForeignKeyRemovalIgnored));
    }
#endif
}
