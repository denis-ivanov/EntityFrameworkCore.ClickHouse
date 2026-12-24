using ClickHouse.EntityFrameworkCore.Diagnostics;
using ClickHouse.EntityFrameworkCore.Extensions;
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
#if NET11_0_OR_GREATER
using Microsoft.EntityFrameworkCore.Query.Inheritance;
#endif
using Microsoft.EntityFrameworkCore.TestUtilities;
using System.Threading.Tasks;
using Xunit;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class TPCRelationshipsQueryClickHouseTest : TPCRelationshipsQueryTestBase<TPCRelationshipsQueryClickHouseTest.TPCRelationshipsQueryClickHouseFixture>
{
    public TPCRelationshipsQueryClickHouseTest(TPCRelationshipsQueryClickHouseFixture fixture) : base(fixture)
    {
    }

    public class TPCRelationshipsQueryClickHouseFixture : TPCRelationshipsQueryRelationalFixture
    {
        protected override ITestStoreFactory TestStoreFactory
            => ClickHouseTestStoreFactory.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
            => base.AddOptions(builder.UseClickHouse(static options => options.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery)))
                .ConfigureWarnings(w => w
                    .Ignore(ClickHouseEventId.ForeignKeyCreationIgnored)
                    .Ignore(ClickHouseEventId.ForeignKeyRemovalIgnored));
    }
}
