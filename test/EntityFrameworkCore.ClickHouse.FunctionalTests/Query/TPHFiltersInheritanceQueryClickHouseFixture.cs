using ClickHouse.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class TPHFiltersInheritanceQueryClickHouseFixture : TPHInheritanceQueryClickHouseFixture
{
    protected override string StoreName => nameof(TPHFiltersInheritanceQueryClickHouseFixture);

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
