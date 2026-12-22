using Microsoft.EntityFrameworkCore.Query.Associations.OwnedTableSplitting;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.OwnedTableSplitting;

public class OwnedTableSplittingPrimitiveCollectionClickHouseTest : OwnedTableSplittingPrimitiveCollectionRelationalTestBase<OwnedTableSplittingClickHouseFixture>
{
    public OwnedTableSplittingPrimitiveCollectionClickHouseTest(OwnedTableSplittingClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
