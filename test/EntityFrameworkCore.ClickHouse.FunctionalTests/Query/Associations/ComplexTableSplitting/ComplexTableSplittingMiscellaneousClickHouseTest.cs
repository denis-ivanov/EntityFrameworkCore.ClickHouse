using Microsoft.EntityFrameworkCore.Query.Associations.ComplexTableSplitting;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.ComplexTableSplitting;

public class ComplexTableSplittingMiscellaneousClickHouseTest : ComplexTableSplittingMiscellaneousRelationalTestBase<ComplexTableSplittingClickHouseFixture>
{
    public ComplexTableSplittingMiscellaneousClickHouseTest(ComplexTableSplittingClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
