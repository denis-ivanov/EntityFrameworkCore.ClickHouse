using EntityFrameworkCore.ClickHouse.FunctionalTests.TestModels.Northwind;
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore.BulkUpdates;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.TestUtilities;
using System;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.BulkUpdates;

public class NorthwindBulkUpdatesClickHouseFixture<TModelCustomizer> : NorthwindBulkUpdatesRelationalFixture<TModelCustomizer>
    where TModelCustomizer : ITestModelCustomizer, new()
{
    protected override ITestStoreFactory TestStoreFactory
        => ClickHouseTestStoreFactory.Instance;

    protected override Type ContextType
        => typeof(NorthwindClickHouseContext);
}
