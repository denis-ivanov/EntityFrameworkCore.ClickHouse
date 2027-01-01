using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Storage;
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
    public override async Task GetType_in_hierarchy_in_leaf_type_with_sibling2_not_equal(bool async)
    {
        await base.GetType_in_hierarchy_in_leaf_type_with_sibling2_not_equal(async);
    }

#if NET10_0
    [ConditionalFact(Skip = ClickHouseSkipReasons.Tbd)]
#else
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
#endif
    public override async Task Member_access_on_intermediate_type_works()
    {
        await base.Member_access_on_intermediate_type_works();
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

#if NET10_0
    [ConditionalFact(Skip = ClickHouseSkipReasons.Tbd)]
#else
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
#endif
    public override void Casting_to_base_type_joining_with_query_type_works()
    {
        base.Casting_to_base_type_joining_with_query_type_works();
    }

#if NET10_0
    [ConditionalFact(Skip = ClickHouseSkipReasons.Tbd)]
#else
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
#endif
    public override void FromSql_on_derived()
    {
        base.FromSql_on_derived();
    }

#if NET10_0
    [ConditionalFact(Skip = ClickHouseSkipReasons.Tbd)]
#else
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
#endif
    public override void FromSql_on_root()
    {
        base.FromSql_on_root();
    }
    
#if NET11_0_OR_GREATER    
    [Theory, MemberData(nameof(IsAsyncData))]
    public override async Task Primitive_collection_on_subtype(bool async)
    {
        await base.Primitive_collection_on_subtype(async);
    }
#endif

    protected override void UseTransaction(DatabaseFacade facade, IDbContextTransaction transaction)
    {
        facade.UseTransaction(transaction.GetDbTransaction());
    }
}
