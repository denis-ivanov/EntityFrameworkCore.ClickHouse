using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.EntityFrameworkCore.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Types;

public class ClickHouseMapTypeTest : RelationalTypeTestBase<Dictionary<string, int>, ClickHouseMapTypeTest.MapFixture>
{
    public ClickHouseMapTypeTest(MapFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }

    [Fact(Skip = "Map values in JSON are not configured by this fixture.")]
    public override Task Query_property_within_json() => base.Query_property_within_json();

    [Fact(Skip = "Map values in JSON are not configured by this fixture.")]
    public override Task SaveChanges_within_json() => base.SaveChanges_within_json();

    [Fact(Skip = "Map values in JSON are not configured by this fixture.")]
    public override Task ExecuteUpdate_within_json_to_constant() => base.ExecuteUpdate_within_json_to_constant();

    [Fact(Skip = "Map values in JSON are not configured by this fixture.")]
    public override Task ExecuteUpdate_within_json_to_parameter() => base.ExecuteUpdate_within_json_to_parameter();

    [Fact(Skip = "Map values in JSON are not configured by this fixture.")]
    public override Task ExecuteUpdate_within_json_to_another_json_property() => base.ExecuteUpdate_within_json_to_another_json_property();

    [Fact(Skip = "Map values in JSON are not configured by this fixture.")]
    public override Task ExecuteUpdate_within_json_to_nonjson_column() => base.ExecuteUpdate_within_json_to_nonjson_column();

#if NET11_0_OR_GREATER
    [Fact(Skip = "Arrays of Map values are not configured by this fixture.")]
    public override Task Primitive_collection_in_query() => base.Primitive_collection_in_query();
#endif

    [Fact]
    public void Map_round_trips_populated_and_empty_values()
    {
        using var context = Fixture.CreateContext();
        var rows = context.Set<TypeEntity<Dictionary<string, int>>>().OrderBy(e => e.Id).ToArray();

        Assert.Collection(rows,
            row =>
            {
                Assert.Equal(1, row.Id);
                Assert.Equal(new[] { "alpha", "beta" }, row.Value.Keys.OrderBy(k => k));
                Assert.Equal(10, row.Value["alpha"]);
                Assert.Equal(20, row.Value["beta"]);
                Assert.Empty(row.OtherValue);
            },
            row =>
            {
                Assert.Equal(2, row.Id);
                Assert.Empty(row.Value);
                Assert.Equal(new[] { "alpha", "beta" }, row.OtherValue.Keys.OrderBy(k => k));
                Assert.Equal(10, row.OtherValue["alpha"]);
                Assert.Equal(20, row.OtherValue["beta"]);
            });
    }

    [Fact]
    public void Map_detects_in_place_value_changes()
    {
        using var context = Fixture.CreateContext();
        var entity = context.Set<TypeEntity<Dictionary<string, int>>>().Single(e => e.Id == 1);
        var property = context.Entry(entity).Property(e => e.Value);

        entity.Value["alpha"] = 11;
        context.ChangeTracker.DetectChanges();

        Assert.True(property.IsModified);
        Assert.Equal(10, property.OriginalValue["alpha"]);
        Assert.Equal(11, property.CurrentValue["alpha"]);
    }

    [Fact]
    public void Map_mapping_generates_typed_literals_for_populated_and_empty_values()
    {
        using var context = Fixture.CreateContext();
        var mapping = context.Model.FindEntityType(typeof(TypeEntity<Dictionary<string, int>>))!
            .FindProperty(nameof(TypeEntity<Dictionary<string, int>>.Value))!.GetRelationalTypeMapping();

        Assert.Equal("Map(String, Int32)", mapping.StoreType);
        Assert.Equal("CAST(map('alpha', 10, 'beta', 20) AS Map(String, Int32))", mapping.GenerateSqlLiteral(Fixture.Value));
        Assert.Equal("CAST(map() AS Map(String, Int32))", mapping.GenerateSqlLiteral(Fixture.OtherValue));
    }

    [Fact]
    public void Map_comparer_ignores_entry_order_but_detects_changed_values()
    {
        using var context = Fixture.CreateContext();
        var property = context.Model.FindEntityType(typeof(TypeEntity<Dictionary<string, int>>))!
            .FindProperty(nameof(TypeEntity<Dictionary<string, int>>.Value))!;
        var comparer = property.GetValueComparer()!;
        var first = Fixture.Value;
        var reversed = new Dictionary<string, int> { ["beta"] = 20, ["alpha"] = 10 };
        var changed = new Dictionary<string, int> { ["alpha"] = 11, ["beta"] = 20 };

        Assert.True(comparer.Equals(first, reversed));
        Assert.Equal(comparer.GetHashCode(first), comparer.GetHashCode(reversed));
        Assert.False(comparer.Equals(first, changed));
    }

