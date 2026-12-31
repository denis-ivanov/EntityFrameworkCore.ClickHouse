using Microsoft.EntityFrameworkCore.BulkUpdates;
using Microsoft.EntityFrameworkCore.TestUtilities;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.BulkUpdates;

public class NorthwindBulkUpdatesClickHouseTest : NorthwindBulkUpdatesRelationalTestBase<NorthwindBulkUpdatesClickHouseFixture<NoopModelCustomizer>>
{
    public NorthwindBulkUpdatesClickHouseTest(NorthwindBulkUpdatesClickHouseFixture<NoopModelCustomizer> fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }

#if NET11_0_OR_GREATER
    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_set_constant_TagWith_null(bool async)
    {
        await base.Update_set_constant_TagWith_null(async);
    }
#endif

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_FromSql_converted_to_subquery(bool async)
    {
        await base.Delete_FromSql_converted_to_subquery(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_non_entity_projection(bool async)
    {
        await base.Delete_non_entity_projection(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_non_entity_projection_2(bool async)
    {
        await base.Delete_non_entity_projection_2(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_non_entity_projection_3(bool async)
    {
        await base.Delete_non_entity_projection_3(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_FromSql_set_constant(bool async)
    {
        await base.Update_FromSql_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_multiple_tables_throws(bool async)
    {
        await base.Update_multiple_tables_throws(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_unmapped_property_throws(bool async)
    {
        await base.Update_unmapped_property_throws(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_invalid_lambda_in_set_property_throws(bool async)
    {
        await base.Update_with_invalid_lambda_in_set_property_throws(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_select_mixed_entity_scalar_anonymous_projection(bool async)
    {
        await base.Update_with_select_mixed_entity_scalar_anonymous_projection(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_select_scalar_anonymous_projection(bool async)
    {
        await base.Update_with_select_scalar_anonymous_projection(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_without_property_to_set_throws(bool async)
    {
        await base.Update_without_property_to_set_throws(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Concat(bool async)
    {
        await base.Delete_Concat(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Except(bool async)
    {
        await base.Delete_Except(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Intersect(bool async)
    {
        await base.Delete_Intersect(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_SelectMany(bool async)
    {
        await base.Delete_SelectMany(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_SelectMany_subquery(bool async)
    {
        await base.Delete_SelectMany_subquery(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Union(bool async)
    {
        await base.Delete_Union(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where(bool async)
    {
        await base.Delete_Where(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where_Distinct(bool async)
    {
        await base.Delete_Where_Distinct(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where_OrderBy(bool async)
    {
        await base.Delete_Where_OrderBy(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where_optional_navigation_predicate(bool async)
    {
        await base.Delete_Where_optional_navigation_predicate(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where_TagWith(bool async)
    {
        await base.Delete_Where_TagWith(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where_parameter(bool async)
    {
        await base.Delete_Where_parameter(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where_OrderBy_Skip(bool async)
    {
        await base.Delete_Where_OrderBy_Skip(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where_OrderBy_Take(bool async)
    {
        await base.Delete_Where_OrderBy_Take(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where_OrderBy_Skip_Take(bool async)
    {
        await base.Delete_Where_OrderBy_Skip_Take(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where_Skip(bool async)
    {
        await base.Delete_Where_Skip(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where_Take(bool async)
    {
        await base.Delete_Where_Take(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where_Skip_Take(bool async)
    {
        await base.Delete_Where_Skip_Take(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where_predicate_with_GroupBy_aggregate(bool async)
    {
        await base.Delete_Where_predicate_with_GroupBy_aggregate(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where_predicate_with_GroupBy_aggregate_2(bool async)
    {
        await base.Delete_Where_predicate_with_GroupBy_aggregate_2(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_GroupBy_Where_Select(bool async)
    {
        await base.Delete_GroupBy_Where_Select(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_GroupBy_Where_Select_2(bool async)
    {
        await base.Delete_GroupBy_Where_Select_2(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where_Skip_Take_Skip_Take_causing_subquery(bool async)
    {
        await base.Delete_Where_Skip_Take_Skip_Take_causing_subquery(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where_using_navigation(bool async)
    {
        await base.Delete_Where_using_navigation(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_Where_using_navigation_2(bool async)
    {
        await base.Delete_Where_using_navigation_2(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_with_join(bool async)
    {
        await base.Delete_with_join(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_with_LeftJoin(bool async)
    {
        await base.Delete_with_LeftJoin(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_with_LeftJoin_via_flattened_GroupJoin(bool async)
    {
        await base.Delete_with_LeftJoin_via_flattened_GroupJoin(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_with_cross_join(bool async)
    {
        await base.Delete_with_cross_join(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_with_cross_apply(bool async)
    {
        await base.Delete_with_cross_apply(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_with_outer_apply(bool async)
    {
        await base.Delete_with_outer_apply(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_with_RightJoin(bool async)
    {
        await base.Delete_with_RightJoin(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_set_constant_TagWith(bool async)
    {
        await base.Update_Where_set_constant_TagWith(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_set_constant(bool async)
    {
        await base.Update_Where_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_set_constant_via_lambda(bool async)
    {
        await base.Update_Where_set_constant_via_lambda(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_set_nullable_int_constant_via_discard_lambda(bool async)
    {
        await base.Update_Where_set_nullable_int_constant_via_discard_lambda(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_parameter_set_constant(bool async)
    {
        await base.Update_Where_parameter_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_set_parameter(bool async)
    {
        await base.Update_Where_set_parameter(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_set_parameter_from_closure_array(bool async)
    {
        await base.Update_Where_set_parameter_from_closure_array(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_set_parameter_from_inline_list(bool async)
    {
        await base.Update_Where_set_parameter_from_inline_list(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_set_parameter_from_multilevel_property_access(bool async)
    {
        await base.Update_Where_set_parameter_from_multilevel_property_access(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_Skip_set_constant(bool async)
    {
        await base.Update_Where_Skip_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_Take_set_constant(bool async)
    {
        await base.Update_Where_Take_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_Skip_Take_set_constant(bool async)
    {
        await base.Update_Where_Skip_Take_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_OrderBy_set_constant(bool async)
    {
        await base.Update_Where_OrderBy_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_OrderBy_Skip_set_constant(bool async)
    {
        await base.Update_Where_OrderBy_Skip_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_OrderBy_Take_set_constant(bool async)
    {
        await base.Update_Where_OrderBy_Take_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_OrderBy_Skip_Take_set_constant(bool async)
    {
        await base.Update_Where_OrderBy_Skip_Take_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_OrderBy_Skip_Take_Skip_Take_set_constant(bool async)
    {
        await base.Update_Where_OrderBy_Skip_Take_Skip_Take_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_GroupBy_aggregate_set_constant(bool async)
    {
        await base.Update_Where_GroupBy_aggregate_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_GroupBy_First_set_constant(bool async)
    {
        await base.Update_Where_GroupBy_First_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_GroupBy_First_set_constant_2(bool async)
    {
        await base.Update_Where_GroupBy_First_set_constant_2(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_GroupBy_First_set_constant_3(bool async)
    {
        await base.Update_Where_GroupBy_First_set_constant_3(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_Distinct_set_constant(bool async)
    {
        await base.Update_Where_Distinct_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_using_navigation_set_null(bool async)
    {
        await base.Update_Where_using_navigation_set_null(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_using_navigation_2_set_constant(bool async)
    {
        await base.Update_Where_using_navigation_2_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_SelectMany_set_null(bool async)
    {
        await base.Update_Where_SelectMany_set_null(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_set_property_plus_constant(bool async)
    {
        await base.Update_Where_set_property_plus_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_set_property_plus_parameter(bool async)
    {
        await base.Update_Where_set_property_plus_parameter(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_set_property_plus_property(bool async)
    {
        await base.Update_Where_set_property_plus_property(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_set_constant_using_ef_property(bool async)
    {
        await base.Update_Where_set_constant_using_ef_property(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_set_null(bool async)
    {
        await base.Update_Where_set_null(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_multiple_set(bool async)
    {
        await base.Update_Where_multiple_set(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Union_set_constant(bool async)
    {
        await base.Update_Union_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Concat_set_constant(bool async)
    {
        await base.Update_Concat_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Except_set_constant(bool async)
    {
        await base.Update_Except_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Intersect_set_constant(bool async)
    {
        await base.Update_Intersect_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_join_set_constant(bool async)
    {
        await base.Update_with_join_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_LeftJoin(bool async)
    {
        await base.Update_with_LeftJoin(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_LeftJoin_via_flattened_GroupJoin(bool async)
    {
        await base.Update_with_LeftJoin_via_flattened_GroupJoin(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_RightJoin(bool async)
    {
        await base.Update_with_RightJoin(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_cross_join_set_constant(bool async)
    {
        await base.Update_with_cross_join_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_cross_apply_set_constant(bool async)
    {
        await base.Update_with_cross_apply_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_outer_apply_set_constant(bool async)
    {
        await base.Update_with_outer_apply_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_cross_join_left_join_set_constant(bool async)
    {
        await base.Update_with_cross_join_left_join_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_cross_join_cross_apply_set_constant(bool async)
    {
        await base.Update_with_cross_join_cross_apply_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_cross_join_outer_apply_set_constant(bool async)
    {
        await base.Update_with_cross_join_outer_apply_set_constant(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_SelectMany_subquery_set_null(bool async)
    {
        await base.Update_Where_SelectMany_subquery_set_null(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_Join_set_property_from_joined_single_result_table(bool async)
    {
        await base.Update_Where_Join_set_property_from_joined_single_result_table(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_Join_set_property_from_joined_table(bool async)
    {
        await base.Update_Where_Join_set_property_from_joined_table(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_Where_Join_set_property_from_joined_single_result_scalar(bool async)
    {
        await base.Update_Where_Join_set_property_from_joined_single_result_scalar(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_two_inner_joins(bool async)
    {
        await base.Update_with_two_inner_joins(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_PK_pushdown_and_join_and_multiple_setters(bool async)
    {
        await base.Update_with_PK_pushdown_and_join_and_multiple_setters(async);
    }
}
