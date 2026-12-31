namespace EntityFrameworkCore.ClickHouse.FunctionalTests.BulkUpdates.Inheritance;

public class TPHFiltersInheritanceBulkUpdatesClickHouseFixture : TPHInheritanceBulkUpdatesClickHouseFixture
{
    public override bool EnableFilters
        => true;
}
