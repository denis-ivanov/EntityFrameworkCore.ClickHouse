using ClickHouse.EntityFrameworkCore.Storage.Internal.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Collections.Generic;
using System.Reflection;

namespace ClickHouse.EntityFrameworkCore.Query.Internal;

public class ClickHouseVariantEqualsTranslator : IMethodCallTranslator
{
    private readonly ISqlExpressionFactory _sql;

    public ClickHouseVariantEqualsTranslator(ISqlExpressionFactory sql)
    {
        _sql = sql;
    }

    public SqlExpression? Translate(SqlExpression? instance, MethodInfo method, IReadOnlyList<SqlExpression> arguments, IDiagnosticsLogger<DbLoggerCategory.Query> logger)
    {
        if (method.DeclaringType != typeof(object) || method.Name != nameof(object.Equals))
        {
            return null;
        }

        // EF removes boxing before translating Equals and otherwise treats the CLR types as incompatible.
        var left = instance ?? arguments[0];

        var right = arguments[^1];

        if (right.TypeMapping is ClickHouseVariantTypeMapping)
        {
            (left, right) = (right, left);
        }

        return left.TypeMapping is ClickHouseVariantTypeMapping && right.Type != typeof(object)
            ? _sql.Equal(left, _sql.Convert(right, typeof(object), left.TypeMapping))
            : null;
    }
}
