using ClickHouse.EntityFrameworkCore.Diagnostics;
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.BulkUpdates;
using Microsoft.EntityFrameworkCore.TestUtilities;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.BulkUpdates;

public class NonSharedModelBulkUpdatesClickHouseTest : NonSharedModelBulkUpdatesRelationalTestBase
{
    public NonSharedModelBulkUpdatesClickHouseTest(NonSharedFixture fixture)
        : base(fixture)
    {
    }

#if NET10_0
    protected override ITestStoreFactory TestStoreFactory
        => ClickHouseTestStoreFactory.Instance;
#else
    protected override ITestStoreFactory NonSharedTestStoreFactory
        => ClickHouseTestStoreFactory.Instance;
    
    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_complex_type_property_with_view_mapping(bool async)
    {
        await base.Update_complex_type_property_with_view_mapping(async);
    }
#endif

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_aggregate_root_when_eager_loaded_owned_collection(bool async)
    {
        await base.Delete_aggregate_root_when_eager_loaded_owned_collection(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_with_view_mapping(bool async)
    {
        await base.Delete_with_view_mapping(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_complex_type_with_view_mapping(bool async)
    {
        await base.Update_complex_type_with_view_mapping(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_main_table_in_entity_with_entity_splitting(bool async)
    {
        await base.Update_main_table_in_entity_with_entity_splitting(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_non_main_table_in_entity_with_entity_splitting(bool async)
    {
        await base.Update_non_main_table_in_entity_with_entity_splitting(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_view_mapping(bool async)
    {
        await base.Update_with_view_mapping(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_aggregate_root_when_table_sharing_with_owned(bool async)
    {
        await base.Delete_aggregate_root_when_table_sharing_with_owned(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_predicate_based_on_optional_navigation(bool async)
    {
        await base.Delete_predicate_based_on_optional_navigation(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_with_owned_collection_and_non_natively_translatable_query(bool async)
    {
        await base.Delete_with_owned_collection_and_non_natively_translatable_query(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Delete_entity_with_auto_include(bool async)
    {
        await base.Delete_entity_with_auto_include(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Replace_ColumnExpression_in_column_setter(bool async)
    {
        await base.Replace_ColumnExpression_in_column_setter(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_non_owned_property_on_entity_with_owned(bool async)
    {
        await base.Update_non_owned_property_on_entity_with_owned(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_non_owned_property_on_entity_with_owned2(bool async)
    {
        await base.Update_non_owned_property_on_entity_with_owned2(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_non_owned_property_on_entity_with_owned_in_join(bool async)
    {
        await base.Update_non_owned_property_on_entity_with_owned_in_join(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_owned_and_non_owned_properties_with_table_sharing(bool async)
    {
        await base.Update_owned_and_non_owned_properties_with_table_sharing(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Update_with_alias_uniquification_in_setter_subquery(bool async)
    {
        await base.Update_with_alias_uniquification_in_setter_subquery(async);
    }
    
#if NET10_0    
    protected override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
    {
        return base.AddOptions(builder)
            .ConfigureWarnings(w => w
                .Ignore(ClickHouseEventId.ForeignKeyCreationIgnored)
                .Ignore(ClickHouseEventId.ForeignKeyRemovalIgnored));
    }
#endif
}
