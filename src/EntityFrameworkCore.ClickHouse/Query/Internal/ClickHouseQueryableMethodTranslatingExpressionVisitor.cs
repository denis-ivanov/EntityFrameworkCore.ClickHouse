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
using System.Runtime.CompilerServices;

namespace ClickHouse.EntityFrameworkCore.Query.Internal;

public class ClickHouseQueryableMethodTranslatingExpressionVisitor : RelationalQueryableMethodTranslatingExpressionVisitor
{
    internal const string JsonArrayOrdinal = "_ordinal";
    internal const string JsonArrayValue = "_json";
    private readonly RelationalSqlTranslatingExpressionVisitor _sqlTranslator;
    private bool _translatingDirectCount;
    private bool _translatingDistinctCount;
    private bool _translatingOwnedCollectionAnyWithCount;
    private (MemberInfo Key, MemberInfo Value)? _translatingOwnedGroupedSum;
    private (MemberInfo Property, ExpressionType Operator, int Value)? _translatingOwnedFilteredCount;
    private (MemberInfo Key, MemberInfo Value)? _translatingOwnedOrderedElement;
    private bool _translatingOwnedSkippedElement;
    private bool _translatingProjectedOwnedDistinct;
    private bool _translatingMultipleOwnedJsonCollectionProjections;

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
        _translatingOwnedCollectionAnyWithCount = parent._translatingOwnedCollectionAnyWithCount;
        _translatingOwnedSkippedElement = parent._translatingOwnedSkippedElement;
        _translatingProjectedOwnedDistinct = parent._translatingProjectedOwnedDistinct;
        _translatingMultipleOwnedJsonCollectionProjections = parent._translatingMultipleOwnedJsonCollectionProjections;
    }

    protected override QueryableMethodTranslatingExpressionVisitor CreateSubqueryVisitor()
        => new ClickHouseQueryableMethodTranslatingExpressionVisitor(this);

    protected override Expression VisitMethodCall(MethodCallExpression methodCallExpression)
    {
        if (TryTranslateArrayElementMethodCall(methodCallExpression) is { } arrayElement)
        {
            return arrayElement;
        }

        var source = methodCallExpression.Arguments.FirstOrDefault();
        if (source is MethodCallExpression { Method.DeclaringType: var declaringType, Method.Name: nameof(Queryable.AsQueryable) } asQueryable
            && declaringType == typeof(Queryable))
        {
            source = asQueryable.Arguments[0];
        }

        var distinctCount = methodCallExpression.Method.IsGenericMethod
            && methodCallExpression.Method.GetGenericMethodDefinition() == QueryableMethods.CountWithoutPredicate
            && source is MethodCallExpression distinct
            && distinct.Method.IsGenericMethod
            && distinct.Method.GetGenericMethodDefinition() == QueryableMethods.Distinct;
        if (distinctCount)
        {
            source = ((MethodCallExpression)source!).Arguments[0];
            if (source is MethodCallExpression { Method.DeclaringType: var queryableType, Method.Name: nameof(Queryable.AsQueryable) } queryable
                && queryableType == typeof(Queryable))
            {
                source = queryable.Arguments[0];
            }
        }

        // Owned JSON row expansion is restricted to supported aggregate translations.
        var directCount = methodCallExpression.Method.IsGenericMethod
            && methodCallExpression.Method.GetGenericMethodDefinition() == QueryableMethods.CountWithoutPredicate
            && (source is JsonQueryExpression or MemberExpression
                || source is MethodCallExpression { Method.DeclaringType: var type, Method.Name: nameof(EF.Property) }
                    && type == typeof(EF));
        var previous = _translatingDirectCount;
        var previousDistinct = _translatingDistinctCount;
        var previousOwnedCollectionAnyWithCount = _translatingOwnedCollectionAnyWithCount;
        var previousGroupedSum = _translatingOwnedGroupedSum;
        var previousFilteredCount = _translatingOwnedFilteredCount;
        var previousOrderedElement = _translatingOwnedOrderedElement;
        var previousSkippedElement = _translatingOwnedSkippedElement;
        var previousProjectedDistinct = _translatingProjectedOwnedDistinct;
        var previousMultipleOwnedJsonCollectionProjections = _translatingMultipleOwnedJsonCollectionProjections;
        var ownedSkippedElement = TryGetOwnedSkippedElement(methodCallExpression);
        _translatingOwnedCollectionAnyWithCount = previousOwnedCollectionAnyWithCount
            || IsOwnedCollectionAnyWithCount(methodCallExpression);
        _translatingDirectCount = previous || directCount;
        _translatingDistinctCount = previousDistinct || directCount && distinctCount;
        _translatingOwnedGroupedSum = TryGetOwnedGroupedSum(methodCallExpression) ?? previousGroupedSum;
        _translatingOwnedFilteredCount = TryGetOwnedFilteredCount(methodCallExpression) ?? previousFilteredCount;
        _translatingOwnedOrderedElement = TryGetOwnedOrderedElement(methodCallExpression) ?? previousOrderedElement;
        _translatingOwnedSkippedElement = ownedSkippedElement || previousSkippedElement;
        _translatingProjectedOwnedDistinct = previousProjectedDistinct
            || methodCallExpression.Method.IsGenericMethod
            && methodCallExpression.Method.GetGenericMethodDefinition() == QueryableMethods.Distinct
            && source is JsonQueryExpression { IsCollection: true, StructuralType: IEntityType };
        _translatingMultipleOwnedJsonCollectionProjections = previousMultipleOwnedJsonCollectionProjections
            || IsMultipleOwnedJsonCollectionProjection(methodCallExpression);
        try
        {
            return base.VisitMethodCall(methodCallExpression);
        }
        finally
        {
            _translatingDirectCount = previous;
            _translatingDistinctCount = previousDistinct;
            _translatingOwnedCollectionAnyWithCount = previousOwnedCollectionAnyWithCount;
            _translatingOwnedGroupedSum = previousGroupedSum;
            _translatingOwnedFilteredCount = previousFilteredCount;
            _translatingOwnedOrderedElement = previousOrderedElement;
            _translatingOwnedSkippedElement = previousSkippedElement;
            _translatingProjectedOwnedDistinct = previousProjectedDistinct;
            _translatingMultipleOwnedJsonCollectionProjections = previousMultipleOwnedJsonCollectionProjections;
        }
    }

    private bool IsMultipleOwnedJsonCollectionProjection(MethodCallExpression call)
    {
        if (call.Method.DeclaringType != typeof(Queryable)
            || call.Method.Name != nameof(Queryable.Select)
            || call.Arguments.Count != 2
            || call.Arguments[1] is not UnaryExpression { Operand: LambdaExpression selector })
        {
            return false;
        }

        var collectionNavigationNames = QueryCompilationContext.Model.GetEntityTypes()
            .SelectMany(entityType => entityType.GetNavigations())
            .Where(navigation => navigation.IsCollection
                && navigation.ForeignKey.IsOwnership
                && navigation.TargetEntityType.IsMappedToJson())
            .Select(navigation => navigation.Name)
            .ToHashSet(StringComparer.Ordinal);
        if (collectionNavigationNames.Count < 2)
        {
            return false;
        }

        var finder = new OwnedJsonCollectionProjectionFinder(collectionNavigationNames);
        finder.Visit(selector.Body);
        return finder.FoundCollectionCount > 1;
    }

    private sealed class OwnedJsonCollectionProjectionFinder : ExpressionVisitor
    {
        private readonly HashSet<string> _collectionNavigationNames;
        private readonly HashSet<string> _foundCollectionNames = new(StringComparer.Ordinal);

        public OwnedJsonCollectionProjectionFinder(HashSet<string> collectionNavigationNames)
            => _collectionNavigationNames = collectionNavigationNames;

        public int FoundCollectionCount => _foundCollectionNames.Count;

        protected override Expression VisitMember(MemberExpression node)
        {
            if (_collectionNavigationNames.Contains(node.Member.Name))
            {
                _foundCollectionNames.Add(node.Member.Name);
            }

            return base.VisitMember(node);
        }

        protected override Expression VisitMethodCall(MethodCallExpression node)
        {
            if (node.Method.DeclaringType == typeof(EF)
                && node.Method.Name == nameof(EF.Property)
                && node.Arguments[^1] is ConstantExpression { Value: string name }
                && _collectionNavigationNames.Contains(name))
            {
                _foundCollectionNames.Add(name);
            }

            return base.VisitMethodCall(node);
        }

        protected override Expression VisitExtension(Expression node)
            => node;
    }

    private Expression? TryTranslateArrayElementMethodCall(MethodCallExpression methodCallExpression)
    {
        if (methodCallExpression.Method.DeclaringType != typeof(Queryable)
            || methodCallExpression.Method.Name is not (
                nameof(Queryable.First) or nameof(Queryable.FirstOrDefault)
                or nameof(Queryable.Last) or nameof(Queryable.LastOrDefault))
            || methodCallExpression.Arguments.Count is < 1 or > 2)
        {
            return null;
        }

        var sourceExpression = methodCallExpression.Arguments[0];
        Expression? predicateExpression = null;
        if (methodCallExpression.Arguments.Count == 2)
        {
            predicateExpression = methodCallExpression.Arguments[1];
        }
        else if (sourceExpression is MethodCallExpression whereCall
                 && whereCall.Method.DeclaringType == typeof(Queryable)
                 && whereCall.Method.Name == nameof(Queryable.Where)
                 && whereCall.Arguments.Count == 2)
        {
            sourceExpression = whereCall.Arguments[0];
            predicateExpression = whereCall.Arguments[1];
        }

        var predicate = predicateExpression switch
        {
            LambdaExpression predicateLambda => predicateLambda,
            UnaryExpression { Operand: LambdaExpression quotedPredicateLambda } => quotedPredicateLambda,
            _ => null
        };
        if (predicate is null)
        {
            return null;
        }

        if (sourceExpression is MethodCallExpression
            { Method.DeclaringType: var declaringType, Method.Name: nameof(Queryable.AsQueryable) } asQueryable
            && declaringType == typeof(Queryable))
        {
            sourceExpression = asQueryable.Arguments[0];
        }

        if (_sqlTranslator.Translate(sourceExpression) is not { } array)
        {
            return null;
        }

        var source = TranslatePrimitiveCollection(
            array,
            null,
            ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager.GenerateTableAlias("array"));
        if (source is null)
        {
            return null;
        }

        var translatedArrayElement = TranslateArrayElement(
            source,
            predicate,
            methodCallExpression.Type,
            methodCallExpression.Method.Name is nameof(Queryable.FirstOrDefault) or nameof(Queryable.LastOrDefault),
            methodCallExpression.Method.Name is nameof(Queryable.Last) or nameof(Queryable.LastOrDefault));
        if (translatedArrayElement is null)
        {
            return null;
        }

        return translatedArrayElement;
    }

    private static (MemberInfo Key, MemberInfo Value)? TryGetOwnedOrderedElement(MethodCallExpression call)
    {
        if (call.Method.DeclaringType != typeof(Queryable)
            || call.Method.Name != nameof(Queryable.ElementAt)
            || call.Arguments is not
            [
                MethodCallExpression
                {
                    Method.DeclaringType: var selectType,
                    Method.Name: nameof(Queryable.Select),
                    Arguments:
                    [
                        MethodCallExpression
                        {
                            Method.DeclaringType: var orderType,
                            Method.Name: nameof(Queryable.OrderBy),
                            Arguments: [var collection, UnaryExpression { Operand: LambdaExpression { Body: MemberExpression key } keySelector }]
                        },
                        UnaryExpression { Operand: LambdaExpression { Body: MemberExpression value } valueSelector }
                    ]
                },
                ConstantExpression { Value: int }
            ]
            || selectType != typeof(Queryable)
            || orderType != typeof(Queryable)
            || key.Type != typeof(int)
            || value.Type != typeof(int)
            || key.Expression != keySelector.Parameters[0]
            || value.Expression != valueSelector.Parameters[0])
        {
            return null;
        }

        if (collection is MethodCallExpression { Method.DeclaringType: var type, Method.Name: nameof(Queryable.AsQueryable) } queryable
            && type == typeof(Queryable))
        {
            collection = queryable.Arguments[0];
        }

        return collection is JsonQueryExpression or MemberExpression
            || collection is MethodCallExpression { Method.DeclaringType: var declaringType, Method.Name: nameof(EF.Property) }
                && declaringType == typeof(EF)
            ? (key.Member, value.Member)
            : null;
    }

    private static bool TryGetOwnedSkippedElement(MethodCallExpression call)
    {
        var finder = new OwnedCollectionElementFinder();
        finder.Visit(call);
        if (finder.Found)
        {
            return true;
        }

        if (call.Method.DeclaringType != typeof(Queryable)
            || call.Method.Name != nameof(Queryable.ElementAt)
            || call.Arguments is not
            [
                MethodCallExpression
                {
                    Method.DeclaringType: var selectType,
                    Method.Name: nameof(Queryable.Select),
                    Arguments:
                    [
                        MethodCallExpression
                        {
                            Method.DeclaringType: var skipType,
                            Method.Name: nameof(Queryable.Skip),
                            Arguments: [var collection, _]
                        },
                        _
                    ]
                },
                _
            ]
            || selectType != typeof(Queryable)
            || skipType != typeof(Queryable))
        {
            return false;
        }

        if (collection is MethodCallExpression
            { Method.DeclaringType: var type, Method.Name: nameof(Queryable.AsQueryable) } queryable
            && type == typeof(Queryable))
        {
            collection = queryable.Arguments[0];
        }

        return collection is JsonQueryExpression or MemberExpression
            || collection is MethodCallExpression { Method.DeclaringType: var declaringType, Method.Name: nameof(EF.Property) }
                && declaringType == typeof(EF);
    }

    private sealed class OwnedCollectionElementFinder : ExpressionVisitor
    {
        public bool Found { get; private set; }

        protected override Expression VisitMethodCall(MethodCallExpression node)
        {
            if (node.Method.DeclaringType == typeof(Queryable)
                && node.Method.Name is nameof(Queryable.ElementAt) or nameof(Queryable.ElementAtOrDefault)
                && node.Arguments.Count == 2
                && IsOwnedCollectionSource(node.Arguments[0]))
            {
                Found = true;
                return node;
            }

            if ((node.Method.DeclaringType == typeof(Queryable) || node.Method.DeclaringType == typeof(Enumerable))
                && node.Method.Name is nameof(Queryable.Skip) or nameof(Queryable.Take)
                && node.Arguments.Count == 2
                && IsOwnedCollectionSource(node.Arguments[0]))
            {
                Found = true;
                return node;
            }

            return Found ? node : base.VisitMethodCall(node);
        }

        protected override Expression VisitExtension(Expression node)
            => node;
    }

    private static bool IsOwnedCollectionSource(Expression expression)
    {
        while (expression is MethodCallExpression methodCall
               && (methodCall.Method.DeclaringType == typeof(Queryable)
                   || methodCall.Method.DeclaringType == typeof(Enumerable))
               && methodCall.Method.Name is nameof(Queryable.AsQueryable) or nameof(Queryable.Where)
                   or nameof(Queryable.Select) or nameof(Queryable.OrderBy) or nameof(Queryable.OrderByDescending)
                   or nameof(Queryable.ThenBy) or nameof(Queryable.ThenByDescending)
                   or nameof(Queryable.Skip) or nameof(Queryable.Take))
        {
            expression = methodCall.Arguments[0];
        }

        return expression is JsonQueryExpression or MemberExpression
            || expression is MethodCallExpression { Method.DeclaringType: var propertyDeclaringType, Method.Name: nameof(EF.Property) }
                && propertyDeclaringType == typeof(EF);
    }

    private static bool IsOwnedCollectionAnyWithCount(MethodCallExpression call)
    {
        if (call.Method.DeclaringType != typeof(Queryable)
            || call.Method.Name != nameof(Queryable.Any)
            || call.Arguments.Count != 2
            || !IsOwnedCollectionSource(call.Arguments[0])
            || call.Arguments[1] is not UnaryExpression { Operand: LambdaExpression predicate })
        {
            return false;
        }

        var finder = new OwnedCollectionCountFinder(predicate.Parameters[0]);
        finder.Visit(predicate.Body);
        return finder.Found;
    }

    private sealed class OwnedCollectionCountFinder : ExpressionVisitor
    {
        private readonly ParameterExpression _owner;

        public OwnedCollectionCountFinder(ParameterExpression owner)
            => _owner = owner;

        public bool Found { get; private set; }

        protected override Expression VisitMethodCall(MethodCallExpression node)
        {
            if (node.Method.IsGenericMethod
                && node.Method.GetGenericMethodDefinition() == QueryableMethods.CountWithoutPredicate
                && IsOwnedCollectionSource(node.Arguments[0]))
            {
                var parameterFinder = new ParameterFinder(_owner);
                parameterFinder.Visit(node.Arguments[0]);
                if (parameterFinder.Found)
                {
                    Found = true;
                    return node;
                }
            }

            return Found ? node : base.VisitMethodCall(node);
        }

        protected override Expression VisitExtension(Expression node)
            => node;
    }

    private sealed class ParameterFinder : ExpressionVisitor
    {
        private readonly ParameterExpression _parameter;

        public ParameterFinder(ParameterExpression parameter)
            => _parameter = parameter;

        public bool Found { get; private set; }

        protected override Expression VisitParameter(ParameterExpression node)
        {
            Found |= node == _parameter;
            return node;
        }

        protected override Expression VisitExtension(Expression node)
            => node;
    }

    private static (MemberInfo Property, ExpressionType Operator, int Value)? TryGetOwnedFilteredCount(MethodCallExpression call)
    {
        if (!call.Method.IsGenericMethod
            || call.Method.GetGenericMethodDefinition() != QueryableMethods.CountWithoutPredicate
            || call.Arguments[0] is not MethodCallExpression where
            || !where.Method.IsGenericMethod
            || where.Method.GetGenericMethodDefinition() != QueryableMethods.Where
            || where.Arguments[1] is not UnaryExpression
            {
                Operand: LambdaExpression
                {
                    Body: BinaryExpression
                    {
                        Left: MemberExpression { Type: var propertyType } member,
                        Right: ConstantExpression { Value: int value }
                    } comparison
                } predicate
            }
            || propertyType != typeof(int)
            || member.Expression != predicate.Parameters[0]
            || comparison.NodeType is not (ExpressionType.Equal or ExpressionType.NotEqual or ExpressionType.GreaterThan
                or ExpressionType.GreaterThanOrEqual or ExpressionType.LessThan or ExpressionType.LessThanOrEqual))
        {
            return null;
        }

        var collection = where.Arguments[0];
        if (collection is MethodCallExpression { Method.DeclaringType: var type, Method.Name: nameof(Queryable.AsQueryable) } queryable
            && type == typeof(Queryable))
        {
            collection = queryable.Arguments[0];
        }

        return collection is JsonQueryExpression or MemberExpression
            || collection is MethodCallExpression { Method.DeclaringType: var declaringType, Method.Name: nameof(EF.Property) }
                && declaringType == typeof(EF)
            ? (member.Member, comparison.NodeType, value)
            : null;
    }

    private static (MemberInfo Key, MemberInfo Value)? TryGetOwnedGroupedSum(MethodCallExpression call)
    {
        if (call.Method.DeclaringType != typeof(Queryable)
            || call.Method.Name != nameof(Queryable.Contains)
            || call.Arguments is not
            [
                MethodCallExpression
                {
                    Method.DeclaringType: var selectType,
                    Method.Name: nameof(Queryable.Select),
                    Arguments:
                    [
                        MethodCallExpression
                        {
                            Method.DeclaringType: var groupType,
                            Method.Name: nameof(Queryable.GroupBy),
                            Arguments: [var collection, UnaryExpression { Operand: LambdaExpression { Body: MemberExpression key } keySelector }]
                        },
                        UnaryExpression
                        {
                            Operand: LambdaExpression
                            {
                                Body: MethodCallExpression
                                {
                                    Method.DeclaringType: var sumType,
                                    Method.Name: nameof(Queryable.Sum),
                                    Type: var resultType,
                                    Arguments: [var group, UnaryExpression { Operand: LambdaExpression { Body: MemberExpression value } valueSelector }]
                                }
                            } selector
                        }
                    ]
                },
                ConstantExpression { Value: int }
            ]
            || selectType != typeof(Queryable)
            || groupType != typeof(Queryable)
            || sumType != typeof(Queryable)
            || key.Type != typeof(string)
            || value.Type != typeof(int)
            || resultType != typeof(int)
            || key.Expression != keySelector.Parameters[0]
            || value.Expression != valueSelector.Parameters[0])
        {
            return null;
        }

        if (collection is MethodCallExpression { Method.DeclaringType: var type, Method.Name: nameof(Queryable.AsQueryable) } queryable
            && type == typeof(Queryable))
        {
            collection = queryable.Arguments[0];
        }

        if (group is MethodCallExpression { Method.DeclaringType: var groupType2, Method.Name: nameof(Queryable.AsQueryable) } queryableGroup
            && groupType2 == typeof(Queryable))
        {
            group = queryableGroup.Arguments[0];
        }

        return group == selector.Parameters[0]
            && (collection is JsonQueryExpression or MemberExpression
                || collection is MethodCallExpression { Method.DeclaringType: var declaringType, Method.Name: nameof(EF.Property) }
                    && declaringType == typeof(EF))
            ? (key.Member, value.Member)
            : null;
    }

    private bool CanTranslateOwnedGroupedSum(JsonQueryExpression json)
    {
        if (_translatingOwnedGroupedSum is not { } members
            || json.StructuralType is not IEntityType entity
            || json.JsonColumn is not ColumnExpression { TypeMapping.StoreType: "String" }
            || json.Path.Count != 0)
        {
            return false;
        }

        return IsPropertySupported(members.Key, "String") && IsPropertySupported(members.Value, "Int32");

        bool IsPropertySupported(MemberInfo member, string storeType)
            => entity.FindProperty(member.Name) is { IsNullable: false } property
                && property.PropertyInfo == member
                && property.GetJsonPropertyName() is not null
                && property.FindRelationalTypeMapping() is { Converter: null } mapping
                && mapping.StoreType == storeType;
    }

    private bool CanTranslateOwnedOrderedElement(JsonQueryExpression json)
    {
        if (_translatingOwnedOrderedElement is not { } members
            || json.StructuralType is not IEntityType entity
            || json.JsonColumn is not ColumnExpression { TypeMapping.StoreType: "String" }
            || json.Path.Count != 0)
        {
            return false;
        }

        return IsPropertySupported(members.Key) && IsPropertySupported(members.Value);

        bool IsPropertySupported(MemberInfo member)
            => entity.FindProperty(member.Name) is { IsNullable: false } property
                && property.PropertyInfo == member
                && property.GetJsonPropertyName() is not null
                && property.FindRelationalTypeMapping() is { StoreType: "Int32", Converter: null };
    }

    protected override ShapedQueryExpression? TranslatePrimitiveCollection(
        SqlExpression sqlExpression, IProperty? property, string tableAlias)
    {
        var elementType = sqlExpression.Type.GetElementType();
        if (sqlExpression is ColumnExpression
            {
                TypeMapping:
                {
                    StoreType: "String",
                    Converter: CollectionToJsonStringConverter<int>,
                    ElementTypeMapping: RelationalTypeMapping { Converter: null } jsonColumnElementMapping
                }
            } column
            && (!column.IsNullable || (_translatingDirectCount && !_translatingDistinctCount && property is { IsNullable: false }))
            && property?.GetElementType() is { ClrType: var propertyElementType, IsNullable: false }
            && propertyElementType == typeof(int)
            && RelationalDependencies.TypeMappingSource.FindMapping(typeof(int[])) is ClickHouseArrayTypeMapping columnArrayMapping
            && columnArrayMapping.ElementTypeMapping is RelationalTypeMapping columnElementMapping
            && columnElementMapping.StoreType == jsonColumnElementMapping.StoreType)
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            elementType = propertyElementType;
            // A non-nullable column may still be NULL after a LEFT JOIN with join_use_nulls.
            var jsonText = sql.Function(
                "ifNull", [sqlExpression, sql.Constant("[]")],
                nullable: false, [false, false], typeof(string), RelationalDependencies.TypeMappingSource.FindMapping(typeof(string)));
            sqlExpression = sql.Function(
                "JSONExtract", [jsonText, sql.Constant(columnArrayMapping.StoreType)],
                nullable: false, [false, false], typeof(int[]), columnArrayMapping);
        }

        // Direct Count uses JSONLength and does not extract a nullable ClickHouse array.
        if (sqlExpression is JsonScalarExpression
            {
                TypeMapping: { StoreType: "String", ElementTypeMapping: RelationalTypeMapping { Converter: null } jsonElementMapping }
            } json
            && (!json.IsNullable || (_translatingDirectCount && !_translatingDistinctCount))
            && json.Path.Count > 0
            && property?.GetElementType() is { ClrType: var jsonElementType, IsNullable: false }
            && jsonElementType == typeof(int)
            && RelationalDependencies.TypeMappingSource.FindMapping(typeof(int[])) is ClickHouseArrayTypeMapping jsonArrayMapping
            && jsonArrayMapping.ElementTypeMapping is RelationalTypeMapping arrayElementMapping
            && arrayElementMapping.StoreType == jsonElementMapping.StoreType)
        {
            elementType = jsonElementType;
            sqlExpression = new JsonScalarExpression(json.Json, json.Path, typeof(int[]), jsonArrayMapping, json.IsNullable);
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
        if (TryGetUnnestArray(source, out var array))
        {
            if (predicate is null)
            {
                var notEmpty = RelationalDependencies.SqlExpressionFactory.Function(
                    "notEmpty", [array], nullable: true, [true], typeof(bool));
                var select = new SelectExpression(notEmpty, ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager);
                return source.Update(
                    select,
                    Expression.Convert(new ProjectionBindingExpression(select, new ProjectionMember(), typeof(bool?)), typeof(bool)));
            }
            else if (TryTranslateArrayPredicate(source, predicate, out var lambda))
            {
                var sql = RelationalDependencies.SqlExpressionFactory;
                var exists = sql.Function(
                    "arrayExists", [lambda, array], nullable: true, [false, true], typeof(byte));
                var any = sql.Equal(exists, sql.Constant((byte)1));
                var select = new SelectExpression(
                    any, ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager);
                return source.Update(
                    select,
                    Expression.Convert(new ProjectionBindingExpression(select, new ProjectionMember(), typeof(bool?)), typeof(bool)));
            }
        }

        return base.TranslateAny(source, predicate);
    }

    protected override ShapedQueryExpression? TranslateCount(ShapedQueryExpression source, LambdaExpression? predicate)
    {
        if (predicate is null
            && source.ShaperExpression is RelationalStructuralTypeShaperExpression { StructuralType: IEntityType }
            && source.QueryExpression is SelectExpression entitySelect
            && entitySelect is
            {
                Tables: [ClickHouseUnnestExpression jsonUnnest],
                Predicate: null,
                GroupBy: [],
                Having: null,
                IsDistinct: false,
                Limit: null,
                Offset: null
            }
            && jsonUnnest.Array is SqlFunctionExpression jsonArray)
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            var length = jsonArray.Name switch
            {
                "JSONExtractArrayRaw" => sql.Function(
                    "JSONLength", jsonArray.Arguments, nullable: true,
                    Enumerable.Repeat(true, jsonArray.Arguments.Count), typeof(int)),
                "arrayDistinct" => sql.Function("length", [jsonArray], nullable: true, [true], typeof(int)),
                "arrayFilter" when _translatingOwnedFilteredCount is not null
                    => sql.Function("length", [jsonArray], nullable: false, [false], typeof(int)),
                _ => null
            };
            if (length is null)
            {
                return base.TranslateCount(source, predicate);
            }
            var select = new SelectExpression(length, ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager);
            return source.Update(
                select,
                Expression.Convert(new ProjectionBindingExpression(select, new ProjectionMember(), typeof(int?)), typeof(int)));
        }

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
            if (array is SqlFunctionExpression
                {
                    Name: "JSONExtract",
                    Arguments:
                    [
                        SqlFunctionExpression
                        {
                            Name: "ifNull",
                            Arguments: [ColumnExpression arrayColumn, SqlConstantExpression { Value: "[]" }]
                        },
                        SqlConstantExpression
                    ]
                })
            {
                length = sql.Function("JSONLength", [arrayColumn], nullable: true, [true], typeof(int));
            }
            else if (array is JsonScalarExpression json)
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
        if (_translatingOwnedFilteredCount is { } filtered
            && source.ShaperExpression is RelationalStructuralTypeShaperExpression { StructuralType: IEntityType entity }
            && source.QueryExpression is SelectExpression
            {
                Tables: [ClickHouseUnnestExpression
                {
                    Array: SqlFunctionExpression { Name: "JSONExtractArrayRaw", Arguments: [ColumnExpression jsonColumn] } jsonArray
                } jsonUnnest],
                Predicate: null,
                GroupBy: [],
                Having: null,
                IsDistinct: false,
                Limit: null,
                Offset: null
            } jsonSelect
            && entity.FindProperty(filtered.Property.Name) is { } property
            && property.GetJsonPropertyName() is { } jsonName
            && property.FindRelationalTypeMapping() is { } propertyMapping)
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            var stringMapping = RelationalDependencies.TypeMappingSource.FindMapping(typeof(string))!;
            var argument = new ClickHouseLambdaParameterExpression(
                ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager.GenerateTableAlias("json_item"),
                typeof(string), stringMapping, false);
            var value = new JsonScalarExpression(argument, [new PathSegment(jsonName)], typeof(int), propertyMapping, nullable: false);
            var comparison = sql.MakeBinary(filtered.Operator, value, sql.Constant(filtered.Value, propertyMapping), typeMapping: null)!;
            var jsonLambda = new ClickHouseLambdaExpression([argument], comparison);
            var json = sql.Coalesce(jsonColumn, sql.Constant("[]", stringMapping));
            var sourceArray = sql.Function("JSONExtractArrayRaw", [json], nullable: false, [false], typeof(string[]), jsonArray.TypeMapping);
            var filteredArray = sql.Function("arrayFilter", [jsonLambda, sourceArray], nullable: false, [false, false], sourceArray.Type, sourceArray.TypeMapping);
            jsonSelect.SetTables([jsonUnnest.Update(filteredArray)]);
            return source;
        }

        if (TryTranslateOwnedJsonArrayLambda(source, predicate, out var ownedSelect, out var ownedUnnest, out var ownedLambda))
        {
            var filteredArray = RelationalDependencies.SqlExpressionFactory.Function(
                "arrayFilter", [ownedLambda, ownedUnnest.Array], nullable: true, [false, true],
                ownedUnnest.Array.Type, ownedUnnest.Array.TypeMapping);
            ownedSelect.SetTables([ownedUnnest.Update(filteredArray)]);
            return source;
        }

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

    private bool TryTranslateArrayPredicate(ShapedQueryExpression source, LambdaExpression predicate, [NotNullWhen(true)] out ClickHouseLambdaExpression? lambda)
    {
        if (source.QueryExpression is SelectExpression collection
            && TranslateLambdaExpression(source, predicate) is { } predicateBody
            && collection.GetProjection(new ProjectionBindingExpression(collection, new ProjectionMember(), predicate.Parameters[0].Type)) is ColumnExpression column)
        {
            var aliasManager = ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager;
            var argument = new ClickHouseLambdaParameterExpression(aliasManager.GenerateTableAlias("x"), column.Type, column.TypeMapping, column.IsNullable);
            var body = (SqlExpression)ReplacingExpressionVisitor.Replace(column, argument, predicateBody);
            lambda = new ClickHouseLambdaExpression([argument], body);
            return true;
        }

        lambda = null;
        return false;
    }

    private bool TryTranslateArraySelector(ShapedQueryExpression source, LambdaExpression selector, [NotNullWhen(true)] out ClickHouseLambdaExpression? lambda)
    {
        if (source.QueryExpression is SelectExpression collection
            && TranslateLambdaExpression(source, selector) is { } selectorBody
            && collection.GetProjection(new ProjectionBindingExpression(collection, new ProjectionMember(), selector.Parameters[0].Type)) is ColumnExpression column)
        {
            var aliasManager = ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager;
            var argument = new ClickHouseLambdaParameterExpression(aliasManager.GenerateTableAlias("x"), column.Type, column.TypeMapping, column.IsNullable);
            var body = (SqlExpression)ReplacingExpressionVisitor.Replace(column, argument, selectorBody);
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
        if (_translatingProjectedOwnedDistinct && !_translatingDistinctCount
            && source.ShaperExpression is RelationalStructuralTypeShaperExpression { StructuralType: IEntityType projectedEntity }
            && source.QueryExpression is SelectExpression projectedSelect
            && TryGetJsonArrayUnnest(projectedSelect, out var projectedJsonSelect, out var projectedUnnest)
            && projectedUnnest.Array is SqlFunctionExpression projectedArray)
        {
            var uniqueJson = TryCreateOwnedDistinctArray(projectedEntity, projectedArray, retainJson: true)
                ?? throw new InvalidOperationException("Distinct over this owned JSON collection cannot be translated.");
            projectedJsonSelect.SetTables([projectedUnnest.Update(uniqueJson)]);
            projectedSelect.ClearOrdering();
            return source;
        }

        if (_translatingDistinctCount
            && source.ShaperExpression is RelationalStructuralTypeShaperExpression { StructuralType: IEntityType entity }
            && source.QueryExpression is SelectExpression
            {
                Tables: [ClickHouseUnnestExpression { Array: SqlFunctionExpression { Name: "JSONExtractArrayRaw" } } ownedUnnest],
                Predicate: null,
                GroupBy: [],
                Having: null,
                IsDistinct: false,
                Limit: null,
                Offset: null
            } entitySelect)
        {
            var distinctOwnedArray = TryCreateOwnedDistinctArray(entity, (SqlFunctionExpression)ownedUnnest.Array)
                ?? throw new InvalidOperationException("Distinct over this owned JSON collection cannot be translated.");
            entitySelect.SetTables([ownedUnnest.Update(distinctOwnedArray)]);
            entitySelect.ClearOrdering();
            return source;
        }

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

    private SqlExpression? TryCreateOwnedDistinctArray(IEntityType entity, SqlFunctionExpression array, bool retainJson = false)
    {
        if (array.Arguments.Skip(1).Any(a => a is not SqlConstantExpression))
        {
            return null;
        }

        var sql = RelationalDependencies.SqlExpressionFactory;
        var mappings = RelationalDependencies.TypeMappingSource;
        var stringMapping = mappings.FindMapping(typeof(string))!;
        var item = new ClickHouseLambdaParameterExpression(
            ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager.GenerateTableAlias("json_item"),
            typeof(string), stringMapping, false);
        var values = new List<SqlExpression>();
        var valueMappings = new List<RelationalTypeMapping>();

        SqlExpression ExtractJson(string name)
        {
            var raw = sql.Function("JSONExtractRaw", [item, sql.Constant(name.Replace(@"\", @"\\", StringComparison.Ordinal), stringMapping)],
                nullable: false, [false, false], typeof(string), stringMapping);
            var missing = sql.Function("nullIf", [raw, sql.Constant("", stringMapping)],
                nullable: true, [true, false], typeof(string), stringMapping);
            return sql.Function("nullIf", [missing, sql.Constant("null", stringMapping)],
                nullable: true, [true, false], typeof(string), stringMapping);
        }

        foreach (var property in entity.GetPropertiesInHierarchy())
        {
            if (property.GetJsonPropertyName() is not { } name)
            {
                continue;
            }

            var mapping = property.FindRelationalTypeMapping();
            if (mapping is null || mapping.Converter is not null && mapping.ElementTypeMapping is null
                || mapping.ElementTypeMapping is not null && mapping.StoreType != "String"
                    && mapping is not ClickHouseArrayTypeMapping)
            {
                return null;
            }

            if (mapping.ElementTypeMapping is not null)
            {
                values.Add(ExtractJson(name));
                valueMappings.Add(stringMapping);
            }
            else
            {
                values.Add(new JsonScalarExpression(
                    item, [new PathSegment(name)], Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType,
                    mapping, nullable: true));
                valueMappings.Add(mapping);
            }
        }

        foreach (var complexProperty in entity.GetComplexProperties())
        {
            if (complexProperty.ComplexType.GetJsonPropertyName() is not { } name)
            {
                return null;
            }

            values.Add(ExtractJson(name));
            valueMappings.Add(stringMapping);
        }

        foreach (var navigation in entity.GetNavigationsInHierarchy()
                     .Where(n => n.ForeignKey.IsOwnership && n.ForeignKey.PrincipalToDependent == n && n.TargetEntityType.IsMappedToJson()))
        {
            if (navigation.TargetEntityType.GetJsonPropertyName() is not { } name)
            {
                return null;
            }

            values.Add(ExtractJson(name));
            valueMappings.Add(stringMapping);
        }

        if (values.Count == 0)
        {
            return null;
        }

        var tupleMapping = new ClickHouseTupleTypeMapping(typeof(ITuple), valueMappings);
        var tuple = new ClickHouseRowValueExpression(values, typeof(ITuple), tupleMapping);
        var lambda = new ClickHouseLambdaExpression([item], tuple);
        var arrayMapping = new ClickHouseArrayTypeMapping($"Array({tupleMapping.StoreType})", tupleMapping, typeof(ITuple[]));
        var arrayArguments = array.Arguments.ToArray();
        arrayArguments[0] = sql.Coalesce(arrayArguments[0], sql.Constant("[]", stringMapping));
        var nonNullableArray = sql.Function("JSONExtractArrayRaw", arrayArguments, nullable: false,
            Enumerable.Repeat(false, arrayArguments.Length), typeof(string[]), array.TypeMapping);
        var mapped = sql.Function("arrayMap", [lambda, nonNullableArray], nullable: false, [false, false], typeof(ITuple[]), arrayMapping);
        if (retainJson)
        {
            // Compare mapped fields while retaining the original JSON for materialization.
            var ordinalMapping = mappings.FindMapping(typeof(uint))!;
            var ordinalsMapping = mappings.FindMapping(typeof(uint[]))!;
            var ordinals = sql.Function("arrayEnumerateUniq", [mapped], nullable: false, [false], typeof(uint[]), ordinalsMapping);
            var ordinal = new ClickHouseLambdaParameterExpression(
                ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager.GenerateTableAlias("occurrence"),
                typeof(uint), ordinalMapping, false);
            var first = new ClickHouseLambdaExpression([item, ordinal], sql.Equal(ordinal, sql.Constant(1U, ordinalMapping)));
            return sql.Function("arrayFilter", [first, nonNullableArray, ordinals], nullable: false, [false, false, false],
                typeof(string[]), nonNullableArray.TypeMapping);
        }

        return sql.Function("arrayDistinct", [mapped], nullable: false, [false], typeof(ITuple[]), arrayMapping);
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
        var ownedGroupedSum = CanTranslateOwnedGroupedSum(jsonQueryExpression);
        var ownedOrderedElement = CanTranslateOwnedOrderedElement(jsonQueryExpression);
        var ownedSkippedElement = _translatingOwnedSkippedElement
            && jsonQueryExpression.StructuralType is IEntityType && jsonQueryExpression.IsCollection;
        var ownedCollectionAnyWithCount = _translatingOwnedCollectionAnyWithCount
            && jsonQueryExpression.StructuralType is IEntityType && jsonQueryExpression.IsCollection;
        var ownedProjectedDistinct = _translatingProjectedOwnedDistinct && !_translatingDistinctCount
            && jsonQueryExpression.StructuralType is IEntityType && jsonQueryExpression.IsCollection
            && jsonQueryExpression.JsonColumn is ColumnExpression { TypeMapping.StoreType: "String" or "Json" };
        var ownedMultipleCollectionProjection = _translatingMultipleOwnedJsonCollectionProjections
            && jsonQueryExpression.StructuralType is IEntityType && jsonQueryExpression.IsCollection;
        var ownedFilteredCount = _translatingOwnedFilteredCount is { } filtered
            && jsonQueryExpression.StructuralType is IEntityType entity
            && jsonQueryExpression.JsonColumn is ColumnExpression { TypeMapping.StoreType: "String" }
            && jsonQueryExpression.Path.Count == 0
            && entity.FindProperty(filtered.Property.Name) is { IsNullable: false } filteredProperty
            && filteredProperty.PropertyInfo == filtered.Property
            && filteredProperty.GetJsonPropertyName() is not null
            && filteredProperty.FindRelationalTypeMapping() is { StoreType: "Int32", Converter: null };
        if (jsonQueryExpression.StructuralType is not IComplexType
            && (jsonQueryExpression.StructuralType is not IEntityType || !jsonQueryExpression.IsCollection
                || !_translatingDirectCount && !_translatingOwnedCollectionAnyWithCount
                    && !ownedGroupedSum && !ownedFilteredCount && !ownedOrderedElement && !ownedSkippedElement
                    && !ownedProjectedDistinct && !ownedMultipleCollectionProjection)
            || jsonQueryExpression.StructuralType is IComplexType complex
                && complex.GetComplexProperties().Any() && !jsonQueryExpression.IsCollection)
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
        if (ownedOrderedElement)
        {
            json = sql.Coalesce(json, sql.Constant("[]", stringMapping));
        }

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
        if (jsonQueryExpression.StructuralType is IEntityType
            && !ownedGroupedSum && !ownedOrderedElement && !ownedSkippedElement && !ownedProjectedDistinct
            && !ownedCollectionAnyWithCount)
        {
            element.AppendOrdering(new OrderingExpression(
                element.CreateColumnExpression(rows, JsonArrayOrdinal, typeof(int), intMapping, columnNullable: false),
                ascending: true));

            return new ShapedQueryExpression(
                element,
                new RelationalStructuralTypeShaperExpression(
                    jsonQueryExpression.StructuralType,
                    new ProjectionBindingExpression(element, new ProjectionMember(), typeof(ValueBuffer)), nullable: false));
        }

        var value = element.CreateColumnExpression(rows, JsonArrayValue, typeof(string), stringMapping);
        var properties = new Dictionary<ProjectionMember, Expression>();
        foreach (var property in jsonQueryExpression.StructuralType.GetProperties())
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

        foreach (var complexProperty in jsonQueryExpression.StructuralType.GetComplexProperties())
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

        if ((ownedProjectedDistinct || ownedSkippedElement || ownedCollectionAnyWithCount || ownedMultipleCollectionProjection)
            && jsonQueryExpression.StructuralType is IEntityType projectedEntity)
        {
            foreach (var navigation in projectedEntity.GetNavigationsInHierarchy()
                         .Where(n => n.ForeignKey.IsOwnership && n.ForeignKey.PrincipalToDependent == n && n.TargetEntityType.IsMappedToJson()))
            {
                if (navigation.TargetEntityType.GetJsonPropertyName() is not { } jsonName)
                {
                    return base.TransformJsonQueryToTable(jsonQueryExpression);
                }

                properties[new ProjectionMember().Append(new JsonProjectionMember(jsonName))]
                    = sql.Function("JSONExtractRaw", [value, sql.Constant(jsonName.Replace(@"\", @"\\", StringComparison.Ordinal), stringMapping)],
                        nullable: true, [true, false], typeof(string), stringMapping);
            }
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
                jsonQueryExpression.StructuralType, new ProjectionBindingExpression(select, new ProjectionMember(), typeof(ValueBuffer)), nullable: false));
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
        if (_translatingOwnedSkippedElement
            && TryGetOwnedJsonCollectionUnnest(source, out var ownedSelect, out var ownedUnnest)
            && translation is not null)
        {
            var sql = RelationalDependencies.SqlExpressionFactory;
            var sourceArray = ownedUnnest.Array;
            SqlExpression offset = sql.Constant(1);
            if (sourceArray is SqlFunctionExpression
                {
                    IsBuiltIn: true,
                    Name: "arraySlice",
                    Arguments: [var slicedSource, var slicedOffset]
                })
            {
                sourceArray = slicedSource;
                offset = slicedOffset;
            }

            var slicedArray = sql.Function(
                "arraySlice", [sourceArray, offset, TranslateNonNegativeCount(translation)], nullable: true,
                [true, false, false], ownedUnnest.Array.Type, ownedUnnest.Array.TypeMapping);
            ownedSelect.SetTables([ownedUnnest.Update(slicedArray)]);
            return source;
        }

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
        if (_translatingOwnedSkippedElement
            && TryGetOwnedJsonCollectionUnnest(source, out var ownedSelect, out var ownedUnnest)
            && TranslateExpression(count) is { } ownedCount)
        {
            ownedSelect.SetTables([ownedUnnest.Update(TranslateArraySkip(ownedUnnest.Array, ownedCount))]);
            return source;
        }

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

    private bool TryTranslateOwnedJsonOrderBy(ShapedQueryExpression source, LambdaExpression keySelector, bool ascending)
    {
        if (!TryTranslateOwnedJsonArrayLambda(source, keySelector, out var select, out var unnest, out var lambda))
        {
            return false;
        }

        var sortedArray = RelationalDependencies.SqlExpressionFactory.Function(
            ascending ? "arraySort" : "arrayReverseSort", [lambda, unnest.Array],
            nullable: true, [false, true], unnest.Array.Type, unnest.Array.TypeMapping);

        select.SetTables([unnest.Update(sortedArray)]);
        select.ClearOrdering();
        select.AppendOrdering(new OrderingExpression(
            select.CreateColumnExpression(
                unnest, JsonArrayOrdinal, typeof(int), RelationalDependencies.TypeMappingSource.FindMapping(typeof(int))!,
                columnNullable: false),
            ascending: true));
        return true;
    }

    private bool TryTranslateOwnedJsonArrayLambda(
        ShapedQueryExpression source,
        LambdaExpression lambdaExpression,
        [NotNullWhen(true)] out SelectExpression? select,
        [NotNullWhen(true)] out ClickHouseUnnestExpression? unnest,
        [NotNullWhen(true)] out ClickHouseLambdaExpression? lambda)
    {
        if (!TryGetOwnedJsonCollectionUnnest(source, out select, out unnest)
            || unnest.Array.TypeMapping?.ElementTypeMapping is not RelationalTypeMapping stringMapping
            || stringMapping.ClrType != typeof(string)
            || TranslateLambdaExpression(source, lambdaExpression) is not { } translatedLambda)
        {
            select = null;
            unnest = null;
            lambda = null;
            return false;
        }

        var element = select.CreateColumnExpression(
            unnest, unnest.ColumnName, typeof(string), stringMapping, columnNullable: false);
        var body = ResolveProjectedColumns(translatedLambda, (SelectExpression)source.QueryExpression);
        if (!JsonArrayElementReferenceFinder.Contains(body, element))
        {
            select = null;
            unnest = null;
            lambda = null;
            return false;
        }

        var aliasManager = ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager;
        var item = new ClickHouseLambdaParameterExpression(
            aliasManager.GenerateTableAlias("json_item"), typeof(string), stringMapping, nullable: false);
        lambda = new ClickHouseLambdaExpression(
            [item], (SqlExpression)new JsonArrayElementReplacingVisitor(element, item).Visit(body)!);
        return true;
    }

    private static bool TryGetOwnedJsonCollectionUnnest(
        ShapedQueryExpression source,
        [NotNullWhen(true)] out SelectExpression? select,
        [NotNullWhen(true)] out ClickHouseUnnestExpression? unnest)
    {
        if (source.ShaperExpression is RelationalStructuralTypeShaperExpression { StructuralType: IEntityType }
            && source.QueryExpression is SelectExpression collectionSelect
            && FindOwnedJsonCollectionUnnest(collectionSelect, out select, out unnest))
        {
            return true;
        }

        select = null;
        unnest = null;
        return false;
    }

    private static bool FindOwnedJsonCollectionUnnest(
        SelectExpression select,
        [NotNullWhen(true)] out SelectExpression? unnestSelect,
        [NotNullWhen(true)] out ClickHouseUnnestExpression? unnest)
    {
        foreach (var table in select.Tables)
        {
            if (table is ClickHouseUnnestExpression { WithOrdinality: true } array)
            {
                unnestSelect = select;
                unnest = array;
                return true;
            }

            var nested = table is JoinExpressionBase join ? join.Table : table;
            if (nested is SelectExpression nestedSelect
                && FindOwnedJsonCollectionUnnest(nestedSelect, out unnestSelect, out unnest))
            {
                return true;
            }
        }

        unnestSelect = null;
        unnest = null;
        return false;
    }

    private static SqlExpression ResolveProjectedColumns(SqlExpression expression, SelectExpression select)
        => (SqlExpression)new ProjectedColumnResolvingVisitor(select).Visit(expression)!;

    private sealed class ProjectedColumnResolvingVisitor : ExpressionVisitor
    {
        private readonly SelectExpression _root;

        public ProjectedColumnResolvingVisitor(SelectExpression root)
            => _root = root;

        protected override Expression VisitExtension(Expression node)
        {
            if (node is ColumnExpression column
                && TryFindProjection(_root, column.TableAlias, column.Name, out var projection))
            {
                return Visit(projection);
            }

            return base.VisitExtension(node);
        }

        private static bool TryFindProjection(
            SelectExpression select, string tableAlias, string columnName, [NotNullWhen(true)] out SqlExpression? projection)
        {
            if (select.Alias == tableAlias
                && select.Projection.FirstOrDefault(p => p.Alias == columnName) is { } selectedProjection)
            {
                projection = selectedProjection.Expression;
                return true;
            }

            foreach (var table in select.Tables)
            {
                var nested = table is JoinExpressionBase join ? join.Table : table;
                if (nested is SelectExpression nestedSelect
                    && TryFindProjection(nestedSelect, tableAlias, columnName, out projection))
                {
                    return true;
                }
            }

            projection = null;
            return false;
        }
    }

    private sealed class JsonArrayElementReferenceFinder : ExpressionVisitor
    {
        private readonly ColumnExpression _element;
        private bool _found;

        private JsonArrayElementReferenceFinder(ColumnExpression element)
            => _element = element;

        public static bool Contains(SqlExpression expression, ColumnExpression element)
        {
            var finder = new JsonArrayElementReferenceFinder(element);
            finder.Visit(expression);
            return finder._found;
        }

        protected override Expression VisitExtension(Expression node)
        {
            if (node is ColumnExpression column
                && column.TableAlias == _element.TableAlias
                && column.Name == _element.Name)
            {
                _found = true;
                return node;
            }

            return _found ? node : base.VisitExtension(node);
        }
    }

    private sealed class JsonArrayElementReplacingVisitor : ExpressionVisitor
    {
        private readonly ColumnExpression _element;
        private readonly ClickHouseLambdaParameterExpression _item;

        public JsonArrayElementReplacingVisitor(ColumnExpression element, ClickHouseLambdaParameterExpression item)
        {
            _element = element;
            _item = item;
        }

        protected override Expression VisitExtension(Expression node)
            => node is ColumnExpression column
                && column.TableAlias == _element.TableAlias
                && column.Name == _element.Name
                    ? _item
                    : base.VisitExtension(node);
    }

    protected override ShapedQueryExpression? TranslateOrderBy(ShapedQueryExpression source, LambdaExpression keySelector, bool ascending)
    {
        if (TryTranslateOwnedJsonOrderBy(source, keySelector, ascending))
        {
            return source;
        }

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

    protected override ShapedQueryExpression? TranslateReverse(ShapedQueryExpression source)
    {
        if (TryGetUnnestArray(source, out var array)
            && IsUnnestInNaturalOrder(source, out var select, out var unnest))
        {
            var reversed = RelationalDependencies.SqlExpressionFactory.Function(
                "arrayReverse", [array], nullable: true, [true], array.Type, array.TypeMapping);
            select.SetTables([unnest.Update(reversed)]);
            return source;
        }

        return base.TranslateReverse(source);
    }

    protected override ShapedQueryExpression? TranslateThenBy(ShapedQueryExpression source, LambdaExpression keySelector, bool ascending)
        => ProjectSubqueryOrdering(base.TranslateThenBy(source, keySelector, ascending));

    protected override ShapedQueryExpression? TranslateSum(ShapedQueryExpression source, LambdaExpression? selector, Type resultType)
    {
        if (TryGetUnnestArray(source, out var array)
            && IsUnnestInNaturalOrder(source, out _, out _)
            && RelationalDependencies.TypeMappingSource.FindMapping(resultType) is { } resultMapping)
        {
            SqlExpression[] arguments;
            bool[] argumentsPropagateNullability;
            if (selector is null)
            {
                arguments = [array];
                argumentsPropagateNullability = [true];
            }
            else if (TryTranslateArraySelector(source, selector, out var lambda))
            {
                arguments = [lambda, array];
                argumentsPropagateNullability = [false, true];
            }
            else
            {
                return base.TranslateSum(source, selector, resultType);
            }

            var sql = RelationalDependencies.SqlExpressionFactory;
            var sum = sql.Function("arraySum", arguments, nullable: true, argumentsPropagateNullability, resultType, resultMapping);
            var select = new SelectExpression(sum, ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager);
            return source.Update(
                select,
                new ProjectionBindingExpression(select, new ProjectionMember(), resultType));
        }

        return base.TranslateSum(source, selector, resultType);
    }

    protected override ShapedQueryExpression? TranslateAverage(ShapedQueryExpression source, LambdaExpression? selector, Type resultType)
    {
        if (TryGetUnnestArray(source, out var array) &&
            IsUnnestInNaturalOrder(source, out _, out _) &&
            RelationalDependencies.TypeMappingSource.FindMapping(resultType) is { } resultMapping)
        {
            SqlExpression[] arguments;
            bool[] argumentsPropagateNullability;
            if (selector is null)
            {
                arguments = [array];
                argumentsPropagateNullability = [true];
            }
            else if (TryTranslateArraySelector(source, selector, out var lambda))
            {
                arguments = [lambda, array];
                argumentsPropagateNullability = [false, true];
            }
            else
            {
                return base.TranslateAverage(source, selector, resultType);
            }

            var sql = RelationalDependencies.SqlExpressionFactory;
            var average = sql.Function("arrayAvg", arguments, nullable: true, argumentsPropagateNullability, resultType, resultMapping);
            var select = new SelectExpression(average, ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager);
            return source.Update(
                select,
                new ProjectionBindingExpression(select, new ProjectionMember(), resultType));
        }

        return base.TranslateAverage(source, selector, resultType);
    }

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

    protected override ShapedQueryExpression? TranslateFirstOrDefault(
        ShapedQueryExpression source, LambdaExpression? predicate, Type returnType, bool returnDefault)
        => TranslateArrayElement(source, predicate, returnType, returnDefault, last: false)
            ?? base.TranslateFirstOrDefault(source, predicate, returnType, returnDefault);

    protected override ShapedQueryExpression? TranslateLastOrDefault(
        ShapedQueryExpression source, LambdaExpression? predicate, Type returnType, bool returnDefault)
        => TranslateArrayElement(source, predicate, returnType, returnDefault, last: true)
            ?? base.TranslateLastOrDefault(source, predicate, returnType, returnDefault);

    private ShapedQueryExpression? TranslateArrayElement(
        ShapedQueryExpression source, LambdaExpression? predicate, Type returnType, bool returnDefault, bool last)
    {
        if (predicate is null
            || !TryGetUnnestArray(source, out var array)
            || !IsUnnestInNaturalOrder(source, out _, out _)
            || !TryTranslateArrayPredicate(source, predicate, out var lambda)
            || array.TypeMapping is not ClickHouseArrayTypeMapping arrayMapping)
        {
            return null;
        }

        var sql = RelationalDependencies.SqlExpressionFactory;
        var nullableResultType = returnType.IsValueType && Nullable.GetUnderlyingType(returnType) is null
            ? typeof(Nullable<>).MakeGenericType(returnType)
            : returnType;
        var elementMapping = (RelationalTypeMapping?)arrayMapping.ElementTypeMapping
            ?? RelationalDependencies.TypeMappingSource.FindMapping(nullableResultType);
        if (elementMapping is null)
        {
            return null;
        }

        SqlExpression result = sql.Function(
            last
                ? returnDefault ? "arrayLastOrNull" : "arrayLast"
                : returnDefault ? "arrayFirstOrNull" : "arrayFirst",
            [lambda, array], nullable: true, [false, true], nullableResultType, elementMapping);
        if (returnDefault && nullableResultType != returnType)
        {
            result = sql.Coalesce(
                result,
                sql.Constant(Activator.CreateInstance(returnType), nullableResultType, elementMapping));
        }

        var select = new SelectExpression(result, ((RelationalQueryCompilationContext)QueryCompilationContext).SqlAliasManager);
        Expression shaper = new ProjectionBindingExpression(select, new ProjectionMember(), nullableResultType);
        if (nullableResultType != returnType)
        {
            shaper = Expression.Convert(shaper, returnType);
        }

        return source.Update(select, shaper).UpdateResultCardinality(
            returnDefault ? ResultCardinality.SingleOrDefault : ResultCardinality.Single);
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
