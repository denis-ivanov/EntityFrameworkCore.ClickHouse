using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.EntityFrameworkCore.Types;
using System.Linq;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Types;

public class VariantDataClickHouseTest : RelationalTypeTestBase<object, VariantDataClickHouseTest.VariantFixture>
{
    private const string VariantInJson = "The provider has no JSON reader/writer for Variant values.";

    public VariantDataClickHouseTest(VariantFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }

    [Fact]
    public void Can_round_trip_variant_alternatives_and_null()
    {
        const string text = "O'Brien\\new\nline";

        using var context = Fixture.CreateContext();
        context.AddRange(
            CreateEntity(3, new[] { 1, 2 }, Fixture.OtherValue),
            CreateEntity(4, null, Fixture.OtherValue),
            CreateEntity(5, text, Fixture.OtherValue));
        Assert.Equal(3, context.SaveChanges());
        context.ChangeTracker.Clear();

        var data = context.Set<TypeEntity<object>>();
        var rows = data.OrderBy(row => row.Id).ToArray();

        Assert.Collection(rows,
            row => Assert.Equal("42", row.Value),
            row => Assert.Equal(42, row.Value),
            row => Assert.Equal([1, 2], Assert.IsType<int[]>(row.Value)),
            row => Assert.Null(row.Value),
            row => Assert.Equal(text, row.Value));

        Assert.Equal(4, data.Single(row => row.Value == null).Id);
        Assert.Equal(5, data.Single(row => row.Value == (object)text).Id);

        rows[2].Value = "NULL";
        rows[4].Value = null!;

        Assert.Equal(2, context.SaveChanges());

        context.ChangeTracker.Clear();

        var values = data.Where(row => row.Id == 3 || row.Id == 5)
            .OrderBy(row => row.Id)
            .Select(row => row.Value)
            .ToArray();
        Assert.Equal<object?>(["NULL", null], values);
    }

    [Fact]
    public void Comparisons_distinguish_integer_and_string_alternatives()
    {
        using var context = Fixture.CreateContext();
        var data = context.Set<TypeEntity<object>>();

        Assert.Equal(1, data.Single(row => object.Equals(row.Value, "42")).Id);
        Assert.Equal(2, data.Single(row => row.Value.Equals(42)).Id);

        string target = "42";
        Assert.Equal(1, data.Single(row => object.Equals(target, row.Value)).Id);

        object boxed = target;
        var query = data.Where(row => row.Value == boxed);
        Assert.Equal(1, query.Single().Id);

        boxed = 42;
        Assert.Equal(2, query.Single().Id);
    }

    [Fact]
    public void Variant_requires_an_explicit_store_type()
    {
        using var context = Fixture.CreateContext();
        var source = context.GetService<IRelationalTypeMappingSource>();

        Assert.Null(source.FindMapping(typeof(object)));
        Assert.Null(source.FindMapping("Variant"));
        Assert.Null(source.FindMapping("Variant()"));
        Assert.Null(source.FindMapping(typeof(int), Fixture.StoreType));

        var mapping = source.FindMapping(Fixture.StoreType)!;

        Assert.Equal(typeof(object), mapping.ClrType);
        Assert.Equal(Fixture.StoreType, mapping.StoreType);
    }

    [Fact(Skip = VariantInJson)]
    public override Task Query_property_within_json() => base.Query_property_within_json();

    [Fact(Skip = VariantInJson)]
    public override Task SaveChanges_within_json() => base.SaveChanges_within_json();

    [Fact(Skip = VariantInJson)]
    public override Task ExecuteUpdate_within_json_to_parameter() => base.ExecuteUpdate_within_json_to_parameter();

    [Fact(Skip = VariantInJson)]
    public override Task ExecuteUpdate_within_json_to_constant() => base.ExecuteUpdate_within_json_to_constant();

    [Fact(Skip = VariantInJson)]
    public override Task ExecuteUpdate_within_json_to_another_json_property()
        => base.ExecuteUpdate_within_json_to_another_json_property();

    [Fact(Skip = VariantInJson)]
    public override Task ExecuteUpdate_within_json_to_nonjson_column() => base.ExecuteUpdate_within_json_to_nonjson_column();

#if NET11_0_OR_GREATER
    [Fact(Skip = "The provider does not map object[] to Array(Variant(...)).")]
    public override Task Primitive_collection_in_query() => base.Primitive_collection_in_query();
#endif

    private static TypeEntity<object> CreateEntity(int id, object? value, object otherValue)
        => new()
        {
            Id = id,
            Value = value!,
            OtherValue = otherValue,
#if NET11_0_OR_GREATER
            ArrayValue = [],
#endif
        };

    public class VariantFixture : RelationalTypeFixtureBase<object>
    {
        public override object Value => "42";
        public override object OtherValue => 42;
        public override string StoreType => "Variant(Int32, String, Array(Int32))";

        protected override string StoreName => nameof(VariantDataClickHouseTest);
        protected override ITestStoreFactory TestStoreFactory => ClickHouseTestStoreFactory.WithSynchronousMutations;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            // The base model also requires Variant inside JSON and, on .NET 11, Array(Variant).
            var data = modelBuilder.Entity<TypeEntity<object>>();
            data.ToTable("TypeEntity", table => table.UseMergeTreeEngine().WithOrderBy("tuple()"));
            data.Property(row => row.Id).ValueGeneratedNever();
            data.Property(row => row.Value).HasColumnType(StoreType).IsRequired(false);
            data.Property(row => row.OtherValue).HasColumnType(StoreType);
#if NET11_0_OR_GREATER
            data.Ignore(row => row.ArrayValue);
#endif
        }

        protected override async Task SeedAsync(DbContext context)
        {
            context.AddRange(CreateEntity(1, Value, OtherValue), CreateEntity(2, OtherValue, Value));
            await context.SaveChangesAsync();
        }
    }
}
