using Microsoft.EntityFrameworkCore.BulkUpdates;
using System.Threading.Tasks;
#if NET11_0_OR_GREATER
using Microsoft.EntityFrameworkCore.BulkUpdates.Inheritance;
#endif

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.BulkUpdates.Inheritance;

public class TPHInheritanceBulkUpdatesClickHouseTest : TPHInheritanceBulkUpdatesTestBase<TPHInheritanceBulkUpdatesClickHouseFixture>
{
    public TPHInheritanceBulkUpdatesClickHouseTest(TPHInheritanceBulkUpdatesClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_where_keyless_entity_mapped_to_sql_query(bool async)
    {
        await base.Delete_where_keyless_entity_mapped_to_sql_query(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_where_using_hierarchy(bool async)
    {
        await base.Update_where_using_hierarchy(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_GroupBy_Where_Select_First_3(bool async)
    {
        await base.Delete_GroupBy_Where_Select_First_3(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_where_using_hierarchy_derived(bool async)
    {
        await base.Delete_where_using_hierarchy_derived(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_derived_property_on_derived_type(bool async)
    {
        await base.Update_derived_property_on_derived_type(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_interface_in_property_expression(bool async)
    {
        await base.Update_with_interface_in_property_expression(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_where_using_hierarchy_derived(bool async)
    {
        await base.Update_where_using_hierarchy_derived(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_base_type_with_OfType(bool async)
    {
        await base.Update_base_type_with_OfType(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_base_type(bool async)
    {
        await base.Update_base_type(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_where_hierarchy(bool async)
    {
        await base.Delete_where_hierarchy(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_where_using_hierarchy(bool async)
    {
        await base.Delete_where_using_hierarchy(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_where_hierarchy_derived(bool async)
    {
        await base.Delete_where_hierarchy_derived(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_where_keyless_entity_mapped_to_sql_query(bool async)
    {
        await base.Update_where_keyless_entity_mapped_to_sql_query(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_base_property_on_derived_type(bool async)
    {
        await base.Update_base_property_on_derived_type(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_interface_in_EF_Property_in_property_expression(bool async)
    {
        await base.Update_with_interface_in_EF_Property_in_property_expression(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_base_and_derived_types(bool async)
    {
        await base.Update_base_and_derived_types(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_where_hierarchy_subquery(bool async)
    {
        await base.Delete_where_hierarchy_subquery(async);
    }
}
