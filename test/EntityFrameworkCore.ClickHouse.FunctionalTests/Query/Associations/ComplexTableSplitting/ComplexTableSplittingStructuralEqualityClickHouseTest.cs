using Microsoft.EntityFrameworkCore.Query.Associations.ComplexTableSplitting;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.ComplexTableSplitting;

public class ComplexTableSplittingStructuralEqualityClickHouseTest : ComplexTableSplittingStructuralEqualityRelationalTestBase<ComplexTableSplittingClickHouseFixture>
{
    public ComplexTableSplittingStructuralEqualityClickHouseTest(ComplexTableSplittingClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
