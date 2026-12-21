using Microsoft.EntityFrameworkCore.Query.Associations.OwnedJson;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.OwnedJson;

public class OwnedJsonStructuralEqualityClickHouseTest : OwnedJsonStructuralEqualityRelationalTestBase<OwnedJsonClickHouseFixture>
{
    public OwnedJsonStructuralEqualityClickHouseTest(OwnedJsonClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
