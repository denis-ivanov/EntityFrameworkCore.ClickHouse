using ClickHouse.EntityFrameworkCore.Diagnostics;
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class NullKeysClickHouseTest : NullKeysTestBase<NullKeysClickHouseTest.NullKeysClickHouseFixture>
{
    public NullKeysClickHouseTest(NullKeysClickHouseFixture fixture) : base(fixture)
    {
    }

    public class NullKeysClickHouseFixture : NullKeysFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory
            => ClickHouseTestStoreFactory.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
        {
            return base.AddOptions(builder)
                .ConfigureWarnings(w => w
                    .Ignore(ClickHouseEventId.ForeignKeyCreationIgnored)
                    .Ignore(ClickHouseEventId.ForeignKeyRemovalIgnored));
        }
    }
}