    [Fact]
    public async Task Map_with_nullable_values_round_trips_as_parameter()
    {
        using var context = Fixture.CreateContext();
        var value = new Dictionary<string, int?> { ["null"] = null, ["number"] = 42 };

        var result = await context.Database.SqlQuery<Dictionary<string, int?>>($"SELECT {value} AS Value").SingleAsync();

        Assert.Null(result["null"]);
        Assert.Equal(42, result["number"]);
    }

    [Fact]
    public void Map_comparer_snapshots_nested_values_and_matches_duplicate_structural_keys()
    {
        using var context = Fixture.CreateContext();
        var mappings = context.GetService<IRelationalTypeMappingSource>();
        var nestedComparer = mappings.FindMapping(typeof(Dictionary<string, int[]>))!.Comparer;
        var source = new Dictionary<string, int[]> { ["a"] = [1, 2] };
        var snapshot = (Dictionary<string, int[]>)nestedComparer.Snapshot(source)!;

        source["a"][0] = 9;
        Assert.Equal(1, snapshot["a"][0]);
        Assert.False(nestedComparer.Equals(source, snapshot));

        var keyComparer = mappings.FindMapping(typeof(Dictionary<int[], int>))!.Comparer;
        var left = new Dictionary<int[], int> { [[1]] = 1, [[1]] = 1 };
        var right = new Dictionary<int[], int> { [[1]] = 1, [[1]] = 2 };
        Assert.False(keyComparer.Equals(left, right));
    }

    [Fact]
    public void Fixture_comparer_uses_dictionary_contents()
    {
        var equal = new Dictionary<string, int> { ["beta"] = 20, ["alpha"] = 10 };
        var changed = new Dictionary<string, int> { ["alpha"] = 10, ["beta"] = 21 };
        var missing = new Dictionary<string, int> { ["alpha"] = 10 };

        Assert.True(Fixture.Comparer(Fixture.Value, equal));
        Assert.False(Fixture.Comparer(Fixture.Value, changed));
        Assert.False(Fixture.Comparer(Fixture.Value, missing));
        Assert.True(Fixture.Comparer(new(), new()));
    }

    public class MapFixture : RelationalTypeFixtureBase<Dictionary<string, int>>
    {
        public override Dictionary<string, int> Value => new() { ["alpha"] = 10, ["beta"] = 20 };
        public override Dictionary<string, int> OtherValue => new();
        public override Func<Dictionary<string, int>, Dictionary<string, int>, bool> Comparer { get; }
            = (left, right) => ReferenceEquals(left, right)
                || (left is not null && right is not null && left.Count == right.Count
                    && left.All(pair => right.TryGetValue(pair.Key, out var value) && pair.Value == value));
        public override string StoreType => "Map(String, Int32)";

        protected override string StoreName => nameof(ClickHouseMapTypeTest);
        protected override ITestStoreFactory TestStoreFactory => ClickHouseTestStoreFactory.WithSynchronousMutations;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            var data = modelBuilder.Entity<TypeEntity<Dictionary<string, int>>>();
            data.ToTable("TypeEntity", table => table.UseMergeTreeEngine().WithOrderBy("tuple()"));
            data.Property(row => row.Id).ValueGeneratedNever();
            data.Property(row => row.Value).HasColumnType(StoreType);
            data.Property(row => row.OtherValue).HasColumnType(StoreType);
#if NET11_0_OR_GREATER
            data.Ignore(row => row.ArrayValue);
#endif
        }

        protected override async Task SeedAsync(DbContext context)
        {
            context.AddRange(
                CreateEntity(1, Value, OtherValue),
                CreateEntity(2, OtherValue, Value));
            await context.SaveChangesAsync();
        }

        private static TypeEntity<Dictionary<string, int>> CreateEntity(
            int id, Dictionary<string, int> value, Dictionary<string, int> otherValue)
            => new()
            {
                Id = id,
                Value = value,
                OtherValue = otherValue,
#if NET11_0_OR_GREATER
                ArrayValue = [],
#endif
            };
    }
}
