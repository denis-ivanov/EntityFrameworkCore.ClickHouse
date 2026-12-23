using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class NorthwindWhereQueryClickHouseTest : NorthwindWhereQueryRelationalTestBase<
    NorthwindQueryClickHouseFixture<NoopModelCustomizer>>
{
    public NorthwindWhereQueryClickHouseTest(NorthwindQueryClickHouseFixture<NoopModelCustomizer> fixture,
        ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    public override async Task Where_compare_constructed_equal(bool async)
    {
        //  Anonymous type to constant comparison. Issue #14672.
        await AssertTranslationFailed(() => base.Where_compare_constructed_equal(async));

        AssertSql();
    }

    public override async Task Where_compare_constructed_multi_value_equal(bool async)
    {
        //  Anonymous type to constant comparison. Issue #14672.
        await AssertTranslationFailed(() => base.Where_compare_constructed_multi_value_equal(async));

        AssertSql();
    }

    public override async Task Where_compare_constructed_multi_value_not_equal(bool async)
    {
        //  Anonymous type to constant comparison. Issue #14672.
        await AssertTranslationFailed(() => base.Where_compare_constructed_multi_value_not_equal(async));

        AssertSql();
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    [MemberData(nameof(IsAsyncData))]
    public override Task Where_contains_on_navigation(bool async)
    {
        return base.Where_contains_on_navigation(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    [MemberData(nameof(IsAsyncData))]
    public override Task Where_method_call_nullable_type_closure_via_query_cache(bool async)
    {
        return base.Where_method_call_nullable_type_closure_via_query_cache(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    [MemberData(nameof(IsAsyncData))]
    public override Task Where_Queryable_AsEnumerable_Contains(bool async)
    {
        return base.Where_Queryable_AsEnumerable_Contains(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    [MemberData(nameof(IsAsyncData))]
    public override Task Where_Queryable_AsEnumerable_Contains_negated(bool async)
    {
        return base.Where_Queryable_AsEnumerable_Contains_negated(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    [MemberData(nameof(IsAsyncData))]
    public override Task Where_Queryable_AsEnumerable_Count(bool async)
    {
        return base.Where_Queryable_AsEnumerable_Count(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    [MemberData(nameof(IsAsyncData))]
    public override Task Where_Queryable_ToArray_Contains(bool async)
    {
        return base.Where_Queryable_ToArray_Contains(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    [MemberData(nameof(IsAsyncData))]
    public override Task Where_Queryable_ToArray_Count(bool async)
    {
        return base.Where_Queryable_ToArray_Count(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    [MemberData(nameof(IsAsyncData))]
    public override Task Where_Queryable_ToArray_Length_member(bool async)
    {
        return base.Where_Queryable_ToArray_Length_member(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    [MemberData(nameof(IsAsyncData))]
    public override Task Where_Queryable_ToList_Contains(bool async)
    {
        return base.Where_Queryable_ToList_Contains(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    [MemberData(nameof(IsAsyncData))]
    public override Task Where_Queryable_ToList_Count(bool async)
    {
        return base.Where_Queryable_ToList_Count(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    [MemberData(nameof(IsAsyncData))]
    public override Task Where_Queryable_ToList_Count_member(bool async)
    {
        return base.Where_Queryable_ToList_Count_member(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    [MemberData(nameof(IsAsyncData))]
    public override Task Where_simple_closure_via_query_cache_nullable_type(bool async)
    {
        return base.Where_simple_closure_via_query_cache_nullable_type(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    [MemberData(nameof(IsAsyncData))]
    public override Task Where_simple_closure_via_query_cache_nullable_type_reverse(bool async)
    {
        return base.Where_simple_closure_via_query_cache_nullable_type_reverse(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd), MemberData(nameof(IsAsyncData))]
    public override Task Two_parameters_with_same_case_insensitive_name_get_uniquified(bool async)
    {
        return base.Two_parameters_with_same_case_insensitive_name_get_uniquified(async);
    }

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);
}
