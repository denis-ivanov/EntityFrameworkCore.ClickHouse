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
    public override async Task AddDays()
    {
        await base.AddDays();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task AddMonths()
    {
        await base.AddMonths();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task AddYears()
    {
        await base.AddYears();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Day()
    {
        await base.Day();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task DayOfYear()
    {
        await base.DayOfYear();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task FromDateTime()
    {
        await base.FromDateTime();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Month()
    {
        await base.Month();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task FromDateTime_compared_to_constant_and_parameter()
    {
        await base.FromDateTime_compared_to_constant_and_parameter();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Year()
    {
        await base.Year();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task ToDateTime_constant_DateTime_with_property_TimeOnly()
    {
        await base.ToDateTime_constant_DateTime_with_property_TimeOnly();
    }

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
    public override Task DayNumber() => base.DayNumber();

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override Task DayNumber_subtraction() => base.DayNumber_subtraction();
    
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override Task DayOfWeek() => base.DayOfWeek();
    
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override Task ToDateTime_property_with_constant_TimeOnly() => base.ToDateTime_property_with_constant_TimeOnly();

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task FromDateTime_compared_to_property() => await base.FromDateTime_compared_to_property();
#endif
}
