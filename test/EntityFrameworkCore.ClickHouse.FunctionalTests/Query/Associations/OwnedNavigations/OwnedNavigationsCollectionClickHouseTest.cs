using ClickHouse.Driver;
using Microsoft.EntityFrameworkCore.Query.Associations.OwnedNavigations;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.OwnedNavigations;

public class OwnedNavigationsCollectionClickHouseTest : OwnedNavigationsCollectionRelationalTestBase<OwnedNavigationsClickHouseFixture>
{
    public OwnedNavigationsCollectionClickHouseTest(OwnedNavigationsClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }

    [Fact]
    public override async Task Distinct()
    {
        var exception = await Assert.ThrowsAsync<ClickHouseServerException>(async () => await base.Distinct());
        Assert.Contains(ClickHouseErrorCodes.NotImplemented, exception.Message);
    }

    [Theory]
    public override Task Distinct_projected(QueryTrackingBehavior queryTrackingBehavior) => base.Distinct_projected(queryTrackingBehavior);

    [Fact]
    public override async Task GroupBy()
    {
        var exception = await Assert.ThrowsAsync<ClickHouseServerException>(() => base.GroupBy());
        Assert.Contains(ClickHouseErrorCodes.NotImplemented, exception.Message);
    }

    [Fact]
    public override async Task Select_within_Select_within_Select_with_aggregates()
    {
        var exception = await Assert.ThrowsAsync<ClickHouseServerException>(() => base.Select_within_Select_within_Select_with_aggregates());
        Assert.Contains(ClickHouseErrorCodes.NotImplemented, exception.Message);
    }
}
