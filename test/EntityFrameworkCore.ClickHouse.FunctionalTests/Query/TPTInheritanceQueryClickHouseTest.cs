using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Query;
#if NET11_0_OR_GREATER
using Microsoft.EntityFrameworkCore.Query.Inheritance;
#endif
using Microsoft.EntityFrameworkCore.Storage;
using System.Threading.Tasks;
using Xunit;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class TPTInheritanceQueryClickHouseTest : TPTInheritanceQueryTestBase<TPTInheritanceQueryClickHouseFixture>
{
    public TPTInheritanceQueryClickHouseTest(TPTInheritanceQueryClickHouseFixture fixture, ITestOutputHelper testOutputHelper) : base(fixture, testOutputHelper)
    {
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Can_use_is_kiwi_with_cast(bool async)
    {
        await base.Can_use_is_kiwi_with_cast(async);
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
    public override async Task Union_siblings_with_duplicate_property_in_subquery(bool async)
    {
        await base.Union_siblings_with_duplicate_property_in_subquery(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task OfType_Union_subquery(bool async)
    {
        await base.OfType_Union_subquery(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task OfType_Union_OfType(bool async)
    {
        await base.OfType_Union_OfType(async);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Union_entity_equality(bool async)
    {
        await base.Union_entity_equality(async);
    }

#if NET10_0
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
#else
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
#endif
    public override async Task Setting_foreign_key_to_a_different_type_throws()
    {
        await base.Setting_foreign_key_to_a_different_type_throws();
    }

    protected override void UseTransaction(DatabaseFacade facade, IDbContextTransaction transaction)
        => facade.UseTransaction(transaction.GetDbTransaction());
}
