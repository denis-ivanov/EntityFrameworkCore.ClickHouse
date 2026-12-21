using ClickHouse.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class TPCFiltersInheritanceQueryClickHouseFixture : TPCInheritanceQueryClickHouseFixture
{
    protected override string StoreName => nameof(TPCFiltersInheritanceQueryClickHouseFixture);

    public override bool EnableFilters
        => true;

    public override bool UseGeneratedKeys
        => false;

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
    {
        return base.AddOptions(builder)
            .ConfigureWarnings(w => w
                .Ignore(ClickHouseEventId.ForeignKeyCreationIgnored)
                .Ignore(ClickHouseEventId.ForeignKeyRemovalIgnored));
    }
}
