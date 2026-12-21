using Microsoft.EntityFrameworkCore.Query.Associations.OwnedNavigations;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.OwnedNavigations;

public class OwnedNavigationsPrimitiveCollectionClickHouseTest : OwnedNavigationsPrimitiveCollectionRelationalTestBase<OwnedNavigationsClickHouseFixture>
{
    public OwnedNavigationsPrimitiveCollectionClickHouseTest(OwnedNavigationsClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
