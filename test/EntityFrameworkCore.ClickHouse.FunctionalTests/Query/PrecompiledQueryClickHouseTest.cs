#if NET11_0_OR_GREATER
using ClickHouse.EntityFrameworkCore.Extensions;
#endif
using ClickHouse.EntityFrameworkCore.Diagnostics;
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
#if NET11_0_OR_GREATER
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
#endif
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
#if NET11_0_OR_GREATER
using System.Text.Json;
#endif
using System.Threading.Tasks;
using Xunit;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class PrecompiledQueryClickHouseTest : PrecompiledQueryRelationalTestBase, IClassFixture<PrecompiledQueryClickHouseTest.PrecompiledQueryClickHouseFixture>
{
    public PrecompiledQueryClickHouseTest(PrecompiledQueryClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task BinaryExpression()
    {
        await base.BinaryExpression();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Contains_with_parameterized_collection()
    {
        await base.Contains_with_parameterized_collection();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task NotParameterizedAttribute_with_constant()
    {
        await base.NotParameterizedAttribute_with_constant();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_AverageAsync()
    {
        await base.Terminating_AverageAsync();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_ToArray()
    {
        await base.Terminating_ToArray();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_ToDictionaryAsync()
    {
        await base.Terminating_ToDictionaryAsync();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_ToHashSet()
    {
        await base.Terminating_ToHashSet();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_ToList()
    {
        await base.Terminating_ToList();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_ToListAsync()
    {
        await base.Terminating_ToListAsync();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_CountAsync()
    {
        await base.Terminating_CountAsync();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_ElementAt()
    {
        await base.Terminating_ElementAt();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_ElementAtAsync()
    {
        await base.Terminating_ElementAtAsync();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_LastAsync()
    {
        await base.Terminating_LastAsync();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_LastOrDefault()
    {
        await base.Terminating_LastOrDefault();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_LongCountAsync()
    {
        await base.Terminating_LongCountAsync();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_Sum()
    {
        await base.Terminating_Sum();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_SumAsync()
    {
        await base.Terminating_SumAsync();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_ExecuteDelete()
    {
        await base.Terminating_ExecuteDelete();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_ExecuteDeleteAsync()
    {
        await base.Terminating_ExecuteDeleteAsync();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_ExecuteUpdate_with_lambda()
    {
        await base.Terminating_ExecuteUpdate_with_lambda();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_ExecuteUpdate_without_lambda()
    {
        await base.Terminating_ExecuteUpdate_without_lambda();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_ExecuteUpdateAsync_with_lambda()
    {
        await base.Terminating_ExecuteUpdateAsync_with_lambda();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Terminating_ExecuteUpdateAsync_without_lambda()
    {
        await base.Terminating_ExecuteUpdateAsync_without_lambda();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task UnionOnEntitiesWithJson()
    {
        await base.UnionOnEntitiesWithJson();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task ConcatOnEntitiesWithJson()
    {
        await base.ConcatOnEntitiesWithJson();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task IntersectOnEntitiesWithJson()
    {
        await base.IntersectOnEntitiesWithJson();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task ExceptOnEntitiesWithJson()
    {
        await base.ExceptOnEntitiesWithJson();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task ValuesExpression()
    {
        await base.ValuesExpression();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Two_captured_variables_in_different_lambdas()
    {
        await base.Two_captured_variables_in_different_lambdas();
    }

    public class PrecompiledQueryClickHouseFixture : PrecompiledQueryRelationalFixture
    {
        protected override ITestStoreFactory TestStoreFactory
            => ClickHouseTestStoreFactory.Instance;

        public override PrecompiledQueryTestHelpers PrecompiledQueryTestHelpers
            => ClickHousePrecompiledQueryTestHelpers.Instance;
#if NET11_0_OR_GREATER

        protected override async Task SeedAsync(PrecompiledQueryContext context)
        {
            // The base fixture uses a lightweight UPDATE. ClickHouse requires both block columns at creation.
            await context.Database.ExecuteSqlRawAsync(
                """
                CREATE TABLE "EntitiesWithPrimitiveCollection" ("Id" Int32, "Tags" Nullable(String))
                ENGINE = MergeTree ORDER BY tuple()
                SETTINGS enable_block_number_column = 1, enable_block_offset_column = 1
                """,
                TestContext.Current.CancellationToken);

            await base.SeedAsync(context);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);

            // The specification fixture seeds a JSON null token into this collection column.
            modelBuilder.Entity<EntityWithPrimitiveCollection>()
                .ToTable(table => table.ExcludeFromMigrations())
                .Property(entity => entity.Tags)
                .HasConversion(
                    static tags => JsonSerializer.Serialize(tags, (JsonSerializerOptions?)null),
                    static json => JsonSerializer.Deserialize<string[]>(json, (JsonSerializerOptions?)null),
                    ValueComparer.CreateDefault<string[]>(favorStructuralComparisons: true));

            foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
            {
                entityType.SetMergeTreeTableEngine().SetOrderBy(["tuple()"]);
            }
        }
#else
        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
        {
            return base.AddOptions(builder)
                .ConfigureWarnings(w => w
                    .Ignore(ClickHouseEventId.ForeignKeyCreationIgnored)
                    .Ignore(ClickHouseEventId.ForeignKeyRemovalIgnored));
        }
#endif
    }
}
