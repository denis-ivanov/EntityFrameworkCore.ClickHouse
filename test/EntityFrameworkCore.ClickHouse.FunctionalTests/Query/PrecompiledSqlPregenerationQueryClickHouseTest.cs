using ClickHouse.EntityFrameworkCore.Diagnostics;
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class PrecompiledSqlPregenerationQueryClickHouseTest : PrecompiledSqlPregenerationQueryRelationalTestBase,
    IClassFixture<PrecompiledSqlPregenerationQueryClickHouseTest.PrecompiledSqlPregenerationQueryClickHouseFixture>
{
    public PrecompiledSqlPregenerationQueryClickHouseTest(PrecompiledSqlPregenerationQueryClickHouseFixture fixture, ITestOutputHelper testOutputHelper) : base(fixture, testOutputHelper)
    {
    }

    protected override bool AlwaysPrintGeneratedSources
        => false;
    
    public class PrecompiledSqlPregenerationQueryClickHouseFixture : PrecompiledSqlPregenerationQueryRelationalFixture
    {
        protected override ITestStoreFactory TestStoreFactory
            => ClickHouseTestStoreFactory.Instance;

        public override PrecompiledQueryTestHelpers PrecompiledQueryTestHelpers
            => ClickHousePrecompiledQueryTestHelpers.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
        {
            return base.AddOptions(builder)
                .ConfigureWarnings(w => w
                    .Ignore(ClickHouseEventId.ForeignKeyCreationIgnored)
                    .Ignore(ClickHouseEventId.ForeignKeyRemovalIgnored));
        }
    }
}
