using Microsoft.EntityFrameworkCore.Query.Associations.OwnedJson;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.OwnedJson;

public class OwnedJsonProjectionClickHouseTest : OwnedJsonProjectionRelationalTestBase<OwnedJsonClickHouseFixture>
{
    public OwnedJsonProjectionClickHouseTest(OwnedJsonClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override Task SelectMany_nested_collection_on_required_associate(QueryTrackingBehavior queryTrackingBehavior) => base.SelectMany_nested_collection_on_required_associate(queryTrackingBehavior);

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override Task SelectMany_nested_collection_on_optional_associate(QueryTrackingBehavior queryTrackingBehavior) => base.SelectMany_nested_collection_on_optional_associate(queryTrackingBehavior);

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override Task SelectMany_associate_collection(QueryTrackingBehavior queryTrackingBehavior) => base.SelectMany_associate_collection(queryTrackingBehavior);
}
