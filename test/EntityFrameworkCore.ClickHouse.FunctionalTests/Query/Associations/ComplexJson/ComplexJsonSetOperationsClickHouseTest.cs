using Microsoft.EntityFrameworkCore.Query.Associations.ComplexJson;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.ComplexJson;

public class ComplexJsonSetOperationsClickHouseTest : ComplexJsonSetOperationsRelationalTestBase<ComplexJsonClickHouseFixture>
{
    public ComplexJsonSetOperationsClickHouseTest(ComplexJsonClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
