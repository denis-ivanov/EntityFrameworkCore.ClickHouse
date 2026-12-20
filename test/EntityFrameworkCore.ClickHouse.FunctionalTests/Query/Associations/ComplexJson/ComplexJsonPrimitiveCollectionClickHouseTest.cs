using Microsoft.EntityFrameworkCore.Query.Associations.ComplexJson;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.ComplexJson;

public class ComplexJsonPrimitiveCollectionClickHouseTest : ComplexJsonPrimitiveCollectionRelationalTestBase<ComplexJsonClickHouseFixture>
{
    public ComplexJsonPrimitiveCollectionClickHouseTest(ComplexJsonClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
