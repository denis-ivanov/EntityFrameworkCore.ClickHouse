using Microsoft.EntityFrameworkCore.Query.Associations.ComplexJson;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.ComplexJson;

public class ComplexJsonStructuralEqualityClickHouseTest : ComplexJsonStructuralEqualityRelationalTestBase<ComplexJsonClickHouseFixture>
{
    public ComplexJsonStructuralEqualityClickHouseTest(ComplexJsonClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Nested_associate_with_parameter()
    {
        await base.Nested_associate_with_parameter();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Nested_collection_with_parameter()
    {
        await base.Nested_collection_with_parameter();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Not_equals()
    {
        await base.Not_equals();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Two_associates()
    {
        await base.Two_associates();
    }
}
