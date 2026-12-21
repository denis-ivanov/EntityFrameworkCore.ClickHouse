using Microsoft.EntityFrameworkCore.Query.Associations.OwnedJson;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.OwnedJson;

public class OwnedJsonPrimitiveCollectionClickHouseTest : OwnedJsonPrimitiveCollectionRelationalTestBase<OwnedJsonClickHouseFixture>
{
    public OwnedJsonPrimitiveCollectionClickHouseTest(OwnedJsonClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
