using ClickHouse.EntityFrameworkCore.Diagnostics;
using ClickHouse.EntityFrameworkCore.Extensions;
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class InheritanceRelationshipsQueryClickHouseTest : InheritanceRelationshipsQueryRelationalTestBase<InheritanceRelationshipsQueryClickHouseTest.InheritanceRelationshipsQueryClickHouseFixture>
{
    public InheritanceRelationshipsQueryClickHouseTest(InheritanceRelationshipsQueryClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    public class InheritanceRelationshipsQueryClickHouseFixture : InheritanceRelationshipsQueryRelationalFixture
    {
        protected override ITestStoreFactory TestStoreFactory
            => ClickHouseTestStoreFactory.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
            => base.AddOptions(builder.UseClickHouse(static options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery))
                .ConfigureWarnings(w => w
                    .Ignore(ClickHouseEventId.ForeignKeyCreationIgnored)
                    .Ignore(ClickHouseEventId.ForeignKeyRemovalIgnored)));
    }
}
