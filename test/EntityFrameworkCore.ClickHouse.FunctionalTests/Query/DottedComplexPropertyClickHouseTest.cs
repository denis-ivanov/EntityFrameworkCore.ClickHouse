using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;
using System.Linq;
using Xunit;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class DottedComplexPropertyClickHouseTest(DottedComplexPropertyClickHouseTest.TraceFixture fixture)
    : IClassFixture<DottedComplexPropertyClickHouseTest.TraceFixture>
{
    [Theory]
    [InlineData(
        """CREATE TABLE otel_traces ("ResourceAttributes.ServiceName" String) ENGINE = Memory""",
        "INSERT INTO otel_traces VALUES ('checkout'), ('billing')")]
    [InlineData(
        "CREATE TABLE otel_traces (ResourceAttributes Tuple(ServiceName String, Region String)) ENGINE = Memory",
        "INSERT INTO otel_traces VALUES (('checkout', 'eu')), (('billing', 'eu'))")]
    public void Can_filter_and_project_a_dotted_column(string createTable, string insertRows)
    {
        var store = (ClickHouseTestStore)fixture.TestStore;
        store.ExecuteNonQuery(createTable);

        try
        {
            store.ExecuteNonQuery(insertRows);

            using var context = new TraceContext(store.AddProviderOptions(new DbContextOptionsBuilder()).Options);
            var serviceName = context.Set<OtelTrace>()
                .Where(trace => trace.ResourceAttributes.ServiceName == "checkout")
                .Select(trace => trace.ResourceAttributes.ServiceName)
                .Single();

            Assert.Equal("checkout", serviceName);
        }
        finally
        {
            store.ExecuteNonQuery("DROP TABLE otel_traces");
        }
    }

    public class TraceFixture : SharedStoreFixtureBase<PoolableDbContext>
    {
        protected override string StoreName => nameof(DottedComplexPropertyClickHouseTest);

        protected override ITestStoreFactory TestStoreFactory => ClickHouseTestStoreFactory.Instance;
    }

    private sealed class TraceContext(DbContextOptions options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OtelTrace>()
                .HasNoKey()
                .ToTable("otel_traces", table => table.ExcludeFromMigrations())
                .ComplexProperty(trace => trace.ResourceAttributes, attributes =>
                    attributes.Property(value => value.ServiceName)
                        .HasColumnName("ResourceAttributes.ServiceName"));
        }
    }

    private sealed class OtelTrace
    {
        public ResourceAttributes ResourceAttributes { get; set; } = new();
    }

    private sealed class ResourceAttributes
    {
        public string ServiceName { get; set; } = "";
    }
}
