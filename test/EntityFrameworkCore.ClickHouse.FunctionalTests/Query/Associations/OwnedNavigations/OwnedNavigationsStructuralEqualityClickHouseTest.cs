using Microsoft.EntityFrameworkCore.Query.Associations.OwnedNavigations;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.OwnedNavigations;

public class OwnedNavigationsStructuralEqualityClickHouseTest : OwnedNavigationsStructuralEqualityRelationalTestBase<OwnedNavigationsClickHouseFixture>
{
    public OwnedNavigationsStructuralEqualityClickHouseTest(OwnedNavigationsClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
