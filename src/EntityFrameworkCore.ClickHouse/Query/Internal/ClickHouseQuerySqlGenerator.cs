using ClickHouse.EntityFrameworkCore.Extensions;
using ClickHouse.EntityFrameworkCore.Query.Expressions;
using ClickHouse.EntityFrameworkCore.Query.Expressions.Internal;
using ClickHouse.EntityFrameworkCore.Storage.Internal;
using ClickHouse.EntityFrameworkCore.Storage.Internal.Mapping;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;

namespace ClickHouse.EntityFrameworkCore.Query.Internal;

public partial class ClickHouseQuerySqlGenerator : QuerySqlGenerator
{
    private static readonly ClickHouseStringTypeMapping s_stringTypeMapping = new();
    private bool _hasOuterJoin;
    private bool _aliasJoinedProjection;
    private string? _deleteAlias;
    private readonly Stack<SelectExpression> _selectScopes = new();
    private ClickHouseUnnestExpression? _projectedArrayJoin;
    private bool _projectedOuterArrayJoin;

    public ClickHouseQuerySqlGenerator(QuerySqlGeneratorDependencies dependencies)
        : base(dependencies)
    {
    }

    protected override void GenerateRootCommand(Expression queryExpression)
    {
        _hasOuterJoin = false;
        base.GenerateRootCommand(queryExpression);

        if (queryExpression is SelectExpression && _hasOuterJoin)
        {
            // EF uses SQL NULL to identify the missing side of an outer join.
            Sql.AppendLine().Append("SETTINGS join_use_nulls = 1");
        }
    }

    protected override Expression VisitExtension(Expression extensionExpression)
    {
        _hasOuterJoin |= extensionExpression is LeftJoinExpression or RightJoinExpression;
#if NET11_0_OR_GREATER
        _hasOuterJoin |= extensionExpression is FullJoinExpression;
#endif

        return extensionExpression switch
        {
            ClickHouseTrimExpression e => VisitTrim(e),
            ClickHouseRowValueExpression e => VisitRowValue(e),
            ClickHouseUnnestExpression e => VisitUnnest(e),
            ClickHouseLambdaExpression e => VisitLambda(e),
            ClickHouseLambdaParameterExpression e => VisitLambdaParameter(e),

            _ => base.VisitExtension(extensionExpression)
        };
    }

    private Expression VisitLambda(ClickHouseLambdaExpression lambda)
    {
        Sql.Append("(");
        for (var i = 0; i < lambda.Args.Length; i++)
        {
            if (i > 0)
            {
                Sql.Append(", ");
            }

            Visit(lambda.Args[i]);
        }

        Sql.Append(") -> ");
        Visit(lambda.Body);
        return lambda;
    }

    private Expression VisitLambdaParameter(ClickHouseLambdaParameterExpression parameter)
    {
        Sql.Append(Dependencies.SqlGenerationHelper.DelimitIdentifier(parameter.Name));
        return parameter;
    }

    private Expression VisitUnnest(ClickHouseUnnestExpression unnest)
    {
        if (unnest.WithOrdinality
            && (_selectScopes.Count == 0 || OrdinalityReferenceFinder.Contains(_selectScopes.Peek(), unnest.Alias)))
        {
            Sql.Append("(SELECT tupleElement(__array_entry, 1) AS ")
                .Append(Dependencies.SqlGenerationHelper.DelimitIdentifier(unnest.ColumnName))
                .Append(", toInt32(tupleElement(__array_entry, 2)) AS ")
                .Append(Dependencies.SqlGenerationHelper.DelimitIdentifier(ClickHouseUnnestExpression.OrdinalityColumnName))
                .Append(" FROM (SELECT arrayJoin(arrayZip(");
            Visit(unnest.Array);
            Sql.Append(", arrayEnumerate(");
            Visit(unnest.Array);
            Sql.Append("))) AS __array_entry))");
        }
        else
        {
            Sql.Append("(SELECT arrayJoin(");
            Visit(unnest.Array);
            Sql.Append(") AS ")
                .Append(Dependencies.SqlGenerationHelper.DelimitIdentifier(unnest.ColumnName))
                .Append(")");
        }

        Sql.Append(AliasSeparator).Append(Dependencies.SqlGenerationHelper.DelimitIdentifier(unnest.Alias));
        return unnest;
    }

    private sealed class OrdinalityReferenceFinder(string alias) : ExpressionVisitor
    {
        private bool _found;

        public static bool Contains(SelectExpression select, string alias)
        {
            var finder = new OrdinalityReferenceFinder(alias);
            foreach (var projection in select.Projection)
            {
                finder.Visit(projection.Expression);
            }

            finder.Visit(select.Predicate);
            foreach (var group in select.GroupBy)
            {
                finder.Visit(group);
            }

            finder.Visit(select.Having);
            foreach (var ordering in select.Orderings)
            {
                finder.Visit(ordering.Expression);
            }

            finder.Visit(select.Limit);
            finder.Visit(select.Offset);
            foreach (var table in select.Tables)
            {
                if (table is not ClickHouseUnnestExpression { Alias: var tableAlias } || tableAlias != alias)
                {
                    finder.Visit(table);
                }
            }

            return finder._found;
        }

        protected override Expression VisitExtension(Expression node)
        {
            if (node is ColumnExpression column
                && column.TableAlias == alias
                && column.Name == ClickHouseUnnestExpression.OrdinalityColumnName)
            {
                _found = true;
            }

            return _found ? node : base.VisitExtension(node);
        }
    }

