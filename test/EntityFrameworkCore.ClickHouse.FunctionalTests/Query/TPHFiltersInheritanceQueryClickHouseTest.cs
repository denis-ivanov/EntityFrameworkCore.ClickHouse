using Microsoft.EntityFrameworkCore.Query;
#if NET11_0_OR_GREATER
using Microsoft.EntityFrameworkCore.Query.Inheritance;
#endif

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class TPHFiltersInheritanceQueryClickHouseTest : FiltersInheritanceQueryTestBase<TPHFiltersInheritanceQueryClickHouseFixture>
{
    public TPHFiltersInheritanceQueryClickHouseTest(TPHFiltersInheritanceQueryClickHouseFixture fixture) : base(fixture)
    {
    }
}
