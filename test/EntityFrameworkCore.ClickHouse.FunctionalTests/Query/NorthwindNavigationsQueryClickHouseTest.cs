using ClickHouse.Driver;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class NorthwindNavigationsQueryClickHouseTest : NorthwindNavigationsQueryRelationalTestBase<NorthwindQueryClickHouseFixture<NoopModelCustomizer>>
{
    public NorthwindNavigationsQueryClickHouseTest(NorthwindQueryClickHouseFixture<NoopModelCustomizer> fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    public override async Task Navigation_in_subquery_referencing_outer_query_with_client_side_result_operator_and_count(bool async)
    {
        var exception = await Assert.ThrowsAsync<ClickHouseServerException>(async () => await base.Navigation_in_subquery_referencing_outer_query_with_client_side_result_operator_and_count(async));
        Assert.Contains(ClickHouseErrorCodes.NotImplemented, exception.Message);
    }
}
