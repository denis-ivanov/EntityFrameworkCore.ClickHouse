using Microsoft.EntityFrameworkCore.Query.Associations.Navigations;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.Navigations;

public class NavigationsIncludeClickHouseTest : NavigationsIncludeRelationalTestBase<NavigationsClickHouseFixture>
{
    public NavigationsIncludeClickHouseTest(NavigationsClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
