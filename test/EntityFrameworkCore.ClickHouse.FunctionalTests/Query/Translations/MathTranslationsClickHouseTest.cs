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
    
#if NET10_0
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Abs_decimal()
    {
        await base.Abs_decimal();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Abs_double()
    {
        await base.Abs_double();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Abs_float()
    {
        await base.Abs_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Abs_int()
    {
        await base.Abs_int();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Acos()
    {
        await base.Acos();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Acos_float()
    {
        await base.Acos_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Acosh()
    {
        await base.Acosh();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Asin()
    {
        await base.Asin();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Asin_float()
    {
        await base.Asin_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Asinh()
    {
        await base.Asinh();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Atan()
    {
        await base.Atan();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Atan2()
    {
        await base.Atan2();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Atan2_float()
    {
        await base.Atan2_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Atan_float()
    {
        await base.Atan_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Atanh()
    {
        await base.Atanh();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Ceiling()
    {
        await base.Ceiling();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Ceiling_float()
    {
        await base.Ceiling_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Cos()
    {
        await base.Cos();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Cos_float()
    {
        await base.Cos_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Cosh()
    {
        await base.Cosh();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Degrees()
    {
        await base.Degrees();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Degrees_float()
    {
        await base.Degrees_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Exp()
    {
        await base.Exp();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Exp_float()
    {
        await base.Exp_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Floor_decimal()
    {
        await base.Floor_decimal();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Floor_double()
    {
        await base.Floor_double();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Floor_float()
    {
        await base.Floor_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Log()
    {
        await base.Log();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Log10()
    {
        await base.Log10();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Log10_float()
    {
        await base.Log10_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Log2()
    {
        await base.Log2();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Log_float()
    {
        await base.Log_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Log_with_newBase()
    {
        await base.Log_with_newBase();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Log_with_newBase_float()
    {
        await base.Log_with_newBase_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Max()
    {
        await base.Max();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Max_nested()
    {
        await base.Max_nested();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Max_nested_twice()
    {
        await base.Max_nested_twice();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Min()
    {
        await base.Min();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Min_nested()
    {
        await base.Min_nested();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Min_nested_twice()
    {
        await base.Min_nested_twice();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Power()
    {
        await base.Power();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Power_float()
    {
        await base.Power_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Radians()
    {
        await base.Radians();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Radians_float()
    {
        await base.Radians_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Round_decimal()
    {
        await base.Round_decimal();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Round_double()
    {
        await base.Round_double();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Round_float()
    {
        await base.Round_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Round_with_digits_double()
    {
        await base.Round_with_digits_double();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Round_with_digits_float()
    {
        await base.Round_with_digits_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Sign()
    {
        await base.Sign();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Sign_float()
    {
        await base.Sign_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Sin()
    {
        await base.Sin();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Sin_float()
    {
        await base.Sin_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Sinh()
    {
        await base.Sinh();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Sqrt()
    {
        await base.Sqrt();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Sqrt_float()
    {
        await base.Sqrt_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Tan()
    {
        await base.Tan();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Tan_float()
    {
        await base.Tan_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Tanh()
    {
        await base.Tanh();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Truncate_decimal()
    {
        await base.Truncate_decimal();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Truncate_double()
    {
        await base.Truncate_double();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Truncate_float()
    {
        await base.Truncate_float();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Truncate_project_and_order_by_it_twice()
    {
        await base.Truncate_project_and_order_by_it_twice();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Truncate_project_and_order_by_it_twice2()
    {
        await base.Truncate_project_and_order_by_it_twice2();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Truncate_project_and_order_by_it_twice3()
    {
        await base.Truncate_project_and_order_by_it_twice3();
    }
#endif
}
