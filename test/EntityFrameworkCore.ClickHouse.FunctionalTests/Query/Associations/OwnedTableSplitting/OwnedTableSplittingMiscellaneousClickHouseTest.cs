using Microsoft.EntityFrameworkCore.Query.Associations.OwnedTableSplitting;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.OwnedTableSplitting;

public class OwnedTableSplittingMiscellaneousClickHouseTest : OwnedTableSplittingMiscellaneousRelationalTestBase<OwnedTableSplittingClickHouseFixture>
{
    public OwnedTableSplittingMiscellaneousClickHouseTest(OwnedTableSplittingClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
