using Microsoft.EntityFrameworkCore.Query.Translations.Temporal;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Translations.Temporal;

public class DateOnlyTranslationsClickHouseTest : DateOnlyTranslationsTestBase<BasicTypesQueryClickHouseFixture>
{
    public DateOnlyTranslationsClickHouseTest(BasicTypesQueryClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

#if NET10_0
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task ToDateTime_property_with_property_TimeOnly()
    {
        await base.ToDateTime_property_with_property_TimeOnly();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task ToDateTime_with_complex_DateTime()
    {
        await base.ToDateTime_with_complex_DateTime();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task ToDateTime_with_complex_TimeOnly()
    {
        await base.ToDateTime_with_complex_TimeOnly();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override Task ToDateTime_property_with_constant_TimeOnly() => base.ToDateTime_property_with_constant_TimeOnly();
#endif
}
