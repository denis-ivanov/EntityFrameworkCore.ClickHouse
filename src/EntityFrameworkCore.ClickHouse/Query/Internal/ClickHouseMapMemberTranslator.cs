using ClickHouse.EntityFrameworkCore.Storage.Internal.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.Reflection;

namespace ClickHouse.EntityFrameworkCore.Query.Internal;

public class ClickHouseMapMemberTranslator : IMemberTranslator
{
    private readonly ISqlExpressionFactory _sql;

    public ClickHouseMapMemberTranslator(ISqlExpressionFactory sql)
    {
        _sql = sql;
    }

    public SqlExpression? Translate(SqlExpression? instance, MemberInfo member, Type returnType, IDiagnosticsLogger<DbLoggerCategory.Query> logger)
    {
        if (instance?.TypeMapping is not ClickHouseMapTypeMapping map)
        {
            return null;
        }

        if (member.Name == "Count" && returnType == typeof(int))
        {
            return _sql.Function("cardinality", [instance], nullable: false, [false], returnType);
        }

        if (member.Name is "Keys" or "Values")
        {
            var element = member.Name == "Keys" ? map.KeyMapping : map.ValueMapping;
            var elementType = instance.Type.GenericTypeArguments[member.Name == "Keys" ? 0 : 1];
            var elementStoreType = member.Name == "Keys" ? map.KeyStoreType : map.ValueStoreType;
            var arrayMapping = new ClickHouseArrayTypeMapping($"Array({elementStoreType})", element, elementType.MakeArrayType());
            return _sql.Function(member.Name == "Keys" ? "mapKeys" : "mapValues",
                [instance], nullable: false, [false], returnType, arrayMapping);
        }

        return null;
    }
}
