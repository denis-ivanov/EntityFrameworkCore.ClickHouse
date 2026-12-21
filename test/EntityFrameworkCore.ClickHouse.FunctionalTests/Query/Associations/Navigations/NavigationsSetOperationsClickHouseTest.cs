using ClickHouse.Driver;
using Microsoft.EntityFrameworkCore.Query.Associations.Navigations;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.Navigations;

public class NavigationsSetOperationsClickHouseTest : NavigationsSetOperationsRelationalTestBase<NavigationsClickHouseFixture>
{
    public NavigationsSetOperationsClickHouseTest(NavigationsClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }

    [Theory]
    public override async Task Over_assocate_collection_Select_nested_with_aggregates_projected(QueryTrackingBehavior queryTrackingBehavior)
    {
        var exception = await Assert.ThrowsAsync<ClickHouseServerException>(() => base.Over_assocate_collection_Select_nested_with_aggregates_projected(queryTrackingBehavior));
        Assert.Contains(ClickHouseErrorCodes.NotImplemented, exception.Message);
    }
}
