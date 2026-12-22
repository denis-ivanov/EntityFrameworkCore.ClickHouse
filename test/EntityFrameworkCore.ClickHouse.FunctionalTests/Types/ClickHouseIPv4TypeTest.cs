using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.EntityFrameworkCore.Types;
using System.Net;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Types;

public class ClickHouseIPv4TypeTest : RelationalTypeTestBase<IPAddress, ClickHouseIPv4TypeTest.IPv4Fixture>
{
    public ClickHouseIPv4TypeTest(IPv4Fixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }

    [Fact]
    public override Task Query_property_within_json() => base.Query_property_within_json();

    [Fact(Skip = "The inherited test requires relational transactions, which ClickHouse does not support.")]
    public override Task SaveChanges_within_json() => base.SaveChanges_within_json();

    [Fact(Skip = "The inherited test requires relational transactions, which ClickHouse does not support.")]
    public override Task ExecuteUpdate_within_json_to_constant() => base.ExecuteUpdate_within_json_to_constant();

    [Fact(Skip = "The inherited test requires relational transactions, which ClickHouse does not support.")]
    public override Task ExecuteUpdate_within_json_to_parameter() => base.ExecuteUpdate_within_json_to_parameter();

    [Fact(Skip = "The inherited test requires relational transactions, which ClickHouse does not support.")]
    public override Task ExecuteUpdate_within_json_to_another_json_property()
        => base.ExecuteUpdate_within_json_to_another_json_property();

    [Fact(Skip = "The inherited test requires relational transactions, which ClickHouse does not support.")]
    public override Task ExecuteUpdate_within_json_to_nonjson_column() => base.ExecuteUpdate_within_json_to_nonjson_column();

#if NET11_0_OR_GREATER
    [Fact(Skip = "IPAddress arrays are not configured by this fixture.")]
    public override Task Primitive_collection_in_query() => base.Primitive_collection_in_query();
#endif

    public class IPv4Fixture : RelationalTypeFixtureBase<IPAddress>
    {
        public override IPAddress Value => IPAddress.Parse("192.0.2.1");
        public override IPAddress OtherValue => IPAddress.Parse("203.0.113.8");
        public override string StoreType => "IPv4";

        protected override string StoreName => nameof(ClickHouseIPv4TypeTest);
        protected override ITestStoreFactory TestStoreFactory => ClickHouseTestStoreFactory.WithSynchronousMutations;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            var data = modelBuilder.Entity<TypeEntity<IPAddress>>();
            data.ToTable("TypeEntity", table => table.UseMergeTreeEngine().WithOrderBy("tuple()"));
            data.Property(row => row.Id).ValueGeneratedNever();
            data.Property(row => row.Value).HasColumnType(StoreType);
            data.Property(row => row.OtherValue).HasColumnType("Nullable(IPv4)").IsRequired(false);
            var json = modelBuilder.Entity<JsonTypeEntity<IPAddress>>();
            json.ToTable("JsonTypeEntity", table => table.UseMergeTreeEngine().WithOrderBy("tuple()"));
            json.Property(row => row.Id).ValueGeneratedNever();
            json.Property(row => row.Value).HasColumnType(StoreType);
            json.Property(row => row.OtherValue).HasColumnType(StoreType);
            json.ComplexProperty(row => row.JsonContainer, container =>
            {
                container.ToJson();
                container.Property(row => row.Value).HasColumnType(StoreType);
                container.Property(row => row.OtherValue).HasColumnType(StoreType);
            });
#if NET11_0_OR_GREATER
            data.Ignore(row => row.ArrayValue);
#endif
        }

        protected override async Task SeedAsync(DbContext context)
        {
            context.AddRange(CreateEntity(1, Value, OtherValue), CreateEntity(2, OtherValue, Value));
            context.AddRange(
                new JsonTypeEntity<IPAddress>
                {
                    Id = 1, Value = Value, OtherValue = OtherValue,
                    JsonContainer = new JsonContainer<IPAddress> { Value = Value, OtherValue = OtherValue }
                },
                new JsonTypeEntity<IPAddress>
                {
                    Id = 2, Value = OtherValue, OtherValue = Value,
                    JsonContainer = new JsonContainer<IPAddress> { Value = OtherValue, OtherValue = Value }
                });
            await context.SaveChangesAsync();
        }

        private static TypeEntity<IPAddress> CreateEntity(int id, IPAddress value, IPAddress otherValue)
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
