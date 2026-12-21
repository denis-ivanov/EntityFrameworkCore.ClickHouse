using Microsoft.EntityFrameworkCore.Query.Associations.OwnedJson;
using Microsoft.EntityFrameworkCore.Query.Associations;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.OwnedJson;

public class OwnedJsonStructuralEqualityClickHouseTest : OwnedJsonStructuralEqualityRelationalTestBase<OwnedJsonClickHouseFixture>
{
    public OwnedJsonStructuralEqualityClickHouseTest(OwnedJsonClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }

#if NET10_0
    [Fact]
    public override async Task Contains_with_parameter()
    {
        var nested = Fixture.Data.RootEntities
            .Single(e => e.Name == "Root3_With_different_values")
            .RequiredAssociate.NestedCollection[0];

        await Assert.ThrowsAsync<InvalidOperationException>(() => AssertQuery(
            ss => ss.Set<RootEntity>()
                .Where(e => e.RequiredAssociate.NestedCollection.Contains(nested))));
    }

    [Fact]
    public override async Task Contains_with_operators_composed_on_the_collection()
    {
        var collection = Fixture.Data.RootEntities
            .Single(e => e.Name == "Root3_With_different_values")
            .RequiredAssociate.NestedCollection;

        await Assert.ThrowsAsync<InvalidOperationException>(() => AssertQuery(
            ss => ss.Set<RootEntity>()
                .Where(e => e.RequiredAssociate.NestedCollection
                    .Where(r => r.Int > collection[0].Int)
                    .Contains(collection[1]))));
    }

    [Fact]
    public override async Task Contains_with_nested_and_composed_operators()
    {
        var collection = Fixture.Data.RootEntities.Single(e => e.Name == "Root3_With_different_values").AssociateCollection;

        await Assert.ThrowsAsync<InvalidOperationException>(() => AssertQuery(
            ss => ss.Set<RootEntity>()
                .Where(e => e.AssociateCollection.Where(r => r.Id > collection[0].Id).Contains(collection[1]))));
    }
#endif
}
