using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class IncludeOneToOneClickHouseTest : IncludeOneToOneTestBase<IncludeOneToOneClickHouseTest.OneToOneQueryClickHouseFixture>
{
    public IncludeOneToOneClickHouseTest(OneToOneQueryClickHouseFixture fixture) : base(fixture)
    {
    }

    public class OneToOneQueryClickHouseFixture : OneToOneQueryFixtureBase, ITestSqlLoggerFactory
    {
        protected override ITestStoreFactory TestStoreFactory
            => ClickHouseTestStoreFactory.Instance;

        public TestSqlLoggerFactory TestSqlLoggerFactory
            => (TestSqlLoggerFactory)ListLoggerFactory;
    }
}
