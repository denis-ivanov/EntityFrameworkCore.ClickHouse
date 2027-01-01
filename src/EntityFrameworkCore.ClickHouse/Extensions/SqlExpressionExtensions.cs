using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;

namespace ClickHouse.EntityFrameworkCore.Extensions;

internal static class SqlExpressionExtensions
{
    public static bool IsNullable(this SqlExpression expression)
    {
        if (expression is ColumnExpression columnExpression)
        {
            return columnExpression.IsNullable;
        }

        if (expression is SqlConstantExpression constantExpression)
        {
            return constantExpression.Value is null;
        }

        return expression.Type.IsNullableType();
    }
}
