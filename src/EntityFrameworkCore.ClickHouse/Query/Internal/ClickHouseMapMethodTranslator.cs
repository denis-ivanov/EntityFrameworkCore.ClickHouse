using ClickHouse.EntityFrameworkCore.Storage.Internal.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ClickHouse.EntityFrameworkCore.Query.Internal;

public class ClickHouseMapMethodTranslator : IMethodCallTranslator
{
    private readonly ISqlExpressionFactory _sql;

    public ClickHouseMapMethodTranslator(ISqlExpressionFactory sql)
    {
        _sql = sql;
    }

    public SqlExpression? Translate(SqlExpression? instance, MethodInfo method, IReadOnlyList<SqlExpression> arguments, IDiagnosticsLogger<DbLoggerCategory.Query> logger)
    {
        if (instance?.TypeMapping is ClickHouseMapTypeMapping map
            && method.DeclaringType == instance.Type
            && arguments.Count == 1
            && method.Name is "ContainsKey" or "ContainsValue")
        {
            var mapping = method.Name == "ContainsKey" ? map.KeyMapping : map.ValueMapping;
            return _sql.Function(method.Name == "ContainsKey" ? "mapContainsKey" : "mapContainsValue",
                [instance, _sql.ApplyTypeMapping(arguments[0], mapping)], nullable: false, [false, false], typeof(bool));
        }

        if (method.DeclaringType == typeof(Enumerable)
            && method.IsGenericMethod
            && method.Name is nameof(Enumerable.ToArray) or nameof(Enumerable.ToList)
            && arguments is [SqlFunctionExpression { Name: "mapKeys" or "mapValues" } collection])
        {
            var mapping = collection.TypeMapping;
            if (method.Name == nameof(Enumerable.ToList))
            {
                var converter = (ValueConverter)Activator.CreateInstance(
                    typeof(MapListConverter<>).MakeGenericType(method.GetGenericArguments()))!;
                mapping = (RelationalTypeMapping)mapping!.WithComposedConverter(converter);
            }

            return _sql.Function(collection.Name, collection.Arguments!, nullable: false, [false],
                method.ReturnType, mapping);
        }

        return null;
    }

    private sealed class MapListConverter<T> : ValueConverter<List<T>, T[]>
    {
        public MapListConverter() : base(value => value.ToArray(), value => value.ToList())
        {
        }
    }
}
