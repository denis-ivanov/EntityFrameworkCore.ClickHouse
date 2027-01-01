using Microsoft.EntityFrameworkCore.Query.Translations;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Translations;

public class StringTranslationsClickHouseTest : StringTranslationsRelationalTestBase<BasicTypesQueryClickHouseFixture>
{
    public StringTranslationsClickHouseTest(BasicTypesQueryClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Join_non_aggregate()
    {
        await base.Join_non_aggregate();
    }

#if NET10_0
    [ConditionalFact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task IsNullOrEmpty()
    {
        await base.IsNullOrEmpty();
    }
#endif
}
