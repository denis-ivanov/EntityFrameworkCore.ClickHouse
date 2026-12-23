using Microsoft.EntityFrameworkCore.Query.Translations;
using Microsoft.EntityFrameworkCore.TestModels.BasicTypesModel;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Translations;

public class GuidTranslationsClickHouseTest : GuidTranslationsTestBase<BasicTypesQueryClickHouseFixture>
{
    public GuidTranslationsClickHouseTest(BasicTypesQueryClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

#if NET10_0
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task New_with_constant()
    {
        await base.New_with_constant();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task New_with_parameter()
    {
        await base.New_with_parameter();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task NewGuid()
    {
        await base.NewGuid();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task ToString_projection()
    {
        await base.ToString_projection();
    }
    
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public virtual Task CreateVersion7()
        => AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(od => Guid.NewGuid() != default));
#else
    [Fact]
    public virtual Task CreateVersion7()
        => AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(od => Guid.NewGuid() != default));
#endif
}
