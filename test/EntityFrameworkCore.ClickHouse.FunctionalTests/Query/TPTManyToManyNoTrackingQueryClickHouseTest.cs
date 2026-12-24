using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore.Query;
#if NET11_0_OR_GREATER
using Microsoft.EntityFrameworkCore.Query.Inheritance;
#endif
using Microsoft.EntityFrameworkCore.TestUtilities;
using System.Threading.Tasks;
using Xunit;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class TPTManyToManyNoTrackingQueryClickHouseTest : TPTManyToManyNoTrackingQueryRelationalTestBase<TPTManyToManyQueryClickHouseFixture>
{
#if NET11_0_OR_GREATER
    protected override ITestStoreFactory NonSharedTestStoreFactory
        => ClickHouseTestStoreFactory.WithClientKeys;

    protected override string NonSharedStoreName
        => GetType().Name + "_NonShared";
#endif

    public TPTManyToManyNoTrackingQueryClickHouseTest(TPTManyToManyQueryClickHouseFixture fixture) : base(fixture)
    {
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Skip_navigation_select_subquery_average(bool async)
    {
        await base.Skip_navigation_select_subquery_average(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Join_with_skip_navigation(bool async)
    {
        await base.Join_with_skip_navigation(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Left_join_with_skip_navigation(bool async)
    {
        await base.Left_join_with_skip_navigation(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Filtered_include_skip_navigation_order_by_skip_take_then_include_skip_navigation_where(bool async)
    {
        await base.Filtered_include_skip_navigation_order_by_skip_take_then_include_skip_navigation_where(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Filtered_include_skip_navigation_order_by_skip_take_then_include_skip_navigation_where_EF_Property(bool async)
    {
        await base.Filtered_include_skip_navigation_order_by_skip_take_then_include_skip_navigation_where_EF_Property(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Includes_accessed_via_different_path_are_merged(bool async)
    {
        await base.Includes_accessed_via_different_path_are_merged(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Filtered_includes_accessed_via_different_path_are_merged(bool async)
    {
        await base.Filtered_includes_accessed_via_different_path_are_merged(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Throws_when_different_filtered_then_include_via_different_paths(bool async)
    {
        await base.Throws_when_different_filtered_then_include_via_different_paths(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Skip_navigation_select_subquery_average_unidirectional(bool async)
    {
        await base.Skip_navigation_select_subquery_average_unidirectional(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Join_with_skip_navigation_unidirectional(bool async)
    {
        await base.Join_with_skip_navigation_unidirectional(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Left_join_with_skip_navigation_unidirectional(bool async)
    {
        await base.Left_join_with_skip_navigation_unidirectional(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Includes_accessed_via_different_path_are_merged_unidirectional(bool async)
    {
        await base.Includes_accessed_via_different_path_are_merged_unidirectional(async);
    }
}
