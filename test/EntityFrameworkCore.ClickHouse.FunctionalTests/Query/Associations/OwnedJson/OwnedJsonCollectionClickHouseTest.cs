using Microsoft.EntityFrameworkCore.Query.Associations.OwnedJson;
using Microsoft.EntityFrameworkCore.Query.Associations;
using System.Linq;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.OwnedJson;

public class OwnedJsonCollectionClickHouseTest : OwnedJsonCollectionRelationalTestBase<OwnedJsonClickHouseFixture>
{
    public OwnedJsonCollectionClickHouseTest(OwnedJsonClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }

    [Fact]
    public override Task Distinct_over_projected_filtered_nested_collection()
        => AssertQuery(ss => ss.Set<RootEntity>().Where(e =>
            e.AssociateCollection.Select(r => r.NestedCollection.Where(n => n.Int == 8)).Distinct().Count() == 2));

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override Task Distinct_over_projected_nested_collection() => base.Distinct_over_projected_nested_collection();
}
