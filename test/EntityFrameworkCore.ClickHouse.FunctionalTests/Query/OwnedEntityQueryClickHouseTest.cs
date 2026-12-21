using ClickHouse.EntityFrameworkCore.Diagnostics;
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
#if NET11_0_OR_GREATER
using ClickHouse.Driver.ADO.Parameters;
using ClickHouse.EntityFrameworkCore.Extensions;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using System;
#endif
using System.Threading.Tasks;
using Xunit;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class OwnedEntityQueryClickHouseTest : OwnedEntityQueryRelationalTestBase
{
    public OwnedEntityQueryClickHouseTest(NonSharedFixture fixture) : base(fixture)
    {
    }

#if NET11_0_OR_GREATER
    [Fact]
    public override async Task Inconsistent_owned_entity_data_logs_warning_and_does_not_cause_identity_conflict()
    {
        var contextFactory = await InitializeNonSharedTest<Context38223>(
            onModelCreating: static model => model.Entity<Context38223.RootEntity>().Metadata
                .SetMergeTreeTableEngine().SetOrderBy(["tuple()"]),
            shouldLogCategory: static category => category == DbLoggerCategory.Query.Name,
            onConfiguring: static options => options.ConfigureWarnings(
                static warnings => warnings.Log(CoreEventId.InconsistentOwnedDataWarning)),
            seed: static async context =>
            {
                Context38223.RootEntity root = new()
                {
                    Id = Guid.NewGuid(),
                    Outer = new Context38223.Outer { RequiredProperty = 1, Inner = new Context38223.Inner { InnerProperty = 42 } }
                };
                context.Add(root);
                await context.SaveChangesAsync(TestContext.Current.CancellationToken);
                ClickHouseDbParameter id = new() { ParameterName = "id", ClickHouseType = "UUID", Value = root.Id };
                await context.Database.ExecuteSqlRawAsync(
                    "ALTER TABLE \"RootEntity\" UPDATE \"Outer_RequiredProperty\" = NULL WHERE \"Id\" = {{id:UUID}} SETTINGS mutations_sync = 1",
                    [id],
                    TestContext.Current.CancellationToken);
            });

        await using Context38223 context = contextFactory.CreateDbContext();
        ListLoggerFactory.Clear();

        Context38223.RootEntity root = await context.Set<Context38223.RootEntity>().SingleAsync(TestContext.Current.CancellationToken);
        Assert.Null(root.Outer);
        Assert.Contains(ListLoggerFactory.Log, static entry => entry.Id == CoreEventId.InconsistentOwnedDataWarning && entry.Level == LogLevel.Warning);

        root.Outer = new Context38223.Outer { RequiredProperty = 1, Inner = new Context38223.Inner { InnerProperty = 2 } };
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
    }
#endif

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Join_selects_with_duplicating_aliases_and_owned_expansion_uniquifies_correctly(bool async)
    {
        await base.Join_selects_with_duplicating_aliases_and_owned_expansion_uniquifies_correctly(async);
    }

#if NET10_0
    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
#else
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
#endif
    public override async Task Multilevel_owned_entities_determine_correct_nullability()
    {
        await base.Multilevel_owned_entities_determine_correct_nullability();
    }

#if NET10_0
    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
#else
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
#endif
    public override async Task Owned_entity_multiple_level_in_aggregate()
    {
        await base.Owned_entity_multiple_level_in_aggregate();
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Multiple_owned_reference_mapped_to_own_table_containing_owned_collection_in_split_query(bool async)
    {
        await base.Multiple_owned_reference_mapped_to_own_table_containing_owned_collection_in_split_query(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Owned_entity_with_all_null_properties_entity_equality_when_not_containing_another_owned_entity(bool async)
    {
        await base.Owned_entity_with_all_null_properties_entity_equality_when_not_containing_another_owned_entity(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Owned_entity_with_all_null_properties_in_compared_to_non_null_in_conditional_projection(bool async)
    {
        await base.Owned_entity_with_all_null_properties_in_compared_to_non_null_in_conditional_projection(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Owned_entity_with_all_null_properties_in_compared_to_null_in_conditional_projection(bool async)
    {
        await base.Owned_entity_with_all_null_properties_in_compared_to_null_in_conditional_projection(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Owned_entity_with_all_null_properties_materializes_when_not_containing_another_owned_entity(bool async)
    {
        await base.Owned_entity_with_all_null_properties_materializes_when_not_containing_another_owned_entity(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Owned_entity_with_all_null_properties_property_access_when_not_containing_another_owned_entity(bool async)
    {
        await base.Owned_entity_with_all_null_properties_property_access_when_not_containing_another_owned_entity(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Owned_reference_mapped_to_different_table_nested_updated_correctly_after_subquery_pushdown(bool async)
    {
        await base.Owned_reference_mapped_to_different_table_nested_updated_correctly_after_subquery_pushdown(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Owned_reference_mapped_to_different_table_updated_correctly_after_subquery_pushdown(bool async)
    {
        await base.Owned_reference_mapped_to_different_table_updated_correctly_after_subquery_pushdown(async);
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Accessing_scalar_property_in_derived_type_projection_does_not_load_owned_navigations()
    {
        await base.Accessing_scalar_property_in_derived_type_projection_does_not_load_owned_navigations();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Can_auto_include_navigation_from_model()
    {
        await base.Can_auto_include_navigation_from_model();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Correlated_subquery_with_owned_navigation_being_compared_to_null_works()
    {
        await base.Correlated_subquery_with_owned_navigation_being_compared_to_null_works();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Include_collection_for_entity_with_owned_type_works()
    {
        await base.Include_collection_for_entity_with_owned_type_works();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Nested_owned_required_dependents_are_materialized()
    {
        await base.Nested_owned_required_dependents_are_materialized();
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Projecting_correlated_collection_property_for_owned_entity(bool async)
    {
        await base.Projecting_correlated_collection_property_for_owned_entity(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Projecting_owned_collection_and_aggregate(bool async)
    {
        await base.Projecting_owned_collection_and_aggregate(async);
    }

#if NET10_0
    protected override ITestStoreFactory TestStoreFactory => ClickHouseTestStoreFactory.Instance;

    protected override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
    {
        return base.AddOptions(builder)
            .ConfigureWarnings(w => w
                .Ignore(ClickHouseEventId.ForeignKeyCreationIgnored)
                .Ignore(ClickHouseEventId.ForeignKeyRemovalIgnored));
    }
#else
    protected override ITestStoreFactory NonSharedTestStoreFactory => ClickHouseTestStoreFactory.Instance;
#endif
}
