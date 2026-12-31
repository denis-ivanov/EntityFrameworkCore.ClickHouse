using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore.BulkUpdates;
using Microsoft.EntityFrameworkCore.TestUtilities;
#if NET11_0_OR_GREATER
using Microsoft.EntityFrameworkCore.BulkUpdates.Inheritance;
#endif

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.BulkUpdates.Inheritance;

public class TPHInheritanceBulkUpdatesClickHouseFixture : TPHInheritanceBulkUpdatesFixture
{
    protected override ITestStoreFactory TestStoreFactory
        => ClickHouseTestStoreFactory.Instance;
}
