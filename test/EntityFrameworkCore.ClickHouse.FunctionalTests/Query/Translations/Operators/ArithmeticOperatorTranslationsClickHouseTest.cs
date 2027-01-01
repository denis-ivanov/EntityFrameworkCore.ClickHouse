using Microsoft.EntityFrameworkCore.Query.Translations.Operators;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Translations.Operators;

public class ArithmeticOperatorTranslationsClickHouseTest : ArithmeticOperatorTranslationsTestBase<BasicTypesQueryClickHouseFixture>
{
    public ArithmeticOperatorTranslationsClickHouseTest(BasicTypesQueryClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }
}
