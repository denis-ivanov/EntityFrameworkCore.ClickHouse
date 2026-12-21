using Microsoft.EntityFrameworkCore.Query.Associations.Navigations;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.Navigations;

public class NavigationsProjectionClickHouseTest : NavigationsProjectionRelationalTestBase<NavigationsClickHouseFixture>
{
    public NavigationsProjectionClickHouseTest(NavigationsClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
