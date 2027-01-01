using Microsoft.EntityFrameworkCore.Query.Translations.Temporal;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Translations.Temporal;

public class DateTimeTranslationsClickHouseTest : DateTimeTranslationsTestBase<BasicTypesQueryClickHouseFixture>
{
    public DateTimeTranslationsClickHouseTest(BasicTypesQueryClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }
}
