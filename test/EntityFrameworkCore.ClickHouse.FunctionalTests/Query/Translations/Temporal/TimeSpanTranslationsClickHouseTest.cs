using Microsoft.EntityFrameworkCore.Query.Translations.Temporal;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Translations.Temporal;

public class TimeSpanTranslationsClickHouseTest : TimeSpanTranslationsTestBase<BasicTypesQueryClickHouseFixture>
{
    public TimeSpanTranslationsClickHouseTest(BasicTypesQueryClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }
}
