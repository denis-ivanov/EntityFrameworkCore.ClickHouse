#if NET11_0_OR_GREATER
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
    public override async Task Contains_Literal_Char()
    {
        await base.Contains_Literal_Char();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task EndsWith_Literal_Char()
    {
        await base.EndsWith_Literal_Char();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task EndsWith_Parameter_Char()
    {
        await base.EndsWith_Parameter_Char();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task IndexOf_Char()
    {
        await base.IndexOf_Char();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task IndexOf_with_constant_starting_position_char()
    {
        await base.IndexOf_with_constant_starting_position_char();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task IndexOf_with_one_parameter_arg_char()
    {
        await base.IndexOf_with_one_parameter_arg_char();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task IndexOf_with_parameter_starting_position_char()
    {
        await base.IndexOf_with_parameter_starting_position_char();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Join_non_aggregate()
    {
        await base.Join_non_aggregate();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Replace_Char()
    {
        await base.Replace_Char();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task StartsWith_Literal_Char()
    {
        await base.StartsWith_Literal_Char();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task StartsWith_Parameter_Char()
    {
        await base.StartsWith_Parameter_Char();
    }
}
#endif
