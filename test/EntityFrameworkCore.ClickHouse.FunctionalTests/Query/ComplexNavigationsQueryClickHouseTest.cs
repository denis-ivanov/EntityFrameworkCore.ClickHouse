using Microsoft.EntityFrameworkCore.Query;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class ComplexNavigationsQueryClickHouseTest : ComplexNavigationsQueryRelationalTestBase<ComplexNavigationsQueryClickHouseFixture>
{
    public ComplexNavigationsQueryClickHouseTest(ComplexNavigationsQueryClickHouseFixture fixture) : base(fixture)
    {
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task SelectMany_subquery_with_custom_projection(bool async)
    {
        await base.SelectMany_subquery_with_custom_projection(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Contains_over_optional_navigation_with_null_column(bool async)
    {
        await base.Contains_over_optional_navigation_with_null_column(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Contains_over_optional_navigation_with_null_entity_reference(bool async)
    {
        await base.Contains_over_optional_navigation_with_null_entity_reference(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Contains_with_subquery_optional_navigation_and_constant_item(bool async)
    {
        await base.Contains_with_subquery_optional_navigation_and_constant_item(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Contains_with_subquery_optional_navigation_scalar_distinct_and_constant_item(bool async)
    {
        await base.Contains_with_subquery_optional_navigation_scalar_distinct_and_constant_item(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Correlated_projection_with_first(bool async)
    {
        await base.Correlated_projection_with_first(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task GroupJoin_client_method_in_OrderBy(bool async)
    {
        await base.GroupJoin_client_method_in_OrderBy(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task GroupJoin_on_left_side_being_a_subquery(bool async)
    {
        await base.GroupJoin_on_left_side_being_a_subquery(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task GroupJoin_on_right_side_being_a_subquery(bool async)
    {
        await base.GroupJoin_on_right_side_being_a_subquery(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Include18_1_1(bool async)
    {
        await base.Include18_1_1(async);
    }

#if NET10_0
    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Join_condition_optimizations_applied_correctly_when_anonymous_type_with_multiple_properties(bool async)
    {
        await base.Join_condition_optimizations_applied_correctly_when_anonymous_type_with_multiple_properties(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Join_condition_optimizations_applied_correctly_when_anonymous_type_with_single_property(bool async)
    {
        await base.Join_condition_optimizations_applied_correctly_when_anonymous_type_with_single_property(async);
    }
#endif

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Join_flattening_bug_4539(bool async)
    {
        await base.Join_flattening_bug_4539(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Join_with_result_selector_returning_queryable_throws_validation_error(bool async)
    {
        await base.Join_with_result_selector_returning_queryable_throws_validation_error(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Let_let_contains_from_outer_let(bool async)
    {
        await base.Let_let_contains_from_outer_let(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Member_over_null_check_ternary_and_nested_dto_type(bool async)
    {
        await base.Member_over_null_check_ternary_and_nested_dto_type(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Member_pushdown_chain_3_levels_deep(bool async)
    {
        await base.Member_pushdown_chain_3_levels_deep(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Member_pushdown_with_collection_navigation_in_the_middle(bool async)
    {
        await base.Member_pushdown_with_collection_navigation_in_the_middle(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Member_pushdown_with_multiple_collections(bool async)
    {
        await base.Member_pushdown_with_multiple_collections(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Multiple_collection_FirstOrDefault_followed_by_member_access_in_projection(bool async)
    {
        await base.Multiple_collection_FirstOrDefault_followed_by_member_access_in_projection(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Multiple_select_many_in_projection(bool async)
    {
        await base.Multiple_select_many_in_projection(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Nested_SelectMany_correlated_with_join_table_correctly_translated_to_apply(bool async)
    {
        await base.Nested_SelectMany_correlated_with_join_table_correctly_translated_to_apply(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Optional_navigation_take_optional_navigation(bool async)
    {
        await base.Optional_navigation_take_optional_navigation(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task OrderBy_collection_count_ThenBy_reference_navigation(bool async)
    {
        await base.OrderBy_collection_count_ThenBy_reference_navigation(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task OrderBy_nav_prop_reference_optional(bool async)
    {
        await base.OrderBy_nav_prop_reference_optional(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task OrderBy_nav_prop_reference_optional_via_DefaultIfEmpty(bool async)
    {
        await base.OrderBy_nav_prop_reference_optional_via_DefaultIfEmpty(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Project_collection_navigation_count(bool async)
    {
        await base.Project_collection_navigation_count(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Prune_does_not_throw_null_ref(bool async)
    {
        await base.Prune_does_not_throw_null_ref(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Result_operator_nav_prop_reference_optional_Average(bool async)
    {
        await base.Result_operator_nav_prop_reference_optional_Average(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Result_operator_nav_prop_reference_optional_Average_with_identity_selector(bool async)
    {
        await base.Result_operator_nav_prop_reference_optional_Average_with_identity_selector(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Result_operator_nav_prop_reference_optional_Average_without_selector(bool async)
    {
        await base.Result_operator_nav_prop_reference_optional_Average_without_selector(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Single_select_many_in_projection_with_take(bool async)
    {
        await base.Single_select_many_in_projection_with_take(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Multi_level_include_with_short_circuiting(bool async)
    {
        await base.Multi_level_include_with_short_circuiting(async);
    }
}
