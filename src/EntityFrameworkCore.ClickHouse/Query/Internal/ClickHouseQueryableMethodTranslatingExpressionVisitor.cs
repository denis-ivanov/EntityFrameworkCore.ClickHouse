using ClickHouse.EntityFrameworkCore.Query.Expressions.Internal;
using ClickHouse.EntityFrameworkCore.Storage.Internal.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Linq;
using System.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace ClickHouse.EntityFrameworkCore.Query.Internal;

public class ClickHouseQueryableMethodTranslatingExpressionVisitor
    : RelationalQueryableMethodTranslatingExpressionVisitor
{
    internal const string JsonArrayOrdinal = "_ordinal";
    internal const string JsonArrayValue = "_json";
    private readonly RelationalSqlTranslatingExpressionVisitor _sqlTranslator;

    public ClickHouseQueryableMethodTranslatingExpressionVisitor(
        QueryableMethodTranslatingExpressionVisitorDependencies dependencies,
        RelationalQueryableMethodTranslatingExpressionVisitorDependencies relationalDependencies,
        RelationalQueryCompilationContext queryCompilationContext)
        : base(dependencies, relationalDependencies, queryCompilationContext)
    {
        _sqlTranslator =
            relationalDependencies.RelationalSqlTranslatingExpressionVisitorFactory.Create(queryCompilationContext,
                this);
    }

    private ClickHouseQueryableMethodTranslatingExpressionVisitor(ClickHouseQueryableMethodTranslatingExpressionVisitor parent)
        : base(parent)
    {
        _sqlTranslator = RelationalDependencies.RelationalSqlTranslatingExpressionVisitorFactory.Create(QueryCompilationContext, this);
    }

    protected override QueryableMethodTranslatingExpressionVisitor CreateSubqueryVisitor()
        => new ClickHouseQueryableMethodTranslatingExpressionVisitor(this);

    protected override ShapedQueryExpression? TranslatePrimitiveCollection(
        SqlExpression sqlExpression, IProperty? property, string tableAlias)
    {
        var elementType = sqlExpression.Type.GetElementType();
        if (sqlExpression is ColumnExpression
            {
                IsNullable: false,
                TypeMapping:
                {
                    StoreType: "String",
                    Converter: CollectionToJsonStringConverter<int>,
                    ElementTypeMapping: RelationalTypeMapping { Converter: null } jsonColumnElementMapping
                }
            }
            && property?.GetElementType() is { ClrType: var propertyElementType, IsNullable: false }
            && propertyElementType == typeof(int)
            && RelationalDependencies.TypeMappingSource.FindMapping(typeof(int[])) is ClickHouseArrayTypeMapping columnArrayMapping
            && columnArrayMapping.ElementTypeMapping is RelationalTypeMapping columnElementMapping
            && columnElementMapping.StoreType == jsonColumnElementMapping.StoreType)
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            elementType = propertyElementType;
            sqlExpression = sql.Function(
                "JSONExtract", [sqlExpression, sql.Constant(columnArrayMapping.StoreType)],
                nullable: false, [false, false], typeof(int[]), columnArrayMapping);
        }

        if (sqlExpression is JsonScalarExpression
            {
                IsNullable: false,
                TypeMapping: { StoreType: "String", ElementTypeMapping: RelationalTypeMapping { Converter: null } jsonElementMapping }
            } json
            && json.Path.Count > 0
            && property?.GetElementType() is { ClrType: var jsonElementType, IsNullable: false }
            && jsonElementType == typeof(int)
            && RelationalDependencies.TypeMappingSource.FindMapping(typeof(int[])) is ClickHouseArrayTypeMapping jsonArrayMapping
            && jsonArrayMapping.ElementTypeMapping is RelationalTypeMapping arrayElementMapping
            && arrayElementMapping.StoreType == jsonElementMapping.StoreType)
        {
            elementType = jsonElementType;
            sqlExpression = new JsonScalarExpression(json.Json, json.Path, typeof(int[]), jsonArrayMapping, nullable: false);
        }

        var enumerableParameter = false;
        if (elementType is null
            && sqlExpression is SqlParameterExpression
            && sqlExpression.Type.IsGenericType
            && sqlExpression.Type.GetGenericTypeDefinition() == typeof(IEnumerable<>))
        {
            elementType = sqlExpression.Type.GenericTypeArguments[0];
            enumerableParameter = true;
        }

        if (sqlExpression is SqlParameterExpression { TypeMapping: null }
            && elementType is not null)
        {
            var parameterMapping = enumerableParameter && elementType == typeof(string)
                ? RelationalDependencies.TypeMappingSource.FindMapping("Array(Nullable(String))")
                : RelationalDependencies.TypeMappingSource.FindMapping(elementType.MakeArrayType());
            if (parameterMapping is ClickHouseArrayTypeMapping)
            {
                sqlExpression = RelationalDependencies.SqlExpressionFactory.ApplyTypeMapping(sqlExpression, parameterMapping);
            }
        }

        if (sqlExpression.TypeMapping is not ClickHouseArrayTypeMapping arrayMapping
            || elementType is null)
        {
            return base.TranslatePrimitiveCollection(sqlExpression, property, tableAlias);
        }

        var elementMapping = (RelationalTypeMapping?)arrayMapping.ElementTypeMapping;
        var isNullable = property?.GetElementType()?.IsNullable
            ?? (!elementType.IsValueType || Nullable.GetUnderlyingType(elementType) != null);
        var ordinalMapping = RelationalDependencies.TypeMappingSource.FindMapping(typeof(int))!;
        var ordinal = new ColumnExpression(
            ClickHouseUnnestExpression.OrdinalityColumnName, tableAlias, typeof(int), ordinalMapping, nullable: false);
        var element = new ColumnExpression(
            "item", tableAlias, Nullable.GetUnderlyingType(elementType) ?? elementType, elementMapping, isNullable);
        var aliasManager = ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager;
        var select = new SelectExpression(
            [new ClickHouseUnnestExpression(tableAlias, sqlExpression, "item", withOrdinality: true)],
            element,
            [(ordinal, ordinalMapping.Comparer)],
            aliasManager);
        select.AppendOrdering(new OrderingExpression(ordinal, ascending: true));

        var nullableElementType = elementType.IsValueType && Nullable.GetUnderlyingType(elementType) is null
            ? typeof(Nullable<>).MakeGenericType(elementType)
            : elementType;
        Expression shaper = new ProjectionBindingExpression(select, new ProjectionMember(), nullableElementType);
        if (elementType != nullableElementType)
        {
            shaper = Expression.Convert(shaper, elementType);
        }

        return new ShapedQueryExpression(select, shaper);
    }

    protected override ShapedQueryExpression? TranslateAny(ShapedQueryExpression source, LambdaExpression? predicate)
    {
        if (predicate is null && TryGetUnnestArray(source, out var array))
        {
            var notEmpty = RelationalDependencies.SqlExpressionFactory.Function(
                "notEmpty", [array], nullable: true, [true], typeof(bool));
            var select = new SelectExpression(notEmpty, ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager);
            return source.Update(
                select,
                Expression.Convert(new ProjectionBindingExpression(select, new ProjectionMember(), typeof(bool?)), typeof(bool)));
        }

        return base.TranslateAny(source, predicate);
    }

    protected override ShapedQueryExpression? TranslateCount(ShapedQueryExpression source, LambdaExpression? predicate)
    {
        if (predicate is not null
            && TryGetUnnestArray(source, out var predicateArray)
            && TryTranslateArrayPredicate(source, predicate, out var lambda))
        {
            var aliasManager = ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager;
            var count = RelationalDependencies.SqlExpressionFactory.Function(
                "arrayCount", [lambda, predicateArray], nullable: true, [false, true], typeof(int));
            var select = new SelectExpression(count, aliasManager);
            return source.Update(
                select,
                Expression.Convert(new ProjectionBindingExpression(select, new ProjectionMember(), typeof(int?)), typeof(int)));
        }

        if (predicate is null && TryGetUnnestArray(source, out var array))
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            SqlExpression length;
            if (array is JsonScalarExpression json)
            {
                var jsonColumn = json.Json;
                if (string.Equals(jsonColumn.TypeMapping?.StoreType, "Json", StringComparison.OrdinalIgnoreCase))
                {
                    jsonColumn = sql.Function(
                        "toJSONString", [jsonColumn], nullable: true, [true], typeof(string),
                        RelationalDependencies.TypeMappingSource.FindMapping(typeof(string)));
                }

                var arguments = new List<SqlExpression> { jsonColumn };
                var nullableArguments = new List<bool> { true };
                foreach (var segment in json.Path)
                {
                    arguments.Add(segment.PropertyName is string name
                        ? sql.Constant(name.Replace(@"\", @"\\", StringComparison.Ordinal))
                        : sql.Add(sql.Convert(segment.ArrayIndex!, typeof(long)), sql.Constant(1L)));
                    nullableArguments.Add(true);
                }

                length = sql.Function("JSONLength", arguments, nullable: true, nullableArguments, typeof(int));
            }
            else
            {
                length = sql.Function("length", [array], nullable: true, [true], typeof(int));
            }

            var select = new SelectExpression(length, ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager);
            return source.Update(
                select,
                Expression.Convert(new ProjectionBindingExpression(select, new ProjectionMember(), typeof(int?)), typeof(int)));
        }

        return base.TranslateCount(source, predicate);
    }

    protected override ShapedQueryExpression? TranslateMin(ShapedQueryExpression source, LambdaExpression? selector, Type resultType)
        => selector is null && TranslateArrayExtremum(source, resultType, "arrayMin") is { } result
            ? result
            : base.TranslateMin(source, selector, resultType);

    protected override ShapedQueryExpression? TranslateMax(ShapedQueryExpression source, LambdaExpression? selector, Type resultType)
        => selector is null && TranslateArrayExtremum(source, resultType, "arrayMax") is { } result
            ? result
            : base.TranslateMax(source, selector, resultType);

    private ShapedQueryExpression? TranslateArrayExtremum(ShapedQueryExpression source, Type resultType, string function)
    {
        var sql = RelationalDependencies.SqlExpressionFactory;
        var elementType = Nullable.GetUnderlyingType(resultType) ?? resultType;
        var unnested = TryGetUnnestArray(source, out var array);
        if (!unnested)
        {
            if (source.QueryExpression is not SelectExpression
                {
                    Tables: [ValuesExpression { RowValues: { Count: > 0 } rows } values],
                    Predicate: null,
                    GroupBy: [],
                    Having: null,
                    IsDistinct: false,
                    Limit: null,
                    Offset: null
                } collection
                || values.ColumnNames.Count != 2
                || !IsCollectionProjection(source.ShaperExpression, collection, values.Alias, values.ColumnNames[1])
                || RelationalDependencies.TypeMappingSource.FindMapping(resultType.MakeArrayType()) is not ClickHouseArrayTypeMapping mapping)
            {
                return null;
            }

            var elements = new List<SqlExpression>(rows.Count);
            foreach (var row in rows)
            {
                elements.Add(row.Values[1]);
            }

            array = sql.Function("array", elements, nullable: false, new bool[elements.Count], mapping.ClrType, mapping);
        }

        var elementMapping = (RelationalTypeMapping?)array.TypeMapping?.ElementTypeMapping
            ?? RelationalDependencies.TypeMappingSource.FindMapping(elementType);
        var extremum = sql.Function(function, [array], nullable: true, [false], elementType, elementMapping);
        if (unnested
            && array.TypeMapping?.StoreType.StartsWith("Array(Nullable(", StringComparison.OrdinalIgnoreCase) != true)
        {
            extremum = sql.Function(
                "if", [sql.Function("empty", [array], nullable: false, [false], typeof(bool)), sql.Constant(null, elementType, elementMapping), extremum],
                nullable: true, [false, false, false], elementType, elementMapping);
        }

        var select = new SelectExpression(extremum, ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager);
        var nullableType = elementType.IsValueType ? typeof(Nullable<>).MakeGenericType(elementType) : elementType;
        Expression shaper = new ProjectionBindingExpression(select, new ProjectionMember(), nullableType);
        if (nullableType != resultType)
        {
            shaper = Expression.Convert(shaper, resultType);
        }

        return source.Update(select, shaper);
    }

    protected override ShapedQueryExpression? TranslateWhere(ShapedQueryExpression source, LambdaExpression predicate)
    {
        if (TryGetUnnestArray(source, out var array)
            && IsUnnestInNaturalOrder(source, out var select, out var unnest)
            && TryTranslateArrayPredicate(source, predicate, out var lambda))
        {
            var filteredArray = RelationalDependencies.SqlExpressionFactory.Function(
                "arrayFilter", [lambda, array], nullable: true, [false, true], array.Type, array.TypeMapping);
            select.SetTables([unnest.Update(filteredArray)]);
            return source;
        }

        return base.TranslateWhere(source, predicate);
    }

    private bool TryTranslateArrayPredicate(
        ShapedQueryExpression source, LambdaExpression predicate, [NotNullWhen(true)] out ClickHouseLambdaExpression? lambda)
    {
        if (source.QueryExpression is SelectExpression collection
            && TranslateLambdaExpression(source, predicate) is { } predicateBody
            && collection.GetProjection(new ProjectionBindingExpression(collection, new ProjectionMember(), predicate.Parameters[0].Type))
                is ColumnExpression column)
        {
            var aliasManager = ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager;
            var argument = new ClickHouseLambdaParameterExpression(
                aliasManager.GenerateTableAlias("x"), column.Type, column.TypeMapping, column.IsNullable);
            var body = (SqlExpression)ReplacingExpressionVisitor.Replace(column, argument, predicateBody);
            lambda = new ClickHouseLambdaExpression([argument], body);
            return true;
        }

        lambda = null;
        return false;
    }

    protected override ShapedQueryExpression TranslateConcat(ShapedQueryExpression source1, ShapedQueryExpression source2)
    {
        if (TryGetConcatArray(source1, out var first, allowEnumerableParameter: true)
            && TryGetConcatArray(source2, out var second, allowEnumerableParameter: true)
            && (first.TypeMapping ?? second.TypeMapping) is ClickHouseArrayTypeMapping mapping
            && IsCompatibleArrayType(first.Type, mapping.ClrType)
            && IsCompatibleArrayType(second.Type, mapping.ClrType)
            && (first.TypeMapping is null || first.TypeMapping.StoreType == mapping.StoreType)
            && (second.TypeMapping is null || second.TypeMapping.StoreType == mapping.StoreType))
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            var array = sql.Function(
                "arrayConcat", [sql.ApplyTypeMapping(first, mapping), sql.ApplyTypeMapping(second, mapping)],
                nullable: true, [true, true], mapping.ClrType, mapping);
            var aliasManager = ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager;
            return TranslatePrimitiveCollection(array, null, aliasManager.GenerateTableAlias("array"))!;
        }

        return base.TranslateConcat(source1, source2);
    }

    private static bool IsCompatibleArrayType(Type type, Type arrayType)
        => type == arrayType
            || type.IsGenericType
            && type.GetGenericTypeDefinition() == typeof(IEnumerable<>)
            && type.GenericTypeArguments[0] == arrayType.GetElementType();

    protected override ShapedQueryExpression TranslateExcept(ShapedQueryExpression source1, ShapedQueryExpression source2)
    {
        TryGetConcatArray(source1, out var firstArray);
        TryGetConcatArray(source2, out var secondArray);
        if ((firstArray?.TypeMapping ?? secondArray?.TypeMapping) is ClickHouseArrayTypeMapping mapping
            && TryGetCollectionArray(source1, mapping, out var first)
            && TryGetCollectionArray(source2, mapping, out var second)
            && first.Type == second.Type
            && (first.TypeMapping is null || first.TypeMapping.StoreType == mapping.StoreType)
            && (second.TypeMapping is null || second.TypeMapping.StoreType == mapping.StoreType))
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            var castFirst = sql.Function(
                "CAST", [sql.ApplyTypeMapping(first, mapping), sql.Constant(mapping.StoreType)],
                nullable: true, [true, false], first.Type, mapping);
            var castSecond = sql.Function(
                "CAST", [sql.ApplyTypeMapping(second, mapping), sql.Constant(mapping.StoreType)],
                nullable: true, [true, false], second.Type, mapping);
            var except = sql.Function(
                "arrayExcept", [castFirst, castSecond], nullable: true, [true, true], first.Type, mapping);
            var aliasManager = ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager;
            SqlExpression distinct;
            if (mapping.StoreType.StartsWith("Array(Nullable(", StringComparison.OrdinalIgnoreCase))
            {
                // arrayDistinct removes nulls; retain the first occurrence of every value instead.
                var elementType = first.Type.GetElementType()!;
                var element = new ClickHouseLambdaParameterExpression(
                    aliasManager.GenerateTableAlias("x"), Nullable.GetUnderlyingType(elementType) ?? elementType,
                    (RelationalTypeMapping?)mapping.ElementTypeMapping, nullable: true);
                var occurrence = new ClickHouseLambdaParameterExpression(
                    aliasManager.GenerateTableAlias("n"), typeof(uint),
                    RelationalDependencies.TypeMappingSource.FindMapping(typeof(uint)), nullable: false);
                var lambda = new ClickHouseLambdaExpression([element, occurrence], sql.Equal(occurrence, sql.Constant(1u)));
                var occurrences = sql.Function(
                    "arrayEnumerateUniq", [except], nullable: true, [true], typeof(uint[]),
                    RelationalDependencies.TypeMappingSource.FindMapping(typeof(uint[])));
                distinct = sql.Function(
                    "arrayFilter", [lambda, except, occurrences], nullable: true, [false, true, true], first.Type, mapping);
            }
            else
            {
                distinct = sql.Function(
                    "arrayDistinct", [except], nullable: true, [true], first.Type, mapping);
            }

            return TranslatePrimitiveCollection(distinct, null, aliasManager.GenerateTableAlias("array"))!;
        }

        return base.TranslateExcept(source1, source2);
    }

    protected override ShapedQueryExpression TranslateIntersect(ShapedQueryExpression source1, ShapedQueryExpression source2)
    {
        TryGetConcatArray(source1, out var firstArray);
        TryGetConcatArray(source2, out var secondArray);
        if ((firstArray?.TypeMapping ?? secondArray?.TypeMapping) is ClickHouseArrayTypeMapping mapping
            && TryGetCollectionArray(source1, mapping, out var first)
            && TryGetCollectionArray(source2, mapping, out var second)
            && first.Type == second.Type
            && (first.TypeMapping is null || first.TypeMapping.StoreType == mapping.StoreType)
            && (second.TypeMapping is null || second.TypeMapping.StoreType == mapping.StoreType))
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            var arguments = new List<SqlExpression>();
            if (first is SqlFunctionExpression
                {
                    IsBuiltIn: true,
                    Name: "arrayIntersect",
                    Arguments: { Count: >= 2 } previousArguments
                })
            {
                arguments.AddRange(previousArguments);
            }
            else
            {
                arguments.Add(sql.ApplyTypeMapping(first, mapping));
            }

            arguments.Add(sql.ApplyTypeMapping(second, mapping));
            var argumentsPropagateNullability = new bool[arguments.Count];
            Array.Fill(argumentsPropagateNullability, true);
            var intersection = sql.Function(
                "arrayIntersect", arguments, nullable: true, argumentsPropagateNullability, first.Type, mapping);
            var aliasManager = ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager;
            return TranslatePrimitiveCollection(intersection, null, aliasManager.GenerateTableAlias("array"))!;
        }

        return base.TranslateIntersect(source1, source2);
    }

    protected override ShapedQueryExpression TranslateUnion(ShapedQueryExpression source1, ShapedQueryExpression source2)
    {
        TryGetConcatArray(source1, out var firstArray, allowEnumerableParameter: true);
        TryGetConcatArray(source2, out var secondArray, allowEnumerableParameter: true);
        if ((firstArray?.TypeMapping ?? secondArray?.TypeMapping) is ClickHouseArrayTypeMapping mapping
            && TryGetCollectionArray(source1, mapping, out var first, allowEnumerableParameter: true)
            && TryGetCollectionArray(source2, mapping, out var second, allowEnumerableParameter: true)
            && IsCompatibleArrayType(first.Type, mapping.ClrType)
            && IsCompatibleArrayType(second.Type, mapping.ClrType)
            && (first.TypeMapping is null || first.TypeMapping.StoreType == mapping.StoreType)
            && (second.TypeMapping is null || second.TypeMapping.StoreType == mapping.StoreType))
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            var arguments = new List<SqlExpression>();
            if (first is SqlFunctionExpression
                {
                    IsBuiltIn: true,
                    Name: "arrayUnion",
                    Arguments: { Count: >= 2 } previousArguments
                })
            {
                arguments.AddRange(previousArguments);
            }
            else
            {
                arguments.Add(sql.ApplyTypeMapping(first, mapping));
            }

            arguments.Add(sql.ApplyTypeMapping(second, mapping));
            var argumentsPropagateNullability = new bool[arguments.Count];
            Array.Fill(argumentsPropagateNullability, true);
            var union = sql.Function(
                "arrayUnion", arguments, nullable: true, argumentsPropagateNullability, mapping.ClrType, mapping);
            var aliasManager = ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager;
            return TranslatePrimitiveCollection(union, null, aliasManager.GenerateTableAlias("array"))!;
        }

        return base.TranslateUnion(source1, source2);
    }

    private bool TryGetCollectionArray(
        ShapedQueryExpression source, ClickHouseArrayTypeMapping mapping, [NotNullWhen(true)] out SqlExpression? array,
        bool allowEnumerableParameter = false)
    {
        if (TryGetConcatArray(source, out array, allowEnumerableParameter))
        {
            return true;
        }

        if (source.QueryExpression is SelectExpression
            {
                Tables: [ValuesExpression { RowValues: { Count: > 0 } rows } values],
                Predicate: null,
                GroupBy: [],
                Having: null,
                IsDistinct: false,
                Limit: null,
                Offset: null,
                Orderings: [{ IsAscending: true, Expression: ColumnExpression ordinal }]
            } select
            && values.ColumnNames.Count == 2
            && ordinal.TableAlias == values.Alias
            && ordinal.Name == values.ColumnNames[0]
            && IsCollectionProjection(source.ShaperExpression, select, values.Alias, values.ColumnNames[1]))
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            var elementMapping = (RelationalTypeMapping?)mapping.ElementTypeMapping;
            var elements = new List<SqlExpression>(rows.Count);
            foreach (var row in rows)
            {
                var element = row.Values[1];
                if (element.Type != mapping.ClrType.GetElementType()
                    || (element.TypeMapping is not null && element.TypeMapping.StoreType != elementMapping?.StoreType))
                {
                    array = null;
                    return false;
                }

                elements.Add(sql.ApplyTypeMapping(element, elementMapping));
            }

            array = sql.Function("array", elements, nullable: false, new bool[elements.Count], mapping.ClrType, mapping);
            return true;
        }

        array = null;
        return false;
    }

    private static bool TryGetConcatArray(
        ShapedQueryExpression source, [NotNullWhen(true)] out SqlExpression? array, bool allowEnumerableParameter = false)
    {
        if (TryGetUnnestArray(source, out array) && IsUnnestInNaturalOrder(source, out _, out _))
        {
            return true;
        }

        if (source.QueryExpression is SelectExpression
            {
                Tables: [ValuesExpression { ValuesParameter: { } parameter } values],
                Predicate: null,
                GroupBy: [],
                Having: null,
                IsDistinct: false,
                Limit: null,
                Offset: null,
                Orderings: [{ IsAscending: true, Expression: ColumnExpression ordinal }]
            } select
            && (parameter.Type.IsArray
                || allowEnumerableParameter && parameter.Type.IsGenericType
                    && parameter.Type.GetGenericTypeDefinition() == typeof(IEnumerable<>))
            && values.ColumnNames.Count == 2
            && ordinal.TableAlias == values.Alias
            && ordinal.Name == values.ColumnNames[0]
            && IsCollectionProjection(source.ShaperExpression, select, values.Alias, values.ColumnNames[1]))
        {
            array = parameter;
            return true;
        }

        array = null;
        return false;
    }

    protected override ShapedQueryExpression TranslateDistinct(ShapedQueryExpression source)
    {
        if (source.QueryExpression is SelectExpression querySelect
            && source.ShaperExpression is RelationalStructuralTypeShaperExpression { StructuralType: IComplexType }
            && TryGetJsonArrayUnnest(querySelect, out var jsonSelect, out var jsonUnnest))
        {
            var distinctArray = RelationalDependencies.SqlExpressionFactory.Function(
                "arrayDistinct", [jsonUnnest.Array], nullable: true, [true], jsonUnnest.Array.Type, jsonUnnest.Array.TypeMapping);
            jsonSelect.SetTables([jsonUnnest.Update(distinctArray)]);
            querySelect.ClearOrdering();
            return source;
        }

        if (TryGetUnnestArray(source, out var array)
            && IsUnnestInNaturalOrder(source, out var select, out var unnest))
        {
            var distinctArray = RelationalDependencies.SqlExpressionFactory.Function(
                "arrayDistinct", [array], nullable: true, [true], array.Type, array.TypeMapping);
            select.SetTables([unnest.Update(distinctArray)]);
            return source;
        }

        return base.TranslateDistinct(source);
    }

    private static bool TryGetJsonArrayUnnest(
        SelectExpression select,
        [NotNullWhen(true)] out SelectExpression? jsonSelect,
        [NotNullWhen(true)] out ClickHouseUnnestExpression? jsonUnnest)
    {
        if (select.Limit is not null
            || select.Offset is not null
            || select.IsDistinct
            || select.GroupBy.Count != 0
            || select.Having is not null)
        {
            jsonSelect = null;
            jsonUnnest = null;
            return false;
        }

        if (select is
            {
                Predicate: null,
                GroupBy: [],
                Having: null,
                IsDistinct: false,
                Limit: null,
                Offset: null
            }
            && select.Tables is [ClickHouseUnnestExpression
            {
                Array: SqlFunctionExpression { Name: "JSONExtractArrayRaw" }
            } unnest])
        {
            jsonSelect = select;
            jsonUnnest = unnest;
            return true;
        }

        foreach (var subquery in select.Tables.OfType<SelectExpression>())
        {
            if (TryGetJsonArrayUnnest(subquery, out jsonSelect, out jsonUnnest))
            {
                return true;
            }
        }

        jsonSelect = null;
        jsonUnnest = null;
        return false;
    }

    protected override ShapedQueryExpression? TranslateContains(ShapedQueryExpression source, Expression item)
    {
        if (TryGetUnnestArray(source, out var array)
            && TranslateExpression(item, applyDefaultTypeMapping: false) is { } translatedItem)
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            var elementMapping = (RelationalTypeMapping?)array.TypeMapping?.ElementTypeMapping;
            var has = sql.Function(
                "has", [array, sql.ApplyTypeMapping(translatedItem, elementMapping)],
                nullable: true, [true, false], typeof(byte));
            var contains = sql.Equal(has, sql.Constant((byte)1));
            var select = new SelectExpression(contains, ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager);
            return source.Update(
                select,
                Expression.Convert(new ProjectionBindingExpression(select, new ProjectionMember(), typeof(bool?)), typeof(bool)));
        }

        return base.TranslateContains(source, item);
    }

    protected override ShapedQueryExpression? TranslateElementAtOrDefault(
        ShapedQueryExpression source, Expression index, bool returnDefault)
    {
        if (!returnDefault
            && TryGetElementAtArray(source, out var array)
            && TranslateExpression(index) is { } translatedIndex)
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            var elementType = array.Type.GetElementType()!;
            var resultType = Nullable.GetUnderlyingType(elementType) ?? elementType;
            var elementMapping = (RelationalTypeMapping?)array.TypeMapping?.ElementTypeMapping;
            var element = sql.Function(
                "arrayElement", [array, sql.Add(translatedIndex, sql.Constant(1))],
                nullable: true, [false, false], resultType, elementMapping);
            var select = new SelectExpression(element, ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager);
            var nullableType = resultType.IsValueType ? typeof(Nullable<>).MakeGenericType(resultType) : resultType;
            Expression shaper = new ProjectionBindingExpression(select, new ProjectionMember(), nullableType);
            if (nullableType != elementType)
            {
                shaper = Expression.Convert(shaper, elementType);
            }

            return source.Update(select, shaper);
        }

        return base.TranslateElementAtOrDefault(source, index, returnDefault);
    }

    private bool TryGetElementAtArray(ShapedQueryExpression source, [NotNullWhen(true)] out SqlExpression? array)
    {
        if (TryGetUnnestArray(source, out array) && IsUnnestInNaturalOrder(source, out _, out _))
        {
            return true;
        }

        if (TryGetConcatArray(source, out var parameterArray)
            && parameterArray is SqlParameterExpression
            && (parameterArray.TypeMapping ?? RelationalDependencies.TypeMappingSource.FindMapping(parameterArray.Type))
                is ClickHouseArrayTypeMapping parameterMapping)
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            array = sql.Function(
                "CAST", [sql.ApplyTypeMapping(parameterArray, parameterMapping), sql.Constant(parameterMapping.StoreType)],
                nullable: true, [true, false], parameterArray.Type, parameterMapping);
            return true;
        }

        if (source.QueryExpression is SelectExpression
            {
                Tables: [ValuesExpression { RowValues: { Count: > 0 } rows }]
            }
            && rows[0].Values.Count > 1
            && RelationalDependencies.TypeMappingSource.FindMapping(rows[0].Values[1].Type.MakeArrayType())
                is ClickHouseArrayTypeMapping mapping
            && TryGetCollectionArray(source, mapping, out array))
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            array = sql.Function(
                "CAST", [array, sql.Constant(mapping.StoreType)], nullable: false, [true, false], array.Type, mapping);
            return true;
        }

        array = null;
        return false;
    }

    private static bool IsUnnestInNaturalOrder(
        ShapedQueryExpression source, [NotNullWhen(true)] out SelectExpression? select,
        [NotNullWhen(true)] out ClickHouseUnnestExpression? unnest)
    {
        if (source.QueryExpression is SelectExpression
            {
                Tables: [ClickHouseUnnestExpression table],
                Orderings: [{ IsAscending: true, Expression: ColumnExpression ordinal }]
            } collectionSelect
            && ordinal.TableAlias == table.Alias
            && ordinal.Name == ClickHouseUnnestExpression.OrdinalityColumnName)
        {
            select = collectionSelect;
            unnest = table;
            return true;
        }

        select = null;
        unnest = null;
        return false;
    }

    private static bool TryGetUnnestArray(ShapedQueryExpression source, [NotNullWhen(true)] out SqlExpression? array)
    {
        if (source.QueryExpression is SelectExpression
            {
                Tables: [ClickHouseUnnestExpression unnest],
                Predicate: null,
                GroupBy: [],
                Having: null,
                IsDistinct: false,
                Limit: null,
                Offset: null
            } collectionSelect
            && IsUnnestProjection(source.ShaperExpression, collectionSelect, unnest))
        {
            array = unnest.Array;
            return true;
        }

        array = null;
        return false;
    }

    private static bool IsUnnestProjection(Expression shaper, SelectExpression select, ClickHouseUnnestExpression unnest)
        => IsCollectionProjection(shaper, select, unnest.Alias, unnest.ColumnName);

    private static bool IsCollectionProjection(Expression shaper, SelectExpression select, string alias, string columnName)
    {
        if (shaper is UnaryExpression { NodeType: ExpressionType.Convert } convert
            && Nullable.GetUnderlyingType(convert.Operand.Type) == convert.Type)
        {
            shaper = convert.Operand;
        }

        return shaper is ProjectionBindingExpression binding
            && select.GetProjection(binding) is ColumnExpression column
            && column.TableAlias == alias
            && column.Name == columnName;
    }

    protected override ShapedQueryExpression? TransformJsonQueryToTable(JsonQueryExpression jsonQueryExpression)
    {
        if (jsonQueryExpression.StructuralType is not IComplexType complex
            || complex.GetComplexProperties().Any() && !jsonQueryExpression.IsCollection)
        {
            return base.TransformJsonQueryToTable(jsonQueryExpression);
        }

        var sql = RelationalDependencies.SqlExpressionFactory;
        var mappings = RelationalDependencies.TypeMappingSource;
        var stringMapping = mappings.FindMapping(typeof(string))!;
        var intMapping = mappings.FindMapping(typeof(int))!;

        var jsonColumn = jsonQueryExpression.JsonColumn;
        var json = string.Equals(jsonColumn.TypeMapping?.StoreType, "Json", StringComparison.OrdinalIgnoreCase)
            ? (SqlExpression)sql.Function("toJSONString", [jsonColumn], nullable: true, [true], typeof(string), stringMapping)
            : jsonColumn;

        var path = new List<SqlExpression> { json };
        foreach (var segment in jsonQueryExpression.Path)
        {
            path.Add(segment.PropertyName is string name
                ? sql.Constant(name.Replace(@"\", @"\\", StringComparison.Ordinal), stringMapping)
                : sql.Add(segment.ArrayIndex!, sql.Constant(1, intMapping)));
        }

        var array = sql.Function(
            "JSONExtractArrayRaw", path, nullable: true, Enumerable.Repeat(true, path.Count), typeof(string[]),
            mappings.FindMapping(typeof(string[])));
        var alias = ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager.GenerateTableAlias("json");
        var rows = new ClickHouseUnnestExpression(alias, array, JsonArrayValue, withOrdinality: true);
        var element = CreateSelect(jsonQueryExpression, rows, JsonArrayOrdinal, typeof(int), intMapping);
        var value = element.CreateColumnExpression(rows, JsonArrayValue, typeof(string), stringMapping);
        var properties = new Dictionary<ProjectionMember, Expression>();
        foreach (var property in complex.GetProperties())
        {
#if NET11_0_OR_GREATER
            if (jsonQueryExpression.FindJsonElement(property) is { PropertyName: string jsonName, StoreTypeMapping: { } mapping })
#else
            if (property.GetJsonPropertyName() is { } jsonName
                && property.FindRelationalTypeMapping() is { } mapping)
#endif
            {
                properties[new ProjectionMember().Append(new JsonProjectionMember(jsonName))] = new JsonScalarExpression(
                    value, [new PathSegment(jsonName)], Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType, mapping, property.IsNullable);
            }
        }

        foreach (var complexProperty in complex.GetComplexProperties())
        {
            if (complexProperty.ComplexType.GetJsonPropertyName() is not { } jsonName)
            {
                continue;
            }

            var nestedJson = sql.Function(
                "JSONExtractRaw", [value, sql.Constant(jsonName, stringMapping)],
                nullable: true, [true, false], typeof(string), stringMapping);
            properties[new ProjectionMember().Append(new JsonProjectionMember(jsonName))] = nestedJson;
        }

        // Preserve the array index as part of the derived table for ordered collection queries.
        properties[new ProjectionMember().Append(new JsonProjectionMember(JsonArrayOrdinal))]
            = element.CreateColumnExpression(rows, JsonArrayOrdinal, typeof(int), intMapping, columnNullable: false);
        element.ReplaceProjection(properties);
        element.PushdownIntoSubquery();
        var projectedRows = element.Tables[0];
        var select = CreateSelect(jsonQueryExpression, projectedRows, JsonArrayOrdinal, typeof(int), intMapping);
        select.AppendOrdering(new OrderingExpression(
            select.CreateColumnExpression(projectedRows, JsonArrayOrdinal, typeof(int), intMapping, columnNullable: false),
            ascending: true));

        return new ShapedQueryExpression(
            select,
            new RelationalStructuralTypeShaperExpression(
                complex, new ProjectionBindingExpression(select, new ProjectionMember(), typeof(ValueBuffer)), nullable: false));
    }

    private sealed class JsonProjectionMember : MemberInfo
    {
        public JsonProjectionMember(string name)
        {
            Name = name;
        }

        public override string Name { get; }
        public override Type? DeclaringType => null;
        public override Type? ReflectedType => null;
        public override MemberTypes MemberType => MemberTypes.Property;
        public override object[] GetCustomAttributes(bool inherit) => [];
        public override object[] GetCustomAttributes(Type attributeType, bool inherit) => [];
        public override bool IsDefined(Type attributeType, bool inherit) => false;
    }

    protected override ShapedQueryExpression? TranslateTake(ShapedQueryExpression source, Expression count)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(count);

        var translation = _sqlTranslator.Translate(count);
        if (TryGetUnnestArray(source, out var array)
            && IsUnnestInNaturalOrder(source, out var select, out var unnest)
            && translation is not null)
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            var sourceArray = array;
            SqlExpression offset = sql.Constant(1);
            if (array is SqlFunctionExpression
            {
                IsBuiltIn: true,
                Name: "arraySlice",
                Arguments: [var slicedSource, var slicedOffset]
            })
            {
                sourceArray = slicedSource;
                offset = slicedOffset;
            }

            var length = TranslateNonNegativeCount(translation);
            var slicedArray = sql.Function(
                "arraySlice", [sourceArray, offset, length], nullable: true, [true, false, false],
                array.Type, array.TypeMapping);

            select.SetTables([unnest.Update(slicedArray)]);
            return source;
        }

        var selectExpression = (SelectExpression)source.QueryExpression;

        if (translation != null)
        {
            selectExpression.ApplyLimit(translation);

            return source;
        }

        return null;
    }

    protected override ShapedQueryExpression? TranslateSkip(ShapedQueryExpression source, Expression count)
    {
        if (TryGetUnnestArray(source, out var array)
            && IsUnnestInNaturalOrder(source, out var select, out var unnest)
            && TranslateExpression(count) is { } translatedCount)
        {
            var slicedArray = TranslateArraySkip(array, translatedCount);
            select.SetTables([unnest.Update(slicedArray)]);
            return source;
        }

        if (TryGetConcatArray(source, out var parameterArray)
            && parameterArray is SqlParameterExpression { Type.IsArray: true }
            && (parameterArray.TypeMapping ?? RelationalDependencies.TypeMappingSource.FindMapping(parameterArray.Type))
                is ClickHouseArrayTypeMapping mapping
            && TranslateExpression(count) is { } parameterCount)
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            var slicedArray = TranslateArraySkip(sql.ApplyTypeMapping(parameterArray, mapping), parameterCount);
            var aliasManager = ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager;
            return TranslatePrimitiveCollection(slicedArray, null, aliasManager.GenerateTableAlias("array"));
        }

        return base.TranslateSkip(source, count);
    }

    private SqlExpression TranslateArraySkip(SqlExpression array, SqlExpression count)
    {
        var sql = RelationalDependencies.SqlExpressionFactory;
        var offset = count is SqlConstantExpression { Value: int countValue }
            ? sql.Constant((long)Math.Max(countValue, 0) + 1L)
            : sql.Add(TranslateNonNegativeCount(count), sql.Constant(1));
        return sql.Function(
            "arraySlice", [array, offset], nullable: true, [true, false], array.Type, array.TypeMapping);
    }

    private SqlExpression TranslateNonNegativeCount(SqlExpression count)
    {
        var sql = RelationalDependencies.SqlExpressionFactory;
        if (count is SqlConstantExpression { Value: int countValue })
        {
            return sql.Constant(Math.Max(countValue, 0), count.TypeMapping);
        }

        var zero = sql.ApplyTypeMapping(sql.Constant(0), count.TypeMapping);
        return sql.Function(
            "greatest", [count, zero], nullable: false, [false, false], count.Type, count.TypeMapping);
    }

    protected override ShapedQueryExpression? TranslateOrderBy(ShapedQueryExpression source, LambdaExpression keySelector, bool ascending)
    {
        if (keySelector.Body == keySelector.Parameters[0]
            && SharedTypeExtensions.IsInteger(keySelector.ReturnType)
            && (Nullable.GetUnderlyingType(keySelector.ReturnType) ?? keySelector.ReturnType) != typeof(char)
            && TryGetUnnestArray(source, out var array)
            && array.TypeMapping?.ElementTypeMapping is RelationalTypeMapping
                { StoreType: "Int8" or "UInt8" or "Int16" or "UInt16" or "Int32" or "UInt32" or "Int64" or "UInt64" }
            && IsUnnestInNaturalOrder(source, out var select, out var unnest))
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            SqlExpression sorted;
            if (Nullable.GetUnderlyingType(keySelector.ReturnType) is { } elementType)
            {
                var aliasManager = ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager;
                var element = new ClickHouseLambdaParameterExpression(
                    aliasManager.GenerateTableAlias("x"), elementType,
                    (RelationalTypeMapping?)array.TypeMapping.ElementTypeMapping, nullable: true);
                var sortKeyType = typeof(ValueTuple<,>).MakeGenericType(typeof(bool), keySelector.ReturnType);
                if (RelationalDependencies.TypeMappingSource.FindMapping(sortKeyType) is not { } sortKeyMapping)
                {
                    return ProjectSubqueryOrdering(base.TranslateOrderBy(source, keySelector, ascending));
                }

                var sortKey = new ClickHouseRowValueExpression(
                    [sql.IsNotNull(element), element], sortKeyType, sortKeyMapping);
                var lambda = new ClickHouseLambdaExpression([element], sortKey);
                sorted = sql.Function(
                    ascending ? "arraySort" : "arrayReverseSort", [lambda, array],
                    nullable: true, [false, true], array.Type, array.TypeMapping);
            }
            else
            {
                sorted = sql.Function(
                    ascending ? "arraySort" : "arrayReverseSort", [array], nullable: true, [true], array.Type, array.TypeMapping);
            }

            select.SetTables([unnest.Update(sorted)]);
            return source;
        }

        return ProjectSubqueryOrdering(base.TranslateOrderBy(source, keySelector, ascending));
    }

    protected override ShapedQueryExpression? TranslateThenBy(ShapedQueryExpression source, LambdaExpression keySelector, bool ascending)
        => ProjectSubqueryOrdering(base.TranslateThenBy(source, keySelector, ascending));

    private static ShapedQueryExpression? ProjectSubqueryOrdering(ShapedQueryExpression? query)
    {
        if (query?.QueryExpression is SelectExpression { Orderings.Count: > 0 } select
            && ScalarSubqueryFinder.ContainsSubquery(select.Orderings[^1].Expression))
        {
            // ClickHouse can evaluate a correlated scalar in a projection and order by its result.
            select.PushdownIntoSubquery();
        }

        return query;
    }

    private sealed class ScalarSubqueryFinder : ExpressionVisitor
    {
        private bool _found;

        public static bool ContainsSubquery(SqlExpression expression)
        {
            ScalarSubqueryFinder finder = new();
            finder.Visit(expression);

            return finder._found;
        }

        protected override Expression VisitExtension(Expression node)
        {
            if (node is ScalarSubqueryExpression)
            {
                _found = true;
                return node;
            }

            return base.VisitExtension(node);
        }
    }
}
