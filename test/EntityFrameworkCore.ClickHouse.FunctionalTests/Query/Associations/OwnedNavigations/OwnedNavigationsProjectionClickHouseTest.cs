using Microsoft.EntityFrameworkCore.Query.Associations.OwnedNavigations;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.OwnedNavigations;

public class OwnedNavigationsProjectionClickHouseTest : OwnedNavigationsProjectionRelationalTestBase<OwnedNavigationsClickHouseFixture>
{
    public OwnedNavigationsProjectionClickHouseTest(OwnedNavigationsClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
