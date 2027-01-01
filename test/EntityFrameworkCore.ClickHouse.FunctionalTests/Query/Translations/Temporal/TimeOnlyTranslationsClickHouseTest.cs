using Microsoft.EntityFrameworkCore.Query.Translations.Temporal;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Translations.Temporal;

public class TimeOnlyTranslationsClickHouseTest : TimeOnlyTranslationsTestBase<BasicTypesQueryClickHouseFixture>
{
    public TimeOnlyTranslationsClickHouseTest(BasicTypesQueryClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override Task Order_by_FromTimeSpan() => base.Order_by_FromTimeSpan();

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override Task Subtract() => base.Subtract();
}
