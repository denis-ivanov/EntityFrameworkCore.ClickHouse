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

    [Fact]
    public virtual Task CreateVersion7()
        => AssertQuery(ss => ss.Set<BasicTypesEntity>().Where(od => Guid.NewGuid() != default));
}
