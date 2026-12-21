using Microsoft.EntityFrameworkCore.Query.Associations.OwnedNavigations;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.OwnedNavigations;

public class OwnedNavigationsMiscellaneousClickHouseTest : OwnedNavigationsMiscellaneousRelationalTestBase<OwnedNavigationsClickHouseFixture>
{
    public OwnedNavigationsMiscellaneousClickHouseTest(OwnedNavigationsClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
