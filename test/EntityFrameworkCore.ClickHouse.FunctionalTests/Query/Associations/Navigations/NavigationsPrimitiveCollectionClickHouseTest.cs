using Microsoft.EntityFrameworkCore.Query.Associations.Navigations;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.Navigations;

public class NavigationsPrimitiveCollectionClickHouseTest : NavigationsPrimitiveCollectionRelationalTestBase<NavigationsClickHouseFixture>
{
    public NavigationsPrimitiveCollectionClickHouseTest(NavigationsClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
