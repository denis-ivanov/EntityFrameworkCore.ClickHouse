using ClickHouse.Driver.ADO;
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.TestUtilities;
using System.Linq;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests;

public class VariantDataClickHouseTest : IClassFixture<VariantDataClickHouseTest.VariantFixture>
{    private readonly VariantFixture _fixture;

    public VariantDataClickHouseTest(VariantDataClickHouseTest.VariantFixture fixture)
    {
        _fixture = fixture;
    }

    private const string StoreType = "Variant(Int32, String, Array(Int32))";
    private const string Text = "O'Brien\\new\nline";


    [Fact]
    public void Can_round_trip_variant_alternatives_and_null()
    {
        using var context = _fixture.CreateContext();
        ((ClickHouseConnection)context.Database.GetDbConnection()).CustomSettings["mutations_sync"] = "1";
        context.AddRange(
            new Data { Id = 1, Value = 42 },
            new Data { Id = 2, Value = "42" },
            new Data { Id = 3, Value = new[] { 1, 2 } },
            new Data { Id = 4, Value = null },
            new Data { Id = 5, Value = Text });
        Assert.Equal(5, context.SaveChanges());
        context.ChangeTracker.Clear();

        var data = context.Set<Data>();

        var rows = data.OrderBy(row => row.Id).ToArray();

        Assert.Collection(rows,
            row => Assert.Equal(42, row.Value),
            row => Assert.Equal("42", row.Value),
            row => Assert.Equal([1, 2], Assert.IsType<int[]>(row.Value)),
            row => Assert.Null(row.Value),
            row => Assert.Equal(Text, row.Value));

        AssertVariantComparisons(data);

        rows[0].Value = "NULL";
        rows[1].Value = null;

        Assert.Equal(2, context.SaveChanges());

        context.ChangeTracker.Clear();

        var values = data.Where(row => row.Id <= 2).OrderBy(row => row.Id).Select(row => row.Value).ToArray();
        Assert.Equal(["NULL", null], values);
    }

    private static void AssertVariantComparisons(IQueryable<Data> data)
    {
        Assert.Equal(4, data.Single(row => row.Value == null).Id);
        Assert.Equal(2, data.Single(row => object.Equals(row.Value, "42")).Id);
        Assert.Equal(1, data.Single(row => row.Value!.Equals(42)).Id);
        Assert.Equal(5, data.Single(row => row.Value == (object)Text).Id);

        string target = "42";

        Assert.Equal(2, data.Single(row => object.Equals(target, row.Value)).Id);

        object boxed = target;

        var query = data.Where(row => row.Value == boxed);

        Assert.Equal(2, query.Single().Id);

        boxed = 42;

        Assert.Equal(1, query.Single().Id);
    }

    [Fact]
    public void Variant_requires_an_explicit_store_type()
    {
        using var context = _fixture.CreateContext();

        var source = context.GetService<IRelationalTypeMappingSource>();

        Assert.Null(source.FindMapping(typeof(object)));
        Assert.Null(source.FindMapping("Variant"));
        Assert.Null(source.FindMapping("Variant()"));
        Assert.Null(source.FindMapping(typeof(int), StoreType));

        var mapping = source.FindMapping(StoreType)!;

        Assert.Equal(typeof(object), mapping.ClrType);
        Assert.Equal(StoreType, mapping.StoreType);
    }

    public class VariantFixture : SharedStoreFixtureBase<PoolableDbContext>
    {
        protected override string StoreName => nameof(VariantDataClickHouseTest);

        protected override ITestStoreFactory TestStoreFactory => ClickHouseTestStoreFactory.Instance;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            var data = modelBuilder.Entity<Data>().ToTable("data", table => table.UseMergeTreeEngine().WithOrderBy("tuple()"));
            data.Property(row => row.Id).ValueGeneratedNever();
            data.Property(row => row.Value).HasColumnType(StoreType);
        }
    }

    private sealed class Data
    {
        public int Id { get; set; }
        public object? Value { get; set; }
    }
}
