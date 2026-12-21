using Microsoft.EntityFrameworkCore.Query.Associations.OwnedJson;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.OwnedJson;

public class OwnedJsonMiscellaneousClickHouseTest : OwnedJsonMiscellaneousRelationalTestBase<OwnedJsonClickHouseFixture>
{
    public OwnedJsonMiscellaneousClickHouseTest(OwnedJsonClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
