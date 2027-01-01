using ClickHouse.EntityFrameworkCore.Diagnostics;
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class AdHocQueryFiltersQueryClickHouseTest : AdHocQueryFiltersQueryRelationalTestBase
{
    public AdHocQueryFiltersQueryClickHouseTest(NonSharedFixture fixture) : base(fixture)
    {
    }
    
#if NET10_0
    protected override ITestStoreFactory TestStoreFactory
        => ClickHouseTestStoreFactory.Instance;
#else
    protected override ITestStoreFactory NonSharedTestStoreFactory
        => ClickHouseTestStoreFactory.WithClientKeys;
#endif

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Group_by_multiple_aggregate_joining_different_tables_with_query_filter(bool async)
    {
        await base.Group_by_multiple_aggregate_joining_different_tables_with_query_filter(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Group_by_multiple_aggregate_joining_different_tables(bool async)
    {
        await base.Group_by_multiple_aggregate_joining_different_tables(async);
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Query_filter_with_contains_evaluates_correctly()
    {
        await base.Query_filter_with_contains_evaluates_correctly();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Query_filter_with_pk_fk_optimization()
    {
        await base.Query_filter_with_pk_fk_optimization();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Named_query_filters_anonymous()
    {
        await base.Named_query_filters_anonymous();
    }

#if NET10_0
    protected override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
    {
        builder.ConfigureWarnings(e => e
            .Ignore(ClickHouseEventId.ForeignKeyCreationIgnored)
            .Ignore(ClickHouseEventId.ForeignKeyRemovalIgnored));
        return base.AddOptions(builder);
    }
#endif
}
