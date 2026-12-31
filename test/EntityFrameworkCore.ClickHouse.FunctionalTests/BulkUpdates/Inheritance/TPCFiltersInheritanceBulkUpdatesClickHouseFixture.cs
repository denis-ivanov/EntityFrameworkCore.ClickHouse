namespace EntityFrameworkCore.ClickHouse.FunctionalTests.BulkUpdates.Inheritance;

public class TPCFiltersInheritanceBulkUpdatesClickHouseFixture : TPCInheritanceBulkUpdatesClickHouseFixture
{
    public override bool EnableFilters
        => true;
}
