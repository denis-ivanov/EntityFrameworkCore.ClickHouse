using ClickHouse.Driver.ADO.Parameters;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using System.Data.Common;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class NorthwindSqlQueryClickHouseTest : NorthwindSqlQueryTestBase<NorthwindQueryClickHouseFixture<NoopModelCustomizer>>
{
    public NorthwindSqlQueryClickHouseTest(NorthwindQueryClickHouseFixture<NoopModelCustomizer> fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    protected override DbParameter CreateDbParameter(string name, object value)
    {
        var parameter = new ClickHouseDbParameter
        {
            ParameterName = name,
            Value = value
        };

        if (value is int)
        {
            parameter.ClickHouseType = "Int32";
        }
        
        return parameter;
    }
}
