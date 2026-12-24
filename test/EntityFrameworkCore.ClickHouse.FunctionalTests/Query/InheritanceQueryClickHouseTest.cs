using Microsoft.EntityFrameworkCore.Query;
#if NET11_0_OR_GREATER
using Microsoft.EntityFrameworkCore.Query.Inheritance;
#endif
using System.Threading.Tasks;
using Xunit;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class InheritanceQueryClickHouseTest : TPHInheritanceQueryTestBase<TPHInheritanceQueryClickHouseFixture>
{
    public InheritanceQueryClickHouseTest(TPHInheritanceQueryClickHouseFixture fixture, ITestOutputHelper testOutputHelper) : base(fixture, testOutputHelper)
    {
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Can_include_prey(bool async)
    {
        await base.Can_include_prey(async);
    }

#if NET10_0
    [ConditionalFact(Skip = ClickHouseSkipReasons.Tbd)]
#else
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
#endif
    public override async Task Can_insert_update_delete()
    {
        await base.Can_insert_update_delete();
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Can_query_all_animals(bool async)
    {
        await base.Can_query_all_animals(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Can_use_of_type_animal(bool async)
    {
        await base.Can_use_of_type_animal(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Can_use_of_type_bird_with_projection(bool async)
    {
        await base.Can_use_of_type_bird_with_projection(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Discriminator_used_when_projection_over_derived_type2(bool async)
    {
        await base.Discriminator_used_when_projection_over_derived_type2(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Selecting_only_base_properties_on_base_type(bool async)
    {
        await base.Selecting_only_base_properties_on_base_type(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Selecting_only_base_properties_on_derived_type(bool async)
    {
        await base.Selecting_only_base_properties_on_derived_type(async);
    }

#if NET10_0
    [ConditionalFact(Skip = ClickHouseSkipReasons.Tbd)]
#else
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
#endif
    public override async Task Setting_foreign_key_to_a_different_type_throws()
    {
        await base.Setting_foreign_key_to_a_different_type_throws();
    }
}
