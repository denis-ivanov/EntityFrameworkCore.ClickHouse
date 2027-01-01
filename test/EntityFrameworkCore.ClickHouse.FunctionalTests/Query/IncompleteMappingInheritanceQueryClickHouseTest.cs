using Microsoft.EntityFrameworkCore.Query;
#if NET11_0_OR_GREATER
using Microsoft.EntityFrameworkCore.Query.Inheritance;
#endif
using System.Threading.Tasks;
using Xunit;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class IncompleteMappingInheritanceQueryClickHouseTest: TPHInheritanceQueryTestBase<IncompleteMappingInheritanceQueryClickHouseFixture>
{
    public IncompleteMappingInheritanceQueryClickHouseTest(IncompleteMappingInheritanceQueryClickHouseFixture fixture, ITestOutputHelper testOutputHelper) : base(fixture, testOutputHelper)
    {
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Can_insert_update_delete()
    {
        await base.Can_insert_update_delete();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Setting_foreign_key_to_a_different_type_throws()
    {
        await base.Setting_foreign_key_to_a_different_type_throws();
    }
}