    protected override Expression VisitJsonScalar(JsonScalarExpression jsonScalarExpression)
    {
        if (jsonScalarExpression.Path.Count == 0)
        {
            if (jsonScalarExpression is { IsNullable: true, TypeMapping: ClickHouseJsonTypeMapping { StoreType: "String" } })
            {
                Sql.Append("nullIf(");
                Visit(jsonScalarExpression.Json);
                Sql.Append(", '')");
            }
            else
            {
                Visit(jsonScalarExpression.Json);
            }

            return jsonScalarExpression;
        }

        if (jsonScalarExpression.TypeMapping is not { } typeMapping
            || typeMapping is ClickHouseJsonTypeMapping { StoreType: not "String", ClrType: var clrType }
                && clrType != typeof(JsonTypePlaceholder))
        {
            return base.VisitJsonScalar(jsonScalarExpression);
        }

        bool extractsStructuralJson = typeMapping is ClickHouseJsonTypeMapping;
        bool extractsJsonText = extractsStructuralJson
            || typeMapping.StoreType == "String" && typeMapping.ElementTypeMapping != null;
        if (extractsJsonText)
        {
            Sql.Append(extractsStructuralJson ? "nullIf(nullIf(JSONExtractRaw(" : "nullIf(JSONExtractRaw(");
        }
        else
        {
            Sql.Append("JSONExtract(");
        }

        bool nativeJson = string.Equals(jsonScalarExpression.Json.TypeMapping?.StoreType, "Json", StringComparison.OrdinalIgnoreCase)
            && !IsRawJsonProjection(jsonScalarExpression.Json);

        if (nativeJson)
        {
            Sql.Append("toJSONString(");
        }

        Visit(jsonScalarExpression.Json);

        if (nativeJson)
        {
            Sql.Append(")");
        }

        foreach (PathSegment segment in jsonScalarExpression.Path)
        {
            Sql.Append(", ");

            if (segment.PropertyName is string propertyName)
            {
                string escapedName = propertyName.Replace(@"\", @"\\", StringComparison.Ordinal);
                Sql.Append(s_stringTypeMapping.GenerateSqlLiteral(escapedName));
            }
            else
            {
                // EF Core's JSON path indexes are zero-based. ClickHouse uses one-based indexes.
                Sql.Append("(CAST(");
                Visit(segment.ArrayIndex!);
                Sql.Append(" AS Int64) + 1)");
            }
        }

        if (extractsJsonText)
        {
            Sql.Append(extractsStructuralJson ? "), ''), 'null')" : "), '')");
        }
        else
        {
            string returnType = jsonScalarExpression.IsNullable
                ? typeMapping.StoreType.GetNullableType()!
                : typeMapping.StoreType;

            Sql.Append(", ").Append(s_stringTypeMapping.GenerateSqlLiteral(returnType)).Append(")");
        }

        return jsonScalarExpression;
    }

    private bool IsRawJsonProjection(SqlExpression expression)
    {
        if (expression is not ColumnExpression column)
        {
            return false;
        }

        foreach (var select in _selectScopes)
        {
            if (select.Tables.OfType<SelectExpression>().Any(subquery =>
                    subquery.Alias == column.TableAlias
                    && subquery.Projection.Any(projection =>
                        projection.Alias == column.Name
                        && projection.Expression is SqlFunctionExpression { Name: "JSONExtractRaw" })))
            {
                return true;
            }
        }

        return false;
    }

    protected override Expression VisitSelect(SelectExpression selectExpression)
    {
        bool parentAliases = _aliasJoinedProjection;
        var parentOrderingJoins = _orderingJoins;
        _aliasJoinedProjection = selectExpression.Alias != null && selectExpression.Tables.Count > 1;
        _selectScopes.Push(selectExpression);
        _orderingJoins = FindCorrelatedOrderingJoins(selectExpression);
        try
        {
            return TryGenerateCorrelatedArrayJoinCount(selectExpression)
                ? selectExpression
                : base.VisitSelect(selectExpression);
        }
        finally
        {
            _selectScopes.Pop();
            _aliasJoinedProjection = parentAliases;
            _orderingJoins = parentOrderingJoins;
        }
    }

    private bool TryGenerateCorrelatedArrayJoinCount(SelectExpression select)
    {
        if (GetCorrelatedArrayJoinCount(select) is not { } join)
        {
            return false;
        }

        // arrayJoin preserves duplicate matches without a correlated JOIN on the array subquery.
        Sql.Append("SELECT ");
        Visit(join.Projection);
        Sql.AppendLine().Append("FROM ");
        Visit(join.Values);
        Sql.AppendLine().Append("WHERE ");
        Visit(join.Value);
        Sql.Append(" = arrayJoin(");
        Visit(join.Unnest.Array);
        Sql.Append(")");
        return true;
    }

    private static (ProjectionExpression Projection, ValuesExpression Values, ClickHouseUnnestExpression Unnest, ColumnExpression Value)?
        GetCorrelatedArrayJoinCount(SelectExpression select)
    {
        if (select is not
            {
                Alias: null,
                IsDistinct: false,
                Predicate: null,
                GroupBy: [],
                Having: null,
                Orderings: [],
                Limit: null,
                Offset: null,
                Projection:
                [
                    { Expression: SqlFunctionExpression { Name: "COUNT", Arguments: [SqlFragmentExpression { Sql: "*" }] } } countProjection
                ],
                Tables: [_, _]
            })
        {
            return null;
        }

        (ValuesExpression? Values, ClickHouseUnnestExpression? Unnest, SqlBinaryExpression? Predicate) join = select.Tables switch
        {
            [ValuesExpression values, InnerJoinExpression
            {
                Table: ClickHouseUnnestExpression unnest,
                JoinPredicate: SqlBinaryExpression predicate
            }] => (values, unnest, predicate),
            [ClickHouseUnnestExpression unnest, InnerJoinExpression
            {
                Table: ValuesExpression values,
                JoinPredicate: SqlBinaryExpression predicate
            }] => (values, unnest, predicate),
            _ => (null, null, null)
        };

        if (join.Values is not { } valueTable
            || join.Unnest is not { } arrayTable
            || join.Predicate is not
            {
                OperatorType: ExpressionType.Equal,
                Left: ColumnExpression left,
                Right: ColumnExpression right
            }
            || !TableReferenceVisitor.IsCorrelated(arrayTable))
        {
            return null;
        }

        var key = left.TableAlias == valueTable.Alias && right.TableAlias == arrayTable.Alias && right.Name == arrayTable.ColumnName
            ? left
            : right.TableAlias == valueTable.Alias && left.TableAlias == arrayTable.Alias && left.Name == arrayTable.ColumnName
                ? right
                : null;
        if (key is null)
        {
            return null;
        }

        return (countProjection, valueTable, arrayTable, key);
    }

    protected override void GenerateIn(InExpression inExpression, bool negated)
    {
        if (GetJsonGroupedSum(inExpression) is not { } group)
        {
            base.GenerateIn(inExpression, negated);
            return;
        }

        var keyElement = new ClickHouseLambdaParameterExpression("__ch_group_key", typeof(string), s_stringTypeMapping, false);
        var sumElement = new ClickHouseLambdaParameterExpression("__ch_group_item", typeof(string), s_stringTypeMapping, false);
        var keyForGroup = new JsonScalarExpression(keyElement, group.Key.Path, group.Key.Type, group.Key.TypeMapping, false);
        var keyForItem = new JsonScalarExpression(sumElement, group.Key.Path, group.Key.Type, group.Key.TypeMapping, false);
        var valueForItem = new JsonScalarExpression(sumElement, group.Value.Path, group.Value.Type, group.Value.TypeMapping, false);

        // Avoid ClickHouse's unsupported correlated IN over a grouped subquery.
        if (negated)
        {
            Sql.Append("NOT ");
        }

        Sql.Append("arrayExists(__ch_group_key -> arraySum(__ch_group_item -> if(");
        Visit(keyForItem);
        Sql.Append(" = ");
        Visit(keyForGroup);
        Sql.Append(", ");
        Visit(valueForItem);
        Sql.Append(", 0), ");
        GenerateJsonGroupedSumArray(group.Array);
        Sql.Append(") = ");
        Visit(inExpression.Item);
        Sql.Append(", ");
        GenerateJsonGroupedSumArray(group.Array);
        Sql.Append(")");
    }

    private void GenerateJsonGroupedSumArray(SqlFunctionExpression array)
    {
        Sql.Append("JSONExtractArrayRaw(ifNull(");
        Visit(array.Arguments[0]);
        Sql.Append(", '[]'))");
    }

    private static (SqlFunctionExpression Array, JsonScalarExpression Key, JsonScalarExpression Value)? GetJsonGroupedSum(InExpression expression)
    {
        if (expression.Item is not SqlConstantExpression { Value: int }
            || expression.Subquery is not
            {
                Tables:
                [
                    SelectExpression inner
                ],
                Projection:
                [
                    {
                        Expression: SqlFunctionExpression
                        {
                            Name: "COALESCE",
                            Arguments:
                            [
                                SqlFunctionExpression { Name: "SUM", Arguments: [ColumnExpression sumColumn] },
                                SqlConstantExpression { Value: 0 }
                            ]
                        }
                    }
                ],
                GroupBy: [ColumnExpression keyColumn],
                Predicate: null,
                Having: null,
                IsDistinct: false,
                Orderings: [],
                Limit: null,
                Offset: null
            }
            || keyColumn.TableAlias != inner.Alias
            || sumColumn.TableAlias != inner.Alias
            || GetJsonGroupedSumProperty(inner, keyColumn) is not { } keyProperty
            || GetJsonGroupedSumProperty(inner, sumColumn) is not { } valueProperty
            || keyProperty.Unnest != valueProperty.Unnest
            || keyProperty.Unnest is not
            {
                Array: SqlFunctionExpression
                {
                    Name: "JSONExtractArrayRaw",
                    Arguments: [ColumnExpression arrayColumn]
                } array
            } unnest
            || !TableReferenceVisitor.IsCorrelated(unnest)
            || keyProperty.Json is not
            {
                Json: ColumnExpression keyJson,
                IsNullable: false,
                TypeMapping: { StoreType: "String", Converter: null }
            } key
            || valueProperty.Json is not
            {
                Json: ColumnExpression valueJson,
                IsNullable: false,
                TypeMapping: { StoreType: "Int32", Converter: null }
            } value
            || key.Type != typeof(string)
            || value.Type != typeof(int)
            || arrayColumn.TableAlias is "__ch_group_key" or "__ch_group_item"
            || keyJson.TableAlias != unnest.Alias
            || valueJson.TableAlias != unnest.Alias
            || keyJson.Name != unnest.ColumnName
            || valueJson.Name != unnest.ColumnName
            || key.Path.Count == 0
            || value.Path.Count == 0
            || key.Path.Any(segment => segment.PropertyName is null)
            || value.Path.Any(segment => segment.PropertyName is null))
        {
            return null;
        }

        return (array, key, value);
    }

    private static (JsonScalarExpression Json, ClickHouseUnnestExpression Unnest)? GetJsonGroupedSumProperty(
        SelectExpression select, ColumnExpression column)
    {
        while (select is
               {
                   Tables: [var table],
                   Predicate: null,
                   GroupBy: [],
                   Having: null,
                   IsDistinct: false,
                   Orderings: [],
                   Limit: null,
                   Offset: null
               }
               && column.TableAlias == select.Alias)
        {
            var projection = select.Projection.FirstOrDefault(p => p.Alias == column.Name)?.Expression;
            if (table is ClickHouseUnnestExpression unnest && projection is JsonScalarExpression json)
            {
                return (json, unnest);
            }

            if (table is not SelectExpression nested || projection is not ColumnExpression next)
            {
                return null;
            }

            select = nested;
            column = next;
        }

        return null;
    }

    protected override Expression VisitScalarSubquery(ScalarSubqueryExpression scalarSubqueryExpression)
    {
        if (_orderingJoins?.TryGetValue(scalarSubqueryExpression, out CorrelatedOrderingJoin? orderingJoin) == true)
        {
            DelimitIdentifier(orderingJoin.Alias);
            Sql.Append(".");
            DelimitIdentifier(CorrelatedResultColumn);

            return scalarSubqueryExpression;
        }

        SelectExpression subquery = scalarSubqueryExpression.Subquery;
        if (GetJsonArraySum(subquery) is { } jsonSum)
        {
            var element = new ClickHouseLambdaParameterExpression(
                "__ch_sum_item", typeof(string), s_stringTypeMapping, false);
            var value = new JsonScalarExpression(
                element, jsonSum.Value.Path, jsonSum.Value.Type, jsonSum.Value.TypeMapping, false);

            Sql.Append("arraySum(__ch_sum_item -> ");
            Visit(value);
            Sql.Append(", ");
            Visit(jsonSum.Array);
            Sql.Append(")");
            return scalarSubqueryExpression;
        }

        if (GetJsonNestedMaxSum(subquery) is { } nestedAggregate)
        {
            var innerElement = new ClickHouseLambdaParameterExpression(
                "__ch_nested_item", typeof(string), s_stringTypeMapping, false);
            var value = new JsonScalarExpression(
                innerElement, nestedAggregate.Value.Path, nestedAggregate.Value.Type, nestedAggregate.Value.TypeMapping, false);

            // An empty inner array contributes zero, as does a NULL MAX to the outer coalesced SUM.
            Sql.Append("arraySum(__ch_outer_item -> arrayMax(arrayMap(__ch_nested_item -> ");
            Visit(value);
            Sql.Append(", JSONExtractArrayRaw(JSONExtractRaw(__ch_outer_item, ");
            Visit(nestedAggregate.NestedName);
            Sql.Append(")))), ");
            Visit(nestedAggregate.Array);
            Sql.Append(")");
            return scalarSubqueryExpression;
        }
        if (GetCorrelatedArrayJoinCount(subquery) is not null)
        {
            Sql.Append("coalesce(");
            base.VisitScalarSubquery(scalarSubqueryExpression);
            Sql.Append(", 0)");
            return scalarSubqueryExpression;
        }

        if (subquery.Projection is
            [{
                Expression: SqlFunctionExpression
                {
                    Name: "COALESCE",
                    Arguments: [SqlFunctionExpression { Name: "SUM" }, SqlConstantExpression fallback]
                }
            }])
        {
            // A correlated aggregate can yield NULL for an unmatched outer row even when its own result is coalesced.
            Sql.Append("coalesce(");
            base.VisitScalarSubquery(scalarSubqueryExpression);
            Sql.Append(", ");
            Visit(fallback);
            Sql.Append(")");

            return scalarSubqueryExpression;
        }

        if (subquery is
            {
                Tables: [TableExpression source],
                Projection: [{ Expression: ColumnExpression selected }],
                Offset: null,
                Limit: SqlConstantExpression { Value: 1 },
                GroupBy.Count: 0,
                Having: null,
                Predicate: { } predicate
            }
            && selected.TableAlias == source.Alias
            && GetMatchingColumn(predicate, selected) is ColumnExpression outer
            && IsGroupKeyFromSameTable(outer, selected, source))
        {
            // The grouped input already contains a row with this key, and the subquery selects that same key.
            Visit(outer);
            return scalarSubqueryExpression;
        }

        return base.VisitScalarSubquery(scalarSubqueryExpression);
    }

    private static (SqlExpression Array, JsonScalarExpression Value)? GetJsonArraySum(SelectExpression select)
    {
        if (select is not
            {
                Tables:
                [
                    SelectExpression
                    {
                        Tables:
                        [
                            ClickHouseUnnestExpression
                            {
                                Array: SqlFunctionExpression
                                {
                                    Name: "JSONExtractArrayRaw",
                                    Arguments: [ColumnExpression { IsNullable: false } arrayColumn]
                                } array
                            } unnest
                        ],
                        Predicate: null,
                        GroupBy: [],
                        Having: null,
                        IsDistinct: false,
                        Orderings: [],
                        Limit: null,
                        Offset: null
                    } source
                ],
                Projection:
                [
                    {
                        Expression: SqlFunctionExpression
                        {
                            Name: "COALESCE",
                            Arguments:
                            [
                                SqlFunctionExpression { Name: "SUM", Arguments: [ColumnExpression valueColumn] },
                                SqlConstantExpression { Value: 0 }
                            ]
                        }
                    }
                ],
                Predicate: null,
                GroupBy: [],
                Having: null,
                IsDistinct: false,
                Orderings: [],
                Limit: null,
                Offset: null
            }
            || arrayColumn.TableAlias == "__ch_sum_item"
            || !TableReferenceVisitor.IsCorrelated(unnest)
            || valueColumn.TableAlias != source.Alias
            || source.Projection.FirstOrDefault(p => p.Alias == valueColumn.Name)?.Expression is not JsonScalarExpression
            {
                Json: ColumnExpression element,
                IsNullable: false,
                TypeMapping: { StoreType: "Int32", Converter: null }
            } value
            || value.Type != typeof(int)
            || element.TableAlias != unnest.Alias
            || element.Name != unnest.ColumnName
            || value.Path.Count == 0
            || value.Path.Any(segment => segment.PropertyName is null))
        {
            return null;
        }

        return (array, value);
    }

    private static (SqlExpression Array, SqlConstantExpression NestedName, JsonScalarExpression Value)?
        GetJsonNestedMaxSum(SelectExpression select)
    {
        if (select is not
            {
                Tables:
                [
                    SelectExpression
                    {
                        Tables:
                        [
                            ClickHouseUnnestExpression
                            {
                                Array: SqlFunctionExpression
                                {
                                    Name: "JSONExtractArrayRaw",
                                    Arguments: [ColumnExpression outerColumn]
                                } array
                            } outerUnnest
                        ],
                        Predicate: null,
                        GroupBy: [],
                        Having: null,
                        IsDistinct: false,
                        Orderings: [],
                        Limit: null,
                        Offset: null
                    } outer
                ],
                Projection:
                [
                    {
                        Expression: SqlFunctionExpression
                        {
                            Name: "COALESCE",
                            Arguments:
                            [
                                SqlFunctionExpression
                                {
                                    Name: "SUM",
                                    Arguments: [ScalarSubqueryExpression { Subquery: var maxQuery }]
                                },
                                SqlConstantExpression { Value: 0 }
                            ]
                        }
                    }
                ],
                Predicate: null,
                GroupBy: [],
                Having: null,
                IsDistinct: false,
                Orderings: [],
                Limit: null,
                Offset: null
            }
            || maxQuery is not
            {
                Tables:
                [
                    SelectExpression
                    {
                        Tables:
                        [
                            ClickHouseUnnestExpression
                            {
                                Array: SqlFunctionExpression
                                {
                                    Name: "JSONExtractArrayRaw",
                                    Arguments: [ColumnExpression nestedColumn]
                                }
                            } nestedUnnest
                        ],
                        Predicate: null,
                        GroupBy: [],
                        Having: null,
                        IsDistinct: false,
                        Orderings: [],
                        Limit: null,
                        Offset: null
                    } nested
                ],
                Projection:
                [
                    { Expression: SqlFunctionExpression { Name: "MAX", Arguments: [ColumnExpression valueColumn] } }
                ],
                Predicate: null,
                GroupBy: [],
                Having: null,
                IsDistinct: false,
                Orderings: [],
                Limit: null,
                Offset: null
            }
            || outerColumn.TableAlias is "__ch_outer_item" or "__ch_nested_item"
            || !TableReferenceVisitor.IsCorrelated(outerUnnest)
            || nestedColumn.TableAlias != outer.Alias
            || valueColumn.TableAlias != nested.Alias
            || outer.Projection.FirstOrDefault(p => p.Alias == nestedColumn.Name)?.Expression is not SqlFunctionExpression
            {
                Name: "JSONExtractRaw",
                Arguments: [ColumnExpression outerElement, SqlConstantExpression { Value: string } nestedName]
            }
            || outerElement.TableAlias != outerUnnest.Alias
            || outerElement.Name != outerUnnest.ColumnName
            || nested.Projection.FirstOrDefault(p => p.Alias == valueColumn.Name)?.Expression is not JsonScalarExpression
            {
                Json: ColumnExpression nestedElement,
                IsNullable: false,
                TypeMapping: { StoreType: "Int32", Converter: null }
            } value
            || value.Type != typeof(int)
            || nestedElement.TableAlias != nestedUnnest.Alias
            || nestedElement.Name != nestedUnnest.ColumnName
            || value.Path.Count == 0
            || value.Path.Any(segment => segment.PropertyName is null))
        {
            return null;
        }

        return (array, nestedName, value);
    }

    protected override void GenerateSetOperation(SetOperationBase setOperation)
    {
        if (setOperation is not UnionExpression { IsDistinct: true })
        {
            base.GenerateSetOperation(setOperation);
            return;
        }

        GenerateSetOperationOperand(setOperation, setOperation.Source1);
        Sql.AppendLine().AppendLine("UNION DISTINCT");
        GenerateSetOperationOperand(setOperation, setOperation.Source2);
    }

    protected override Expression VisitOrdering(OrderingExpression orderingExpression)
    {
        base.VisitOrdering(orderingExpression);

        if (orderingExpression is { IsAscending: true, Expression: ColumnExpression { IsNullable: true } column }
            && _selectScopes.TryPeek(out SelectExpression? select)
            && select.Tables.OfType<SelectExpression>().Any(table => table.Alias == column.TableAlias
                && table.Projection.Any(projection => projection.Alias == column.Name && projection.Expression is ScalarSubqueryExpression)))
        {
            Sql.Append(" NULLS FIRST");
        }

        return orderingExpression;
    }

    private bool IsGroupKeyFromSameTable(ColumnExpression outer, ColumnExpression selected, TableExpression source)
        => _selectScopes.SelectMany(static scope => scope.Tables.OfType<SelectExpression>())
            .Any(group => group.Alias == outer.TableAlias
                && group.Tables is [TableExpression groupSource]
                && groupSource.Name == source.Name
                && groupSource.Schema == source.Schema
                && group.Projection.Any(projection => projection.Alias == outer.Name
                    && projection.Expression is ColumnExpression groupingColumn
                    && groupingColumn.TableAlias == groupSource.Alias
                    && groupingColumn.Name == selected.Name
                    && group.GroupBy.Contains(groupingColumn)));

    private static ColumnExpression? GetMatchingColumn(SqlExpression predicate, ColumnExpression selected)
    {
        SqlBinaryExpression? equality = predicate is
            SqlBinaryExpression { OperatorType: ExpressionType.OrElse, Left: SqlBinaryExpression first }
                ? first
                : predicate as SqlBinaryExpression;

        if (equality is not { OperatorType: ExpressionType.Equal, Left: ColumnExpression left, Right: ColumnExpression right })
        {
            return null;
        }

        ColumnExpression? outer = SameColumn(left, selected) ? right : SameColumn(right, selected) ? left : null;
        if (outer == null || ReferenceEquals(predicate, equality))
        {
            return outer;
        }

        return predicate is SqlBinaryExpression
            {
                Right: SqlBinaryExpression { OperatorType: ExpressionType.AndAlso, Left: var firstNull, Right: var secondNull }
            }
            && ((IsNull(firstNull, selected) && IsNull(secondNull, outer)) || (IsNull(firstNull, outer) && IsNull(secondNull, selected)))
                ? outer
                : null;

        static bool SameColumn(ColumnExpression first, ColumnExpression second)
            => first.Name == second.Name && first.TableAlias == second.TableAlias;

        static bool IsNull(SqlExpression expression, ColumnExpression column)
            => expression is SqlUnaryExpression { OperatorType: ExpressionType.Equal, Operand: ColumnExpression operand }
                && SameColumn(operand, column);
    }

    protected override Expression VisitDelete(DeleteExpression deleteExpression)
    {
        SelectExpression select = deleteExpression.SelectExpression;
        if (select.Tables.Count != 1
            || select.Offset != null
            || select.Limit != null
            || select.GroupBy.Count != 0
            || select.Having != null)
        {
            return base.VisitDelete(deleteExpression);
        }

        TableExpression table = deleteExpression.Table;
        Sql.Append("ALTER TABLE ")
            .Append(Dependencies.SqlGenerationHelper.DelimitIdentifier(table.Name, table.Schema))
            .Append(" DELETE WHERE ");

        if (select.Predicate != null)
        {
            _deleteAlias = table.Alias;
            try
            {
                Visit(select.Predicate);
            }
            finally
            {
                _deleteAlias = null;
            }
        }
        else
        {
            Sql.Append("1");
        }

        Sql.Append(" SETTINGS mutations_sync = 1");
        return deleteExpression;
    }

    protected override Expression VisitColumn(ColumnExpression columnExpression)
    {
        if (_deleteAlias != null && columnExpression.TableAlias == _deleteAlias)
        {
            Sql.Append(Dependencies.SqlGenerationHelper.DelimitIdentifier(columnExpression.Name));
            return columnExpression;
        }

        if (_projectedArrayJoin is { } projectedUnnest
            && columnExpression.TableAlias == projectedUnnest.Alias
            && columnExpression.Name != ClickHouseUnnestExpression.OrdinalityColumnName)
        {
            if (columnExpression.Name != projectedUnnest.ColumnName
                && projectedUnnest.Array.TypeMapping?.ElementTypeMapping is RelationalTypeMapping elementMapping)
            {
                var element = new ColumnExpression(
                    projectedUnnest.ColumnName, projectedUnnest.Alias, typeof(string), elementMapping, nullable: false);
                Visit(new JsonScalarExpression(
                    element, [new PathSegment(columnExpression.Name)], columnExpression.Type,
                    columnExpression.TypeMapping, columnExpression.IsNullable));
                return columnExpression;
            }

            if (_projectedOuterArrayJoin)
            {
                Sql.Append("tupleElement(");
            }
            DelimitIdentifier("__array_join_" + projectedUnnest.Alias);
            if (_projectedOuterArrayJoin)
            {
                Sql.Append(", 1)");
            }
            return columnExpression;
        }

        if (_projectedArrayJoin is not null
            && _selectScopes.SelectMany(scope => scope.Tables)
                .OfType<OuterApplyExpression>()
                .Select(apply => apply.Table)
                .OfType<ClickHouseUnnestExpression>()
                .FirstOrDefault(unnest => unnest.Alias == columnExpression.TableAlias) is { } nestedUnnest)
        {
            var alias = Dependencies.SqlGenerationHelper.DelimitIdentifier("__array_join_" + nestedUnnest.Alias);
            if (columnExpression.Name == ClickHouseUnnestExpression.OrdinalityColumnName)
            {
                Sql.Append("nullIf(toInt32(tupleElement(").Append(alias).Append(", 2)), 0)");
                return columnExpression;
            }

            Sql.Append("if(tupleElement(").Append(alias).Append(", 2) = 0, NULL, ");
            var previous = _projectedArrayJoin;
            var previousOuter = _projectedOuterArrayJoin;
            _projectedArrayJoin = nestedUnnest;
            _projectedOuterArrayJoin = true;
            try
            {
                VisitColumn(columnExpression);
            }
            finally
            {
                _projectedArrayJoin = previous;
                _projectedOuterArrayJoin = previousOuter;
            }
            Sql.Append(")");
            return columnExpression;
        }

        foreach (var scope in _selectScopes)
        {
            if (scope.Tables.Any(table => (table is JoinExpressionBase join ? join.Table : table).Alias == columnExpression.TableAlias))
            {
                if (GetProjectedOwnedSkipTakeArrayJoin(
                        scope, columnExpression.TableAlias, GetVisibleOuterAliases(scope)) is { } skippedJoin
                    && skippedJoin.Select.Alias == columnExpression.TableAlias
                    && skippedJoin.Select.Projection.FirstOrDefault(p => p.Alias == columnExpression.Name) is { } skippedProjection)
                {
                    var alias = Dependencies.SqlGenerationHelper.DelimitIdentifier("__array_join_" + skippedJoin.Unnest.Alias);
                    if (skippedProjection.Expression is ColumnExpression
                        {
                            TableAlias: var ordinalAlias,
                            Name: ClickHouseUnnestExpression.OrdinalityColumnName
                        } && ordinalAlias == skippedJoin.Unnest.Alias)
                    {
                        Sql.Append("nullIf(toInt32(tupleElement(").Append(alias).Append(", 2)), 0)");
                    }
                    else
                    {
                        Sql.Append("if(tupleElement(").Append(alias).Append(", 2) = 0, NULL, ");
                        var previous = _projectedArrayJoin;
                        var previousOuter = _projectedOuterArrayJoin;
                        _projectedArrayJoin = skippedJoin.Unnest;
                        _projectedOuterArrayJoin = true;
                        _selectScopes.Push(skippedJoin.Select);
                        try
                        {
                            Visit(skippedProjection.Expression);
                        }
                        finally
                        {
                            _selectScopes.Pop();
                            _projectedArrayJoin = previous;
                            _projectedOuterArrayJoin = previousOuter;
                        }
                        Sql.Append(")");
                    }
                    return columnExpression;
                }

                if (GetProjectedOwnedDistinctArrayJoin(scope, columnExpression.TableAlias) is { } ownedJoin
                    && ownedJoin.Select.Alias == columnExpression.TableAlias
                    && ownedJoin.Select.Projection.FirstOrDefault(p => p.Alias == columnExpression.Name) is { } ownedProjection)
                {
                    var alias = Dependencies.SqlGenerationHelper.DelimitIdentifier("__array_join_" + ownedJoin.Unnest.Alias);
                    if (ownedProjection.Expression is ColumnExpression { Name: ClickHouseUnnestExpression.OrdinalityColumnName })
                    {
                        Sql.Append("nullIf(toInt32(tupleElement(").Append(alias).Append(", 2)), 0)");
                    }
                    else
                    {
                        Sql.Append("if(tupleElement(").Append(alias).Append(", 2) = 0, NULL, ");
                        var previous = _projectedArrayJoin;
                        var previousOuter = _projectedOuterArrayJoin;
                        _projectedArrayJoin = ownedJoin.Unnest;
                        _projectedOuterArrayJoin = true;
                        try
                        {
                            Visit(ownedProjection.Expression);
                        }
                        finally
                        {
                            _projectedArrayJoin = previous;
                            _projectedOuterArrayJoin = previousOuter;
                        }
                        Sql.Append(")");
                    }
                    return columnExpression;
                }

                if (GetProjectedJsonArrayJoin(scope) is { } jsonJoin
                    && jsonJoin.Select.Alias == columnExpression.TableAlias
                    && jsonJoin.Select.Projection.FirstOrDefault(p => p.Alias == columnExpression.Name) is { } projection)
                {
                    var previous = _projectedArrayJoin;
                    _projectedArrayJoin = jsonJoin.Unnest;
                    try
                    {
                        Visit(projection.Expression);
                    }
                    finally
                    {
                        _projectedArrayJoin = previous;
                    }

                    return columnExpression;
                }

                if (GetSingletonUnionArrayJoin(scope) is { } unionJoin
                    && unionJoin.Union.Alias == columnExpression.TableAlias
                    && unionJoin.Union.Source1.Projection[0].Alias == columnExpression.Name)
                {
                    Sql.Append("tupleElement(");
                    DelimitIdentifier("__array_join_" + unionJoin.Union.Alias);
                    Sql.Append(", 1)");
                    return columnExpression;
                }

                if (GetArrayJoin(scope) is { } unnest && unnest.Alias == columnExpression.TableAlias)
                {
                    bool isOuter = scope.Tables[1] is OuterApplyExpression;
                    bool withOrdinality = isOuter || unnest.WithOrdinality && OrdinalityReferenceFinder.Contains(scope, unnest.Alias);
                    bool isOrdinal = columnExpression.Name == ClickHouseUnnestExpression.OrdinalityColumnName;
                    var alias = Dependencies.SqlGenerationHelper.DelimitIdentifier("__array_join_" + unnest.Alias);
                    if (isOuter)
                    {
                        // LEFT ARRAY JOIN uses ordinal zero for its synthetic empty-array row.
                        if (isOrdinal)
                        {
                            Sql.Append("nullIf(");
                        }
                        else
                        {
                            Sql.Append("if(tupleElement(").Append(alias).Append(", 2) = 0, NULL, ");
                        }
                    }

                    if (withOrdinality)
                    {
                        Sql.Append(isOrdinal ? "toInt32(tupleElement(" : "tupleElement(");
                    }

                    Sql.Append(alias);

                    if (withOrdinality)
                    {
                        Sql.Append(isOrdinal ? ", 2))" : ", 1)");
                    }

                    if (isOuter)
                    {
                        Sql.Append(isOrdinal ? ", 0)" : ")");
                    }

                    return columnExpression;
                }

                break;
            }
        }

        return base.VisitColumn(columnExpression);
    }

    protected override Expression VisitProjection(ProjectionExpression projectionExpression)
    {
        if (projectionExpression.Expression is ColumnExpression
            {
                IsNullable: true,
                TypeMapping: ClickHouseJsonTypeMapping { StoreType: "String" }
            } jsonColumn)
        {
            Sql.Append("nullIf(");
            Visit(jsonColumn);
            Sql.Append(", '')");

            string alias = projectionExpression.Alias.Length > 0 ? projectionExpression.Alias : jsonColumn.Name;
            Sql.Append(AliasSeparator).Append(Dependencies.SqlGenerationHelper.DelimitIdentifier(alias));

            return projectionExpression;
        }

        if (_aliasJoinedProjection
            && projectionExpression.Expression is ColumnExpression column
            && projectionExpression.Alias == column.Name)
        {
            // ClickHouse may export a qualified name for an unaliased column in a joined subquery.
            Visit(column);
            Sql.Append(AliasSeparator).Append(Dependencies.SqlGenerationHelper.DelimitIdentifier(projectionExpression.Alias));

            return projectionExpression;
        }

        if (projectionExpression.Expression is ColumnExpression projectedColumn
            && _selectScopes.TryPeek(out var scope)
            && GetProjectedJsonArrayJoin(scope) is { } join
            && join.Select.Alias == projectedColumn.TableAlias)
        {
            Visit(projectedColumn);
            Sql.Append(AliasSeparator).Append(Dependencies.SqlGenerationHelper.DelimitIdentifier(
                projectionExpression.Alias.Length > 0 ? projectionExpression.Alias : projectedColumn.Name));
            return projectionExpression;
        }

        return base.VisitProjection(projectionExpression);
    }

    protected override Expression VisitSqlBinary(SqlBinaryExpression sqlBinaryExpression)
    {
        if (sqlBinaryExpression.OperatorType is ExpressionType.Equal or ExpressionType.NotEqual
            && sqlBinaryExpression.Left.TypeMapping is ClickHouseVariantTypeMapping
            && sqlBinaryExpression.Right.TypeMapping is ClickHouseVariantTypeMapping)
        {
            // Compare the tagged values as array elements. Direct Variant equality on newer
            // servers tries to compare unrelated alternatives (e.g. Int32 and String).
            Sql.Append("[");
           
            Visit(sqlBinaryExpression.Left);
            Sql.Append(sqlBinaryExpression.OperatorType == ExpressionType.Equal ? "] = [" : "] != [");
            
            Visit(sqlBinaryExpression.Right);
            Sql.Append("]");
            
            return sqlBinaryExpression;
        }

        return base.VisitSqlBinary(sqlBinaryExpression);
    }

    protected override Expression VisitSqlUnary(SqlUnaryExpression sqlUnaryExpression)
    {
        if (sqlUnaryExpression.OperatorType == ExpressionType.Convert && sqlUnaryExpression.TypeMapping is ClickHouseVariantTypeMapping variant)
        {
            if (sqlUnaryExpression.Operand is SqlConstantExpression constant)
            {
                Sql.Append(variant.GenerateSqlLiteral(constant.Value));
               
                return sqlUnaryExpression;
            }

            if (sqlUnaryExpression.Operand.Type == typeof(string))
            {
                Sql.Append("CAST(CAST(");
                
                Visit(sqlUnaryExpression.Operand);
                
                Sql.Append(" AS Variant(String)) AS ").Append(variant.StoreType).Append(")");
                
                return sqlUnaryExpression;
            }
        }

        if (sqlUnaryExpression.OperatorType == ExpressionType.Convert
            && sqlUnaryExpression.Operand.Type == typeof(char)
            && sqlUnaryExpression.TypeMapping is { } mapping
            && (mapping.StoreType.StartsWith("Int", StringComparison.OrdinalIgnoreCase)
                || mapping.StoreType.StartsWith("UInt", StringComparison.OrdinalIgnoreCase)))
        {
            Sql.Append("CAST(reinterpretAsUInt16(convertCharset(");
            Visit(sqlUnaryExpression.Operand);
            Sql.Append(", 'UTF-8', 'UTF-16LE')) AS ").Append(mapping.StoreType).Append(")");

            return sqlUnaryExpression;
        }

        return base.VisitSqlUnary(sqlUnaryExpression);
    }

    protected override void GenerateValues(ValuesExpression valuesExpression)
    {
        if (valuesExpression.RowValues is not { Count: > 0 } rows)
        {
            base.GenerateValues(valuesExpression);
            return;
        }

        for (int row = 0; row < rows.Count; row++)
        {
            Sql.Append(row == 0 ? "SELECT " : " UNION ALL SELECT ");
            IReadOnlyList<SqlExpression> values = rows[row].Values;

            for (int column = 0; column < values.Count; column++)
            {
                if (column != 0)
                {
                    Sql.Append(", ");
                }

                Visit(values[column]);

                if (row == 0)
                {
                    Sql.Append(AliasSeparator);
                    Sql.Append(Dependencies.SqlGenerationHelper.DelimitIdentifier(valuesExpression.ColumnNames[column]));
                }
            }
        }
    }

    protected override Expression VisitCrossApply(CrossApplyExpression crossApplyExpression)
    {
        if (_selectScopes.TryPeek(out var jsonScope)
            && GetProjectedJsonArrayJoin(jsonScope) is { } jsonJoin
            && ReferenceEquals(crossApplyExpression.Table, jsonJoin.Select))
        {
            GenerateArrayJoin(jsonJoin.Unnest, withOrdinality: false, isOuter: false);
            return crossApplyExpression;
        }

        if (_selectScopes.TryPeek(out var scope)
            && GetArrayJoin(scope) is { } unnest
            && ReferenceEquals(crossApplyExpression.Table, unnest))
        {
            GenerateArrayJoin(unnest, unnest.WithOrdinality && OrdinalityReferenceFinder.Contains(scope, unnest.Alias), isOuter: false);
            return crossApplyExpression;
        }

        if (TableReferenceVisitor.IsCorrelated(crossApplyExpression.Table))
        {
            return base.VisitCrossApply(crossApplyExpression);
        }

        Sql.Append("CROSS JOIN ");
        Visit(crossApplyExpression.Table);

        return crossApplyExpression;
    }

    private static ClickHouseUnnestExpression? GetArrayJoin(SelectExpression select)
        => select.Tables is [_, JoinExpressionBase join]
            && join is CrossApplyExpression or OuterApplyExpression
            && join.Table is ClickHouseUnnestExpression unnest
            && TableReferenceVisitor.IsCorrelated(unnest)
                ? unnest
                : null;

    private static (SelectExpression Select, ClickHouseUnnestExpression Unnest)? GetProjectedJsonArrayJoin(SelectExpression select)
    {
        // Inline only a pure JSON projection; filtering or ordering the inner query cannot be moved across ARRAY JOIN.
        if (select.Tables is not
            [
                TableExpressionBase outer,
                CrossApplyExpression
                {
                    Table: SelectExpression
                    {
                        Tables: [ClickHouseUnnestExpression
                        {
                            Array: SqlFunctionExpression
                            {
                                Name: "JSONExtractArrayRaw",
                                Arguments: [_, ..]
                            } array
                        } unnest],
                        Predicate: null,
                        GroupBy: [],
                        Having: null,
                        IsDistinct: false,
                        Orderings: [],
                        Limit: null,
                        Offset: null
                    } inner
                }
            ]
            || outer.Alias == unnest.Alias
            || outer.Alias == "__array_join_" + unnest.Alias
            || array.Arguments is not ([_] or [_, SqlConstantExpression { Value: string }])
            || !IsJsonArraySource(array.Arguments[0], outer.Alias)
            || inner.Projection.Any(p => !IsJsonArrayProjection(p.Expression, unnest)))
        {
            return null;
        }

        return (inner, unnest);

        static bool IsJsonArraySource(SqlExpression expression, string? outerAlias)
            => expression switch
            {
                ColumnExpression column
                    => column.TableAlias == outerAlias
                        && (!column.IsNullable || column.TypeMapping?.StoreType == "String"),
                SqlFunctionExpression
                {
                    Name: "toJSONString",
                    Arguments: [ColumnExpression { IsNullable: false, TypeMapping.StoreType: "Json" } column]
                } => column.TableAlias == outerAlias,
                _ => false
            };

        static bool IsJsonArrayProjection(SqlExpression expression, ClickHouseUnnestExpression unnest)
            => expression switch
            {
                JsonScalarExpression { Json: ColumnExpression column } json
                    => IsElement(column, unnest) && json.Path.All(p => p.PropertyName is not null),
                SqlFunctionExpression
                {
                    Name: "JSONExtractRaw",
                    Arguments: [ColumnExpression column, SqlConstantExpression { Value: string }]
                } => IsElement(column, unnest),
                _ => false
            };

        static bool IsElement(ColumnExpression column, ClickHouseUnnestExpression unnest)
            => column.TableAlias == unnest.Alias && column.Name == unnest.ColumnName;
    }

    private static HashSet<string> GetPrecedingTableAliases(SelectExpression select, TableExpressionBase currentTable)
        => select.Tables.TakeWhile(table => !ReferenceEquals(table, currentTable))
            .Select(table => (table is JoinExpressionBase join ? join.Table : table).Alias)
            .Where(alias => alias is not null)
            .Select(alias => alias!)
            .ToHashSet(StringComparer.Ordinal);

    private HashSet<string> GetVisibleOuterAliases(SelectExpression scope)
    {
        var aliases = new HashSet<string>(StringComparer.Ordinal);
        var foundScope = false;
        foreach (var activeScope in _selectScopes)
        {
            if (!foundScope)
            {
                foundScope = ReferenceEquals(activeScope, scope);
                continue;
            }

            foreach (var table in activeScope.Tables)
            {
                var alias = table is JoinExpressionBase join ? join.Table.Alias : table.Alias;
                if (alias is not null)
                {
                    aliases.Add(alias);
                }
            }
        }

        return aliases;
    }

    private static ClickHouseLambdaExpression? CreateJsonArrayFilterLambda(
        SqlExpression predicate,
        ClickHouseUnnestExpression unnest)
    {
        if (unnest.Array.TypeMapping?.ElementTypeMapping is not RelationalTypeMapping { ClrType: var elementType } elementMapping
            || elementType != typeof(string))
        {
            return null;
        }

        var item = new ClickHouseLambdaParameterExpression(
            unnest.Alias + "_filter", elementType, elementMapping, nullable: false);
        var replacer = new JsonArrayPredicateReplacingVisitor(unnest, item);
        var body = (SqlExpression)replacer.Visit(predicate)!;
        return replacer.IsSupported && replacer.FoundElement
            ? new ClickHouseLambdaExpression([item], body)
            : null;
    }

    private sealed class JsonArrayPredicateReplacingVisitor : ExpressionVisitor
    {
        private readonly ClickHouseUnnestExpression _unnest;
        private readonly ClickHouseLambdaParameterExpression _item;

        public JsonArrayPredicateReplacingVisitor(
            ClickHouseUnnestExpression unnest,
            ClickHouseLambdaParameterExpression item)
        {
            _unnest = unnest;
            _item = item;
        }

        public bool IsSupported { get; private set; } = true;
        public bool FoundElement { get; private set; }

        protected override Expression VisitExtension(Expression node)
        {
            if (node is not ColumnExpression column)
            {
                return base.VisitExtension(node);
            }

            if (column.TableAlias != _unnest.Alias
                || column.Name == ClickHouseUnnestExpression.OrdinalityColumnName)
            {
                IsSupported = false;
                return column;
            }

            FoundElement = true;
            return column.Name == _unnest.ColumnName
                ? _item
                : new JsonScalarExpression(
                    _item, [new PathSegment(column.Name)], column.Type, column.TypeMapping, column.IsNullable);
        }
    }

    private static bool IsOuterArrayProjection(
        SqlExpression expression,
        ClickHouseUnnestExpression unnest,
        HashSet<string> outerAliases)
    {
        var finder = new OuterArrayProjectionReferenceFinder(unnest.Alias, outerAliases);
        finder.Visit(expression);
        return finder.IsSupported;
    }

    private sealed class OuterArrayProjectionReferenceFinder : ExpressionVisitor
    {
        private readonly string _unnestAlias;
        private readonly HashSet<string> _outerAliases;

        public OuterArrayProjectionReferenceFinder(string unnestAlias, HashSet<string> outerAliases)
        {
            _unnestAlias = unnestAlias;
            _outerAliases = outerAliases;
        }

        public bool IsSupported { get; private set; } = true;

        protected override Expression VisitExtension(Expression node)
        {
            if (node is ColumnExpression column
                && (column.TableAlias == _unnestAlias
                    || column.TableAlias is not { } alias
                    || !_outerAliases.Contains(alias)))
            {
                IsSupported = false;
                return column;
            }

            return IsSupported ? base.VisitExtension(node) : node;
        }
    }

    private sealed class SqlColumnAliasFinder : ExpressionVisitor
    {
        private readonly HashSet<string> _aliases = new(StringComparer.Ordinal);

        public static HashSet<string> Find(SqlExpression expression)
        {
            var finder = new SqlColumnAliasFinder();
            finder.Visit(expression);
            return finder._aliases;
        }

        protected override Expression VisitExtension(Expression node)
        {
            if (node is ColumnExpression { TableAlias: { } alias })
            {
                _aliases.Add(alias);
            }

            return base.VisitExtension(node);
        }
    }

    private static (SelectExpression Select, ClickHouseUnnestExpression Unnest)? GetProjectedOwnedDistinctArrayJoin(
        SelectExpression select,
        string? selectAlias = null)
    {
        if (select.Tables.Count < 2)
        {
            return null;
        }

        foreach (var apply in select.Tables.OfType<OuterApplyExpression>())
        {
            var outerAliases = GetPrecedingTableAliases(select, apply);
            if (apply.Table is not SelectExpression
                {
                    Alias: not null,
                    Tables:
                    [
                        ClickHouseUnnestExpression
                        {
                            WithOrdinality: true,
                            Array: SqlFunctionExpression
                            {
                                Name: "arrayFilter",
                                Arguments:
                                [
                                    ClickHouseLambdaExpression,
                                    SqlFunctionExpression
                                    {
                                        Name: "JSONExtractArrayRaw",
                                        Arguments:
                                        [
                                            SqlFunctionExpression
                                            {
                                                Name: "COALESCE",
                                                Arguments: [var jsonSource, SqlConstantExpression { Value: "[]" }]
                                            },
                                            ..
                                        ]
                                    } array,
                                    SqlFunctionExpression
                                    {
                                        Name: "arrayEnumerateUniq",
                                        Arguments: [SqlFunctionExpression { Name: "arrayMap", Arguments: [ClickHouseLambdaExpression, var mappedArray] }]
                                    }
                                ]
                            }
                        } unnest
                    ],
                    Predicate: null,
                    GroupBy: [],
                    Having: null,
                    IsDistinct: false,
                    Orderings: [],
                    Limit: null,
                    Offset: null
                } inner
                || selectAlias is not null && inner.Alias != selectAlias
                || !IsJsonSource(jsonSource, outerAliases)
                || outerAliases.Contains(unnest.Alias)
                || outerAliases.Contains("__array_join_" + unnest.Alias)
                || array.Arguments.Skip(1).Any(argument => argument is not SqlConstantExpression)
                || !array.Equals(mappedArray)
                || inner.Projection.Any(p => !IsProjection(p.Expression, unnest)))
            {
                continue;
            }

            return (inner, unnest);
        }

        return null;

        static bool IsJsonSource(SqlExpression expression, HashSet<string> outerAliases)
            => expression switch
            {
                ColumnExpression column
                    => column.TableAlias is { } alias && outerAliases.Contains(alias)
                        && column.TypeMapping?.StoreType is "String" or "Json",
                SqlFunctionExpression
                {
                    Name: "toJSONString",
                    Arguments: [ColumnExpression { TypeMapping.StoreType: "Json" } column]
                } => column.TableAlias is { } alias && outerAliases.Contains(alias),
                SqlFunctionExpression function => function.Arguments.Any(argument => IsJsonSource(argument, outerAliases)),
                _ => false
            };

        static bool IsProjection(SqlExpression expression, ClickHouseUnnestExpression unnest)
            => expression switch
            {
                JsonScalarExpression { Json: ColumnExpression column } json
                    => IsElement(column, unnest) && json.Path.All(p => p.PropertyName is not null),
                SqlFunctionExpression { Name: "JSONExtractRaw", Arguments: [ColumnExpression column, SqlConstantExpression { Value: string }] }
                    => IsElement(column, unnest),
                ColumnExpression column => column.TableAlias == unnest.Alias && column.Name == ClickHouseUnnestExpression.OrdinalityColumnName,
                _ => false
            };

        static bool IsElement(ColumnExpression column, ClickHouseUnnestExpression unnest)
            => column.TableAlias == unnest.Alias && column.Name == unnest.ColumnName;
    }

    private static (SelectExpression Select, ClickHouseUnnestExpression Unnest)? GetProjectedOwnedSkipTakeArrayJoin(
        SelectExpression select,
        string? selectAlias = null,
        HashSet<string>? inheritedAliases = null)
    {
        if (select.Tables.Count < 2)
        {
            return null;
        }

        foreach (var apply in select.Tables.OfType<OuterApplyExpression>())
        {
            var outerAliases = GetPrecedingTableAliases(select, apply);
            if (inheritedAliases is not null)
            {
                outerAliases.UnionWith(inheritedAliases);
            }
            if (apply.Table is not SelectExpression
                {
                    Alias: not null,
                    Tables: [ClickHouseUnnestExpression { WithOrdinality: true } unnest, ..],
                    Predicate: var predicate,
                    GroupBy: [],
                    Having: null,
                    IsDistinct: false,
                    Orderings: _,
                    Limit: null,
                    Offset: null
                } inner)
            {
                continue;
            }

            if (selectAlias is not null && inner.Alias != selectAlias
                || predicate is not null && CreateJsonArrayFilterLambda(predicate, unnest) is null
                || outerAliases.Contains(unnest.Alias)
                || outerAliases.Contains("__array_join_" + unnest.Alias)
                || !HasSupportedProjectedArrayJoin(inner, unnest, outerAliases))
            {
                continue;
            }

            return (inner, unnest);
        }

        return null;

        bool HasSupportedProjectedArrayJoin(
            SelectExpression inner,
            ClickHouseUnnestExpression unnest,
            HashSet<string> outerAliases)
        {
            if (!HasSupportedOrdering(inner, unnest.Alias)
                || !ContainsJsonArraySource(unnest.Array, outerAliases)
                || GetProjectedOwnedArrayJoins(inner, outerAliases) is not { Count: > 0 } arrayJoins
                || arrayJoins[0].Unnest.Alias != unnest.Alias)
            {
                return false;
            }

            var projectionAliases = new HashSet<string>(outerAliases, StringComparer.Ordinal);
            foreach (var table in inner.Tables)
            {
                var alias = table is JoinExpressionBase join ? join.Table.Alias : table.Alias;
                if (alias is not null)
                {
                    projectionAliases.Add(alias);
                }
            }

            return inner.Projection.All(projection => IsProjection(projection.Expression, unnest)
                || IsOuterArrayProjection(projection.Expression, unnest, projectionAliases));
        }

        static bool HasSupportedOrdering(SelectExpression inner, string unnestAlias)
            => inner.Orderings.Count == 0
                || inner.Orderings.Count == 1
                    && inner.Orderings[0] is
                    {
                        IsAscending: true,
                        Expression: ColumnExpression
                        {
                            TableAlias: var ordinalAlias,
                            Name: ClickHouseUnnestExpression.OrdinalityColumnName
                        }
                    }
                    && ordinalAlias == unnestAlias;

        static bool ContainsJsonArraySource(SqlExpression expression, HashSet<string> outerAliases)
            => expression switch
            {
                SqlFunctionExpression { Name: "JSONExtractArrayRaw", Arguments: [var source, ..] }
                    => ReferencesOuterColumn(source, outerAliases),
                SqlFunctionExpression function => function.Arguments.Any(argument => ContainsJsonArraySource(argument, outerAliases)),
                _ => false
            };

        static bool ReferencesOuterColumn(SqlExpression expression, HashSet<string> outerAliases)
            => expression switch
            {
                ColumnExpression column => column.TableAlias is { } alias && outerAliases.Contains(alias),
                SqlFunctionExpression function => function.Arguments.Any(argument => ReferencesOuterColumn(argument, outerAliases)),
                _ => false
            };

        static bool IsProjection(SqlExpression expression, ClickHouseUnnestExpression unnest)
            => expression switch
            {
                JsonScalarExpression { Json: ColumnExpression column } json
                    => column.TableAlias == unnest.Alias && json.Path.All(path => path.PropertyName is not null),
                SqlFunctionExpression { Name: "JSONExtractRaw", Arguments: [ColumnExpression column, SqlConstantExpression { Value: string }] }
                    => IsElement(column, unnest),
                ColumnExpression column => column.TableAlias == unnest.Alias,
                _ => false
            };

        static bool IsElement(ColumnExpression column, ClickHouseUnnestExpression unnest)
            => column.TableAlias == unnest.Alias && column.Name == unnest.ColumnName;
    }

    private static List<(ClickHouseUnnestExpression Unnest, ClickHouseLambdaExpression? Filter)>?
        GetProjectedOwnedArrayJoins(SelectExpression select, HashSet<string>? inheritedAliases = null)
    {
        var arrayJoins = new List<(ClickHouseUnnestExpression Unnest, ClickHouseLambdaExpression? Filter)>();
        foreach (var table in select.Tables)
        {
            if (table is ClickHouseUnnestExpression { WithOrdinality: true } unnest)
            {
                arrayJoins.Add((unnest, null));
            }
            else if (table is OuterApplyExpression { Table: ClickHouseUnnestExpression { WithOrdinality: true } childUnnest })
            {
                arrayJoins.Add((childUnnest, null));
            }
            else if (table is OuterApplyExpression { Table: SelectExpression nestedSelect } apply
                && nestedSelect.Alias is { } nestedAlias
                && GetProjectedOwnedSkipTakeArrayJoin(select, nestedAlias, inheritedAliases) is { } nestedJoin
                && ReferenceEquals(apply.Table, nestedJoin.Select)
                && GetProjectedOwnedArrayJoins(
                    nestedJoin.Select,
                    GetPrecedingTableAliases(select, apply).Concat(inheritedAliases ?? []).ToHashSet(StringComparer.Ordinal)) is { } nestedArrayJoins)
            {
                var filter = nestedJoin.Select.Predicate is { } predicate
                    ? CreateJsonArrayFilterLambda(predicate, nestedJoin.Unnest)
                    : null;
                if (nestedJoin.Select.Predicate is not null && filter is null)
                {
                    return null;
                }

                foreach (var (nestedUnnest, nestedFilter) in nestedArrayJoins)
                {
                    arrayJoins.Add((nestedUnnest,
                        nestedUnnest.Alias == nestedJoin.Unnest.Alias ? filter : nestedFilter));
                }
            }
            else
            {
                return null;
            }
        }

        return arrayJoins.Count == 0 ? null : arrayJoins;
    }

    private static (UnionExpression Union, ColumnExpression Singleton)? GetSingletonUnionArrayJoin(SelectExpression select)
    {
        if (select.Tables is not
            [
                TableExpressionBase outer,
                OuterApplyExpression
                {
                    Table: UnionExpression
                    {
                        IsDistinct: true,
                        Source1:
                        {
                            Tables: [ValuesExpression { ColumnNames: [var valueName], RowValues: [{ Values: [ColumnExpression singleton] }] } values],
                            Projection: [{ Expression: ColumnExpression projected } leftProjection],
                            Predicate: null,
                            GroupBy: [],
                            Having: null,
                            IsDistinct: false,
                            Orderings: [],
                            Limit: null,
                            Offset: null
                        },
                        Source2: { Alias: null, Projection: [var rightProjection] } right
                    } union
                }
            ]
            || outer.Alias != singleton.TableAlias
            || outer.Alias == "__array_join_" + union.Alias
            || projected.TableAlias != values.Alias
            || projected.Name != valueName
            || string.IsNullOrEmpty(leftProjection.Alias)
            || string.IsNullOrEmpty(rightProjection.Alias)
            || singleton.Type != rightProjection.Expression.Type
            || singleton.TypeMapping?.StoreType != rightProjection.Expression.TypeMapping?.StoreType
            || TableReferenceVisitor.IsCorrelated(right))
        {
            return null;
        }

        return (union, singleton);
    }

    private void GenerateArrayJoin(
        ClickHouseUnnestExpression unnest,
        bool withOrdinality,
        bool isOuter,
        ClickHouseLambdaExpression? filter = null)
    {
        Sql.Append(isOuter ? "LEFT ARRAY JOIN " : "ARRAY JOIN ");
        if (withOrdinality)
        {
            Sql.Append("arrayZip(");
        }

        GenerateArrayJoinInput(unnest.Array, filter);
        if (withOrdinality)
        {
            Sql.Append(", arrayEnumerate(");
            GenerateArrayJoinInput(unnest.Array, filter);
            Sql.Append("))");
        }

        Sql.Append(AliasSeparator).Append(Dependencies.SqlGenerationHelper.DelimitIdentifier("__array_join_" + unnest.Alias));
    }

    private void GenerateArrayJoinInput(SqlExpression array, ClickHouseLambdaExpression? filter = null)
    {
        if (filter is not null)
        {
            Sql.Append("arrayFilter(");
            Visit(filter);
            Sql.Append(", ");
            GenerateArrayJoinInput(array);
            Sql.Append(")");
            return;
        }

        if (array is not SqlFunctionExpression
            {
                Name: "JSONExtractArrayRaw",
                Arguments: [ColumnExpression { IsNullable: true, TypeMapping.StoreType: "String" } json, ..]
            } extract)
        {
            Visit(array);
            return;
        }

        // ClickHouse cannot represent Nullable(Array(String)); a missing JSON document has no elements.
        Sql.Append("JSONExtractArrayRaw(ifNull(");
        Visit(json);
        Sql.Append(", '')");
        foreach (var argument in extract.Arguments.Skip(1))
        {
            Sql.Append(", ");
            Visit(argument);
        }

        Sql.Append(")");
    }

    protected override Expression VisitOuterApply(OuterApplyExpression outerApplyExpression)
    {
        if (_selectScopes.TryPeek(out var skippedScope)
            && GetProjectedOwnedSkipTakeArrayJoin(
                skippedScope, outerApplyExpression.Table.Alias, GetVisibleOuterAliases(skippedScope)) is { } skippedJoin
            && ReferenceEquals(outerApplyExpression.Table, skippedJoin.Select))
        {
            var inheritedAliases = GetVisibleOuterAliases(skippedScope);
            inheritedAliases.UnionWith(GetPrecedingTableAliases(skippedScope, outerApplyExpression));
            if (GetProjectedOwnedArrayJoins(skippedJoin.Select, inheritedAliases) is not { } arrayJoins)
            {
                return base.VisitOuterApply(outerApplyExpression);
            }

            for (var i = 0; i < arrayJoins.Count; i++)
            {
                var (arrayUnnest, filter) = arrayJoins[i];
                var sourceAliases = SqlColumnAliasFinder.Find(arrayUnnest.Array);
                ClickHouseUnnestExpression? parentUnnest = null;
                for (var previousIndex = i - 1; previousIndex >= 0; previousIndex--)
                {
                    if (sourceAliases.Contains(arrayJoins[previousIndex].Unnest.Alias))
                    {
                        parentUnnest = arrayJoins[previousIndex].Unnest;
                        break;
                    }
                }

                var previousProjection = _projectedArrayJoin;
                var previousOuterProjection = _projectedOuterArrayJoin;
                if (parentUnnest is not null)
                {
                    _projectedArrayJoin = parentUnnest;
                    _projectedOuterArrayJoin = true;
                }

                try
                {
                    GenerateArrayJoin(arrayUnnest, withOrdinality: true, isOuter: true, filter: filter);
                    Sql.Append(" ");
                }
                finally
                {
                    _projectedArrayJoin = previousProjection;
                    _projectedOuterArrayJoin = previousOuterProjection;
                }
            }

            return outerApplyExpression;
        }

        if (_selectScopes.TryPeek(out var ownedScope)
            && GetProjectedOwnedDistinctArrayJoin(ownedScope, outerApplyExpression.Table.Alias) is { } ownedJoin
            && ReferenceEquals(outerApplyExpression.Table, ownedJoin.Select))
        {
            GenerateArrayJoin(ownedJoin.Unnest, withOrdinality: true, isOuter: true);
            return outerApplyExpression;
        }

        if (_selectScopes.TryPeek(out var projectedScope)
            && GetCorrelatedDistinctProjectionJoin(projectedScope, outerApplyExpression) is { } distinctJoin)
        {
            _hasOuterJoin = true;
            Sql.Append("LEFT JOIN ");
            Visit(distinctJoin.Select);
            Sql.Append(" ON ");
            Visit(distinctJoin.OuterKey);
            Sql.Append(" = ");
            DelimitIdentifier(distinctJoin.Select.Alias!);
            Sql.Append(".");
            DelimitIdentifier(distinctJoin.ProjectedKey);
            return outerApplyExpression;
        }

        if (_selectScopes.TryPeek(out var unionScope)
            && GetSingletonUnionArrayJoin(unionScope) is { } unionJoin
            && ReferenceEquals(outerApplyExpression.Table, unionJoin.Union))
        {
            // Wrapping values in tuples keeps NULLs through groupArray and arrayDistinct.
            Sql.Append("ARRAY JOIN arrayDistinct(arrayConcat([tuple(");
            Visit(unionJoin.Singleton);
            Sql.Append(")], (SELECT groupArray(tuple(");
            DelimitIdentifier("__union_value");
            Sql.Append(".");
            DelimitIdentifier(unionJoin.Union.Source2.Projection[0].Alias);
            Sql.Append(")) FROM (");
            Visit(unionJoin.Union.Source2);
            Sql.Append(") AS ");
            DelimitIdentifier("__union_value");
            Sql.Append("))) AS ");
            DelimitIdentifier("__array_join_" + unionJoin.Union.Alias);
            return outerApplyExpression;
        }

        static (SelectExpression Select, ColumnExpression OuterKey, string ProjectedKey)?
            GetCorrelatedDistinctProjectionJoin(SelectExpression scope, OuterApplyExpression apply)
        {
            if (apply.Table is not SelectExpression
                {
                    Alias: not null,
                    Tables: [SelectExpression
                    {
                        Tables: [TableExpression table, ..],
                        IsDistinct: true,
                        Predicate: SqlBinaryExpression
                        {
                            OperatorType: ExpressionType.Equal,
                            Left: ColumnExpression left,
                            Right: ColumnExpression right
                        },
                        GroupBy: [],
                        Having: null,
                        Limit: null,
                        Offset: null
                    } inner, ..],
                    Predicate: null,
                    GroupBy: [],
                    Having: null,
                    IsDistinct: false,
                    Limit: null,
                    Offset: null
                } projected)
            {
                return null;
            }

            var (innerKey, outerKey) = left.TableAlias == table.Alias && right.TableAlias != table.Alias
                ? (left, right)
                : right.TableAlias == table.Alias && left.TableAlias != table.Alias
                    ? (right, left)
                    : (null, null);
            if (innerKey is null || outerKey is null
                || !scope.Tables.TakeWhile(t => !ReferenceEquals(t, apply))
                    .Any(t => (t is JoinExpressionBase join ? join.Table : t).Alias == outerKey.TableAlias)
                || inner.Projection.FirstOrDefault(p => p.Expression is ColumnExpression column
                    && column.TableAlias == table.Alias && column.Name == innerKey.Name) is not { Alias: var innerKeyAlias }
                || projected.Projection.FirstOrDefault(p => p.Expression is ColumnExpression column
                    && column.TableAlias == inner.Alias && column.Name == innerKeyAlias) is not { Alias: var projectedKeyAlias }
                || string.IsNullOrEmpty(innerKeyAlias)
                || string.IsNullOrEmpty(projectedKeyAlias))
            {
                return null;
            }

            var uncorrelatedInner = inner.Update(
                inner.Tables, null, inner.GroupBy, inner.Having, inner.Projection, inner.Orderings, inner.Offset, inner.Limit);
            var tables = projected.Tables.ToArray();
            tables[0] = uncorrelatedInner;
            var uncorrelated = projected.Update(
                tables, projected.Predicate, projected.GroupBy, projected.Having, projected.Projection,
                projected.Orderings, projected.Offset, projected.Limit);

            return TableReferenceVisitor.IsCorrelated(uncorrelated) ? null : (uncorrelated, outerKey, projectedKeyAlias);
        }

        if (_selectScopes.TryPeek(out var scope)
            && GetArrayJoin(scope) is { } unnest
            && ReferenceEquals(outerApplyExpression.Table, unnest))
        {
            GenerateArrayJoin(unnest, withOrdinality: true, isOuter: true);
            return outerApplyExpression;
        }

        if (TableReferenceVisitor.IsCorrelated(outerApplyExpression.Table))
        {
            return base.VisitOuterApply(outerApplyExpression);
        }

        _hasOuterJoin = true;
        Sql.Append("LEFT JOIN ");
        Visit(outerApplyExpression.Table);
        Sql.Append(" ON 1 = 1");

        return outerApplyExpression;
    }

    protected override void GenerateLimitOffset(SelectExpression selectExpression)
    {
        switch (selectExpression)
        {
            case { Limit: not null, Offset: not null }:
                Sql.AppendLine().Append("LIMIT ");
                Visit(selectExpression.Limit);
                Sql.Append(" OFFSET ");
                Visit(selectExpression.Offset);
                break;

            case { Limit: not null }:
                Sql.AppendLine().Append("LIMIT ");
                Visit(selectExpression.Limit);
                break;

            case { Offset: not null }:
                Sql.AppendLine().Append($"LIMIT {uint.MaxValue} OFFSET ");
                Visit(selectExpression.Offset);
                break;
        }
    }

    protected override Expression VisitSqlParameter(SqlParameterExpression sqlParameterExpression)
    {
        var parameterNameInCommand = Dependencies.SqlGenerationHelper.GenerateParameterName(sqlParameterExpression.Name);

        if (Sql.Parameters
            .All(p => p.InvariantName != sqlParameterExpression.Name))
        {
            Sql.AddParameter(
                sqlParameterExpression.Name,
                parameterNameInCommand,
                sqlParameterExpression.TypeMapping!,
                sqlParameterExpression.IsNullable);
        }

        Sql.Append(Dependencies.SqlGenerationHelper.GenerateParameterName(sqlParameterExpression.Name, sqlParameterExpression.TypeMapping!.StoreType));
        return sqlParameterExpression;
    }

    protected virtual Expression VisitTrim(ClickHouseTrimExpression trimExpression)
    {
        Sql.Append("trim(")
            .Append(trimExpression.TrimMode switch
            {
                ClickHouseStringTrimMode.Both => "BOTH ",
                ClickHouseStringTrimMode.Leading => "LEADING ",
                ClickHouseStringTrimMode.Trailing => "TRAILING ",
                _ => throw new InvalidEnumArgumentException("Invalid trim mode", (int)trimExpression.TrimMode, typeof(ClickHouseStringTrimMode))
            });

        Visit(trimExpression.TrimCharacters);

        Sql.Append(" FROM ");
        Visit(trimExpression.InputString);
        Sql.Append(")");

        return trimExpression;
    }

    protected virtual Expression VisitRowValue(ClickHouseRowValueExpression rowValueExpression)
    {
        Sql.Append("(");

        var values = rowValueExpression.Values;
        var count = values.Count;

        for (var i = 0; i < count; i++)
        {
            Visit(values[i]);

            if (i < count - 1)
            {
                Sql.Append(", ");
            }
        }

        Sql.Append(")");

        return rowValueExpression;
    }

    private sealed class TableReferenceVisitor : ExpressionVisitor
    {
        private readonly Stack<HashSet<string>> _scopes = new();
        private bool _hasOuterReference;

        public static bool IsCorrelated(TableExpressionBase table)
        {
            TableReferenceVisitor visitor = new();
            visitor.Visit(table);

            return visitor._hasOuterReference;
        }

        public static bool UsesOnlyLocalColumns(SqlExpression expression, string tableAlias)
        {
            TableReferenceVisitor visitor = new();
            visitor._scopes.Push(new HashSet<string>(StringComparer.Ordinal) { tableAlias });
            visitor.Visit(expression);

            return !visitor._hasOuterReference;
        }

        protected override Expression VisitExtension(Expression node)
        {
            if (node is SelectExpression select)
            {
                HashSet<string> aliases = new(StringComparer.Ordinal);

                foreach (TableExpressionBase table in select.Tables)
                {
                    TableExpressionBase source = table is JoinExpressionBase join ? join.Table : table;

                    if (source.Alias is string alias)
                    {
                        aliases.Add(alias);
                    }
                }

                _scopes.Push(aliases);
                Expression result = base.VisitExtension(node);
                _scopes.Pop();

                return result;
            }

            if (node is ColumnExpression column)
            {
                _hasOuterReference |= !_scopes.Any(scope => scope.Contains(column.TableAlias));
            }

            return base.VisitExtension(node);
        }
    }
}
