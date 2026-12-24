using ClickHouse.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class TPTFiltersInheritanceQueryClickHouseFixture : TPTInheritanceQueryClickHouseFixture
{
    protected override string StoreName => nameof(TPTFiltersInheritanceQueryClickHouseFixture);

    public override bool EnableFilters
        => true;

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
    {
        return base.AddOptions(builder)
            .ConfigureWarnings(w => w
                .Ignore(RelationalEventId.MultipleCollectionIncludeWarning)
                .Ignore(ClickHouseEventId.ForeignKeyCreationIgnored)
                .Ignore(ClickHouseEventId.ForeignKeyRemovalIgnored));
    }
}
