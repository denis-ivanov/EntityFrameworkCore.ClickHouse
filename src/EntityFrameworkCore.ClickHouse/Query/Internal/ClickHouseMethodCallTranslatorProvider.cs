using Microsoft.EntityFrameworkCore.Query;

namespace ClickHouse.EntityFrameworkCore.Query.Internal;

public sealed class ClickHouseMethodCallTranslatorProvider : RelationalMethodCallTranslatorProvider
{
    public ClickHouseMethodCallTranslatorProvider(RelationalMethodCallTranslatorProviderDependencies dependencies)
        : base(dependencies)
    {
        AddTranslators([
            new ClickHouseMapMethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseArrayTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseGuidTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseStringTranslator((ClickHouseSqlExpressionFactory)dependencies.SqlExpressionFactory),
            new ClickHouseMathTranslator(dependencies.SqlExpressionFactory, dependencies.RelationalTypeMappingSource),
            new ClickHouseConvertTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseDateTimeMethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseDateTimeOffsetTranslator(dependencies.SqlExpressionFactory, dependencies.RelationalTypeMappingSource),
            new ClickHouseTupleMemberTranslator(dependencies.SqlExpressionFactory, dependencies.RelationalTypeMappingSource),
            new ClickHouseVariantEqualsTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseObjectToStringTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseDateOnlyMethodTranslator(
                (ClickHouseSqlExpressionFactory)dependencies.SqlExpressionFactory,
                dependencies.RelationalTypeMappingSource),
            new ClickHouseDate32MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseRegexMethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseBinaryPrimitivesMethodTranslator(dependencies.SqlExpressionFactory, dependencies.RelationalTypeMappingSource),
            new ClickHouseArithmeticMethodTranslator(dependencies.SqlExpressionFactory, dependencies.RelationalTypeMappingSource),
            new ClickHouseDecimal32MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseDecimal64MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseDecimal128MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseDecimal256MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseBoolMethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseInt8MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseInt16MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseInt32MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseInt64MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseInt128MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseUInt8MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseUInt16MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseUInt32MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseUInt64MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseUInt128MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseFloat32MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseFloat64MethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseTimeOnlyMethodTranslator(dependencies.SqlExpressionFactory),
            new ClickHouseTimeSpanMethodTranslator((ClickHouseSqlExpressionFactory)dependencies.SqlExpressionFactory)
        ]);
    }
}
