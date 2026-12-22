using Microsoft.EntityFrameworkCore.Query.Associations.OwnedTableSplitting;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.OwnedTableSplitting;

public class OwnedTableSplittingStructuralEqualityClickHouseTest : OwnedTableSplittingStructuralEqualityRelationalTestBase<OwnedTableSplittingClickHouseFixture>
{
    public OwnedTableSplittingStructuralEqualityClickHouseTest(OwnedTableSplittingClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
