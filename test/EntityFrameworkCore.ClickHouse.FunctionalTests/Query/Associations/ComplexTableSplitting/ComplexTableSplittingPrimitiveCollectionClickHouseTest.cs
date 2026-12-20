using Microsoft.EntityFrameworkCore.Query.Associations.ComplexTableSplitting;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.ComplexTableSplitting;

public class ComplexTableSplittingPrimitiveCollectionClickHouseTest : ComplexTableSplittingPrimitiveCollectionRelationalTestBase<ComplexTableSplittingClickHouseFixture>
{
    public ComplexTableSplittingPrimitiveCollectionClickHouseTest(ComplexTableSplittingClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
