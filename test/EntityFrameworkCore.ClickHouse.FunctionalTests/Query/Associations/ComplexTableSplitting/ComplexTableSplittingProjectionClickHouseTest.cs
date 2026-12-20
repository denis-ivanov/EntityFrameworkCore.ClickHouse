using Microsoft.EntityFrameworkCore.Query.Associations.ComplexTableSplitting;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.ComplexTableSplitting;

public class ComplexTableSplittingProjectionClickHouseTest : ComplexTableSplittingProjectionRelationalTestBase<ComplexTableSplittingClickHouseFixture>
{
    public ComplexTableSplittingProjectionClickHouseTest(ComplexTableSplittingClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }

    [Theory]
    public override Task SelectMany_associate_collection(QueryTrackingBehavior queryTrackingBehavior) => base.SelectMany_associate_collection(queryTrackingBehavior);

    [Theory]
    public override Task SelectMany_nested_collection_on_required_associate(QueryTrackingBehavior queryTrackingBehavior) => base.SelectMany_nested_collection_on_required_associate(queryTrackingBehavior);

    [Theory]
    public override Task SelectMany_nested_collection_on_optional_associate(QueryTrackingBehavior queryTrackingBehavior) => base.SelectMany_nested_collection_on_optional_associate(queryTrackingBehavior);

    [Theory]
    public override Task Select_value_type_property_on_null_associate_throws(QueryTrackingBehavior queryTrackingBehavior) => base.Select_value_type_property_on_null_associate_throws(queryTrackingBehavior);

    [Theory]
    public override Task Select_unmapped_associate_scalar_property(QueryTrackingBehavior queryTrackingBehavior) => base.Select_unmapped_associate_scalar_property(queryTrackingBehavior);

    [Theory]
    public override Task Select_untranslatable_method_on_associate_scalar_property(QueryTrackingBehavior queryTrackingBehavior) => base.Select_untranslatable_method_on_associate_scalar_property(queryTrackingBehavior);

    [Theory]
    public override Task Select_subquery_required_related_FirstOrDefault(QueryTrackingBehavior queryTrackingBehavior) => base.Select_subquery_required_related_FirstOrDefault(queryTrackingBehavior);
}
