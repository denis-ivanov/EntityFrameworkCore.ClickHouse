using Microsoft.EntityFrameworkCore.Query.Translations;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Translations;

public class MathTranslationsClickHouseTest : MathTranslationsTestBase<BasicTypesQueryClickHouseFixture>
{
    public MathTranslationsClickHouseTest(BasicTypesQueryClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Round_with_digits_decimal()
    {
        await base.Round_with_digits_decimal();
    }
}
