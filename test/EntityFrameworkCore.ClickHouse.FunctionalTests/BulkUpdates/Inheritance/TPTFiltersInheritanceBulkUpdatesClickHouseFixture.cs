namespace EntityFrameworkCore.ClickHouse.FunctionalTests.BulkUpdates.Inheritance;

public class TPTFiltersInheritanceBulkUpdatesClickHouseFixture : TPTInheritanceBulkUpdatesClickHouseFixture
{
    public override bool EnableFilters
        => true;
}
