using ClickHouse.EntityFrameworkCore.Diagnostics;
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class AdHocNavigationsQueryClickHouseTest : AdHocNavigationsQueryRelationalTestBase
{
    public AdHocNavigationsQueryClickHouseTest(NonSharedFixture fixture) : base(fixture)
    {
    }

#if NET10_0
    protected override ITestStoreFactory TestStoreFactory
        => ClickHouseTestStoreFactory.Instance;

    protected override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
    {
        return base.AddOptions(builder).ConfigureWarnings(w => w
            .Ignore(ClickHouseEventId.ForeignKeyCreationIgnored)
            .Ignore(ClickHouseEventId.ForeignKeyRemovalIgnored));
    }
#else
    protected override ITestStoreFactory NonSharedTestStoreFactory
        => ClickHouseTestStoreFactory.WithClientKeys;
#endif

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Include_collection_optional_reference_collection()
    {
        await base.Include_collection_optional_reference_collection();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Collection_without_setter_materialized_correctly()
    {
        await base.Collection_without_setter_materialized_correctly();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Projection_with_multiple_includes_and_subquery_with_set_operation()
    {
        await base.Projection_with_multiple_includes_and_subquery_with_set_operation();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Let_multiple_references_with_reference_to_outer()
    {
        await base.Let_multiple_references_with_reference_to_outer();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task SelectMany_and_collection_in_projection_in_FirstOrDefault()
    {
        await base.SelectMany_and_collection_in_projection_in_FirstOrDefault();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task ThenInclude_with_interface_navigations()
    {
        await base.ThenInclude_with_interface_navigations();
    }
}
