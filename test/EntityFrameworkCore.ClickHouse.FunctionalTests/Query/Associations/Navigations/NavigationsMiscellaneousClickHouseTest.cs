using Microsoft.EntityFrameworkCore.Query.Associations.Navigations;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.Navigations;

public class NavigationsMiscellaneousClickHouseTest : NavigationsMiscellaneousRelationalTestBase<NavigationsClickHouseFixture>
{
    public NavigationsMiscellaneousClickHouseTest(NavigationsClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
