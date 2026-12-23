using ClickHouse.EntityFrameworkCore.Diagnostics;
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class QueryFilterFuncletizationClickHouseTest : QueryFilterFuncletizationTestBase<
    QueryFilterFuncletizationClickHouseTest.QueryFilterFuncletizationClickHouseFixture>
{
    public QueryFilterFuncletizationClickHouseTest(QueryFilterFuncletizationClickHouseFixture fixture) : base(fixture)
    {
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override void Using_DbSet_in_filter_works()
    {
        base.Using_DbSet_in_filter_works();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override void Using_Context_set_method_in_filter_works()
    {
        base.Using_Context_set_method_in_filter_works();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override void Using_multiple_entities_with_filters_reuses_parameters()
    {
        base.Using_multiple_entities_with_filters_reuses_parameters();
    }

    public class QueryFilterFuncletizationClickHouseFixture : QueryFilterFuncletizationRelationalFixture
    {
        protected override ITestStoreFactory TestStoreFactory
            => ClickHouseTestStoreFactory.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
        {
            return base.AddOptions(builder)
                .ConfigureWarnings(w => w
                    .Ignore(ClickHouseEventId.ForeignKeyCreationIgnored)
                    .Ignore(ClickHouseEventId.ForeignKeyRemovalIgnored));
        }
    }
}
