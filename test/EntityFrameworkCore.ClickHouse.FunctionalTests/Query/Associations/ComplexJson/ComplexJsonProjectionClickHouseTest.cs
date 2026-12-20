using Microsoft.EntityFrameworkCore.Query.Associations.ComplexJson;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.ComplexJson;

public class ComplexJsonProjectionClickHouseTest : ComplexJsonProjectionRelationalTestBase<ComplexJsonClickHouseFixture>
{
    public ComplexJsonProjectionClickHouseTest(ComplexJsonClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
