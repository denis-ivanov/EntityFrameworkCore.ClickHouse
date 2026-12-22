using Microsoft.EntityFrameworkCore.Query.Associations.OwnedTableSplitting;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.OwnedTableSplitting;

public class OwnedTableSplittingProjectionClickHouseTest : OwnedTableSplittingProjectionRelationalTestBase<OwnedTableSplittingClickHouseFixture>
{
    public OwnedTableSplittingProjectionClickHouseTest(OwnedTableSplittingClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
