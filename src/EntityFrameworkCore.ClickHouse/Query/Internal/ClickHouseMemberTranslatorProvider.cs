using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Storage;

namespace ClickHouse.EntityFrameworkCore.Query.Internal;

public sealed class ClickHouseMemberTranslatorProvider : RelationalMemberTranslatorProvider
{
    public ClickHouseMemberTranslatorProvider(RelationalMemberTranslatorProviderDependencies dependencies, IRelationalTypeMappingSource typeMappingSource)
        : base(dependencies)
    {
        AddTranslators([
            new ClickHouseMapMemberTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseStringTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseArrayTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseMathTranslator(dependencies.SqlExpressionFactory, typeMappingSource),
            new ClickHouseConvertTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseDateTimeMemberTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseDateTimeOffsetTranslator(dependencies.SqlExpressionFactory, typeMappingSource),
            new ClickHouseDateOnlyMemberTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseTimeOnlyMemberTranslator((ClickHouseSqlExpressionFactory)dependencies.SqlExpressionFactory),
            new ClickHouseTimeSpanMemberTranslator((ClickHouseSqlExpressionFactory)dependencies.SqlExpressionFactory)
        ]);
    }
}
