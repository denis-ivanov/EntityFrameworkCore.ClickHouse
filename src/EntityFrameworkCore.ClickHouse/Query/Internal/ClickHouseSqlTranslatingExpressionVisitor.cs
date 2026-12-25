using ClickHouse.EntityFrameworkCore.Query.Expressions.Internal;
using ClickHouse.EntityFrameworkCore.Storage.Internal.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace ClickHouse.EntityFrameworkCore.Query.Internal;

public class ClickHouseSqlTranslatingExpressionVisitor : RelationalSqlTranslatingExpressionVisitor
{
    private static readonly Dictionary<string, string> DateDiffUnits = new()
    {
        [nameof(TimeSpan.TotalDays)] = "days",
        [nameof(TimeSpan.TotalHours)] = "hours",
        [nameof(TimeSpan.TotalMicroseconds)] = "microseconds",
        [nameof(TimeSpan.TotalMilliseconds)] = "milliseconds",
        [nameof(TimeSpan.TotalMinutes)] = "minutes",
        [nameof(TimeSpan.TotalNanoseconds)] = "nanoseconds",
        [nameof(TimeSpan.TotalSeconds)] = "seconds"
    };

    private readonly RelationalQueryCompilationContext _queryCompilationContext;

    public ClickHouseSqlTranslatingExpressionVisitor(RelationalSqlTranslatingExpressionVisitorDependencies dependencies, QueryCompilationContext queryCompilationContext, QueryableMethodTranslatingExpressionVisitor queryableMethodTranslatingExpressionVisitor) : base(dependencies, queryCompilationContext, queryableMethodTranslatingExpressionVisitor)
    {
        _queryCompilationContext = (RelationalQueryCompilationContext)queryCompilationContext;
    }

    protected override Expression VisitMethodCall(MethodCallExpression methodCallExpression)
    {
        if (methodCallExpression.Method.DeclaringType == typeof(Enumerable)
            && methodCallExpression.Method.Name == nameof(Enumerable.FirstOrDefault)
            && methodCallExpression.Arguments is
            [
                MethodCallExpression
                {
                    Method.DeclaringType: var reverseType,
                    Method.Name: nameof(Enumerable.Reverse),
                    Arguments: [var collection]
                }
            ]
            && reverseType == typeof(Enumerable)
            && Translate(collection) is SqlExpression { TypeMapping: ClickHouseArrayTypeMapping arrayMapping } array)
        {
            var sql = Dependencies.SqlExpressionFactory;
            var reversed = sql.Function(
                "arrayReverse", [array], nullable: true, [true], array.Type, array.TypeMapping);
            return sql.Function(
                "arrayElement", [reversed, sql.Constant(1)], nullable: true, [true, false],
                methodCallExpression.Type, (RelationalTypeMapping?)arrayMapping.ElementTypeMapping);
        }

        if (methodCallExpression.Method.DeclaringType == typeof(Enumerable)
            && methodCallExpression.Method.Name == nameof(Enumerable.Reverse)
            && methodCallExpression.Method.IsGenericMethod
            && methodCallExpression.Arguments is [var reverseCollection]
            && Translate(reverseCollection) is SqlExpression { TypeMapping: ClickHouseArrayTypeMapping } reverseArray)
        {
            return Dependencies.SqlExpressionFactory.Function(
                "arrayReverse", [reverseArray], nullable: true, [true], reverseArray.Type, reverseArray.TypeMapping);
        }

#if NET11_0_OR_GREATER
        if (methodCallExpression.Method.DeclaringType == typeof(RelationalDbFunctionsExtensions)
            && methodCallExpression.Method.Name == nameof(RelationalDbFunctionsExtensions.JsonPathExists)
            && methodCallExpression.Arguments is [_, var json, var path])
        {
            var translatedPath = Translate(path);
            var translatedJson = TranslateProjection(json) switch
            {
                SqlExpression scalar => scalar,
                RelationalStructuralTypeShaperExpression
                {
                    ValueBufferExpression: JsonQueryExpression { JsonColumn: var column, Path: var jsonPath }
                } when jsonPath.Count == 0 => column,
                _ => null
            };

            if (translatedPath is not (SqlConstantExpression { Value: string } or SqlParameterExpression)
                || translatedJson == null)
            {
                return QueryCompilationContext.NotTranslatedExpression;
            }

            // Native JSON discards null-valued paths, so it cannot distinguish null from a missing property.
            if (translatedJson.TypeMapping is ClickHouseJsonTypeMapping { StoreType: not "String" })
            {
                return QueryCompilationContext.NotTranslatedExpression;
            }

            var sql = Dependencies.SqlExpressionFactory;
            return sql.Equal(
                sql.Function("JSON_EXISTS", [translatedJson, translatedPath],
                    nullable: true, argumentsPropagateNullability: [false, false], typeof(int)),
                sql.Constant(1));
        }
#endif
        return TryTranslateOwnedFilteredCollectionDistinctCount(methodCallExpression)
            ?? TryTranslateOwnedNestedMaxSum(methodCallExpression)
            ?? base.VisitMethodCall(methodCallExpression);
    }

    private SqlExpression? TryTranslateOwnedFilteredCollectionDistinctCount(MethodCallExpression call)
    {
        if (call.Method.DeclaringType != typeof(Queryable)
            || call.Method.Name != nameof(Queryable.Count)
            || call.Arguments is not
            [
                MethodCallExpression
                {
                    Method.DeclaringType: var distinctType,
                    Method.Name: nameof(Queryable.Distinct),
                    Arguments:
                    [
                        MethodCallExpression
                        {
                            Method.DeclaringType: var selectType,
                            Method.Name: nameof(Queryable.Select),
                            Arguments:
                            [
                                var source,
                                UnaryExpression
                                {
                                    Operand: LambdaExpression
                                    {
                                        Body: MethodCallExpression
                                        {
                                            Method.DeclaringType: var whereType,
                                            Method.Name: nameof(Queryable.Where),
                                            Arguments:
                                            [
                                                var nestedSource,
                                                UnaryExpression
                                                {
                                                    Operand: LambdaExpression
                                                    {
                                                        Body: BinaryExpression
                                                        {
                                                            NodeType: ExpressionType.Equal,
                                                            Left: MemberExpression member,
                                                            Right: ConstantExpression { Type: var constantType }
                                                        }
                                                    } predicate
                                                }
                                            ]
                                        }
                                    } selector
                                }
                            ]
                        }
                    ]
                }
            ]
            || distinctType != typeof(Queryable)
            || selectType != typeof(Queryable)
            || whereType != typeof(Queryable)
            || constantType != typeof(int)
            || member.Expression != predicate.Parameters[0]
            || UnwrapAsQueryable(source) is not JsonQueryExpression
            {
                IsCollection: true,
                StructuralType: IEntityType entity,
                JsonColumn: ColumnExpression { TypeMapping.StoreType: "String" } jsonColumn,
                Path.Count: 0
            }
            || UnwrapAsQueryable(nestedSource) is not MethodCallExpression
            {
                Method.DeclaringType: var propertyType,
                Method.Name: nameof(EF.Property),
                Arguments: [var owner, ConstantExpression { Value: string navigationName }]
            } propertyCall
            || propertyType != typeof(EF)
            || owner != selector.Parameters[0]
            || !propertyCall.Type.IsGenericType
            || propertyCall.Type.GetGenericTypeDefinition() != typeof(List<>)
            || entity.FindNavigation(navigationName) is not
            {
                IsCollection: true,
                ForeignKey.IsOwnership: true,
                TargetEntityType: var nestedType
            } navigation
            || navigation.ForeignKey.PrincipalToDependent != navigation
            || !nestedType.IsMappedToJson()
            || nestedType.FindProperty(member.Member.Name) is not { IsNullable: false } property
            || property.PropertyInfo != member.Member
            || property.ClrType != typeof(int))
        {
            return null;
        }

        // Where creates a distinct iterator for each List, even when the filtered contents are equal.
        var sql = Dependencies.SqlExpressionFactory;
        var stringMapping = Dependencies.TypeMappingSource.FindMapping(typeof(string))!;
        var json = sql.Coalesce(jsonColumn, sql.Constant("[]", stringMapping));
        return sql.Function("JSONLength", [json], nullable: false, [false], typeof(int),
            Dependencies.TypeMappingSource.FindMapping(typeof(int)));
    }

    private SqlExpression? TryTranslateOwnedNestedMaxSum(MethodCallExpression call)
    {
        if (call.Method.DeclaringType != typeof(Queryable)
            || call.Method.Name != nameof(Queryable.Sum)
            || call.Type != typeof(int)
            || call.Arguments is not
            [
                MethodCallExpression
                {
                    Method.DeclaringType: var outerSelectType,
                    Method.Name: nameof(Queryable.Select),
                    Arguments:
                    [
                        var outerSource,
                        UnaryExpression
                        {
                            Operand: LambdaExpression
                            {
                                Body: MethodCallExpression
                                {
                                    Method.DeclaringType: var maxType,
                                    Method.Name: nameof(Queryable.Max),
                                    Arguments:
                                    [
                                        MethodCallExpression
                                        {
                                            Method.DeclaringType: var innerSelectType,
                                            Method.Name: nameof(Queryable.Select),
                                            Arguments:
                                            [
                                                var innerSource,
                                                UnaryExpression
                                                {
                                                    Operand: LambdaExpression { Body: MemberExpression value } innerSelector
                                                }
                                            ]
                                        }
                                    ]
                                }
                            } outerSelector
                        }
                    ]
                }
            ]
            || outerSelectType != typeof(Queryable)
            || maxType != typeof(Queryable)
            || innerSelectType != typeof(Queryable)
            || value.Type != typeof(int)
            || value.Expression != innerSelector.Parameters[0])
        {
            return null;
        }

        outerSource = UnwrapAsQueryable(outerSource);
        innerSource = UnwrapAsQueryable(innerSource);
        if (outerSource is not JsonQueryExpression
            {
                IsCollection: true,
                StructuralType: IEntityType entity,
                JsonColumn: ColumnExpression { TypeMapping.StoreType: "String" } jsonColumn,
                Path.Count: 0
            }
            || innerSource is not MethodCallExpression
            {
                Method.DeclaringType: var propertyType,
                Method.Name: nameof(EF.Property),
                Arguments: [var owner, ConstantExpression { Value: string navigationName }]
            }
            || propertyType != typeof(EF)
            || owner != outerSelector.Parameters[0]
            || entity.FindNavigation(navigationName) is not
            {
                IsCollection: true,
                ForeignKey.IsOwnership: true,
                TargetEntityType: var nestedType
            } navigation
            || navigation.ForeignKey.PrincipalToDependent != navigation
            || !nestedType.IsMappedToJson()
            || nestedType.GetJsonPropertyName() is not { } nestedName
            || nestedType.FindProperty(value.Member.Name) is not { IsNullable: false } property
            || property.PropertyInfo != value.Member
            || property.GetJsonPropertyName() is not { } valueName
            || property.FindRelationalTypeMapping() is not { StoreType: "Int32", Converter: null } valueMapping
            || Dependencies.TypeMappingSource.FindMapping(typeof(string[])) is not { } jsonArrayMapping
            || Dependencies.TypeMappingSource.FindMapping(typeof(int[])) is not { } valueArrayMapping)
        {
            return null;
        }

        var sql = Dependencies.SqlExpressionFactory;
        var stringMapping = Dependencies.TypeMappingSource.FindMapping(typeof(string))!;
        var aliases = _queryCompilationContext.SqlAliasManager;
        var outer = new ClickHouseLambdaParameterExpression(aliases.GenerateTableAlias("json_outer"), typeof(string), stringMapping, false);
        var inner = new ClickHouseLambdaParameterExpression(aliases.GenerateTableAlias("json_inner"), typeof(string), stringMapping, false);
        var scalar = new JsonScalarExpression(inner, [new PathSegment(valueName)], typeof(int), valueMapping, nullable: false);
        var innerArray = sql.Function(
            "JSONExtractArrayRaw", [outer, sql.Constant(nestedName.Replace(@"\", @"\\", StringComparison.Ordinal), stringMapping)],
            nullable: false, [false, false],
            typeof(string[]), jsonArrayMapping);
        var values = sql.Function(
            "arrayMap", [new ClickHouseLambdaExpression([inner], scalar), innerArray],
            nullable: false, [false, false], typeof(int[]), valueArrayMapping);
        // An empty inner collection contributes zero to the outer coalesced sum.
        var maximum = sql.Function("arrayMax", [values], nullable: false, [false], typeof(int), valueMapping);
        var json = sql.Coalesce(jsonColumn, sql.Constant("[]", stringMapping));
        var outerArray = sql.Function(
            "JSONExtractArrayRaw", [json], nullable: false, [false], typeof(string[]), jsonArrayMapping);
        return sql.Function(
            "arraySum", [new ClickHouseLambdaExpression([outer], maximum), outerArray],
            nullable: false, [false, false], typeof(int), valueMapping);
    }

    private static Expression UnwrapAsQueryable(Expression expression)
        => expression is MethodCallExpression
            {
                Method.DeclaringType: var type,
                Method.Name: nameof(Queryable.AsQueryable),
                Arguments: [var source]
            } && type == typeof(Queryable)
                ? source
                : expression;

    public override SqlExpression GenerateLeast(IReadOnlyList<SqlExpression> expressions, Type resultType)
    {
        var resultTypeMapping = ExpressionExtensions.InferTypeMapping(expressions);

        return Dependencies.SqlExpressionFactory.Function("least", expressions, nullable: true, Enumerable.Repeat(true, expressions.Count), resultType, resultTypeMapping);
    }

    public override SqlExpression GenerateGreatest(IReadOnlyList<SqlExpression> expressions, Type resultType)
    {
        var resultTypeMapping = ExpressionExtensions.InferTypeMapping(expressions);

        return Dependencies.SqlExpressionFactory.Function("greatest", expressions, nullable: true, Enumerable.Repeat(true, expressions.Count), resultType, resultTypeMapping);
    }
    
    protected override Expression VisitMember(MemberExpression memberExpression)
    {
        if (IsDateDiffExpression(memberExpression, out var left, out var right, out var unit))
        {
            return Dependencies.SqlExpressionFactory.Convert(
                Dependencies.SqlExpressionFactory.Function(
                    "dateDiff",
                    [
                        Dependencies.SqlExpressionFactory.Constant(unit!),
                        Translate(right!)!,
                        Translate(left!)!
                    ],
                    false,
                    [false, false, false],
                    typeof(int)),
                typeof(double));
        }

        return base.VisitMember(memberExpression);
    }

    protected override Expression VisitBinary(BinaryExpression binaryExpression)
    {
        if (binaryExpression.NodeType is ExpressionType.Equal or ExpressionType.NotEqual
            && (IsArrayConcat(binaryExpression.Left) || IsArrayConcat(binaryExpression.Right))
            && TryTranslateArray(binaryExpression.Left) is { } left
            && TryTranslateArray(binaryExpression.Right) is { } right)
        {
            return Dependencies.SqlExpressionFactory.MakeBinary(binaryExpression.NodeType, left, right, typeMapping: null)!;
        }

        if (binaryExpression.NodeType == ExpressionType.Add &&
            binaryExpression.Type == typeof(string))
        {
            return Dependencies.SqlExpressionFactory.Function(
                name: "concat",
                arguments: [Translate(binaryExpression.Left)!, Translate(binaryExpression.Right)!],
                nullable: true,
                argumentsPropagateNullability: [true, true],
                returnType: typeof(string),
                typeMapping: Dependencies.TypeMappingSource.FindMapping(typeof(string)));
        }

        return base.VisitBinary(binaryExpression);
    }

    private static bool IsArrayConcat(Expression expression)
        => expression is MethodCallExpression { Method: { IsGenericMethod: true } method }
            && method.Name == nameof(Queryable.Concat)
            && (method.DeclaringType == typeof(Queryable) || method.DeclaringType == typeof(Enumerable));

    private SqlExpression? TryTranslateArray(Expression expression)
    {
        if (IsArrayConcat(expression) && expression is MethodCallExpression concat
            && TryTranslateArray(concat.Arguments[0]) is { } left
            && TryTranslateArray(concat.Arguments[1]) is { } right
            && left.Type == right.Type)
        {
            var mapping = left.TypeMapping ?? right.TypeMapping;
            var sql = Dependencies.SqlExpressionFactory;
            return sql.Function(
                "arrayConcat", [sql.ApplyTypeMapping(left, mapping), sql.ApplyTypeMapping(right, mapping)],
                nullable: true, [true, true], left.Type, mapping);
        }

        if (expression is MethodCallExpression { Method: { IsGenericMethod: true } method } call
            && method.DeclaringType == typeof(Queryable) && method.Name == nameof(Queryable.AsQueryable))
        {
            return TryTranslateArray(call.Arguments[0]);
        }

        if (expression is ParameterQueryRootExpression parameter)
        {
            expression = parameter.QueryParameterExpression;
        }

        return expression.Type.IsArray ? Visit(expression) as SqlExpression : null;
    }

    protected override Expression VisitNew(NewExpression newExpression)
    {
        if (newExpression.Type == typeof(DateTimeOffset)
            && newExpression.Arguments.Count is 1 or 2
            && newExpression.Arguments[0].Type == typeof(DateTime)
            && Visit(newExpression.Arguments[0]) is SqlExpression dateTime)
        {
            Expression? offset = newExpression.Arguments.Count == 2 ? Visit(newExpression.Arguments[1]) : null;
            if (offset is null or SqlConstantExpression { Value: TimeSpan })
            {
                TimeSpan? value = offset is SqlConstantExpression { Value: TimeSpan span } ? span : null;
                ClickHouseDateTimeOffsetTranslator translator = new(Dependencies.SqlExpressionFactory, Dependencies.TypeMappingSource);
                if (translator.FromDateTime(dateTime, value) is SqlExpression result)
                {
                    return result;
                }
            }
        }

        var visitedNewExpression = base.VisitNew(newExpression);

        if (visitedNewExpression != QueryCompilationContext.NotTranslatedExpression)
        {
            return visitedNewExpression;
        }

        if (newExpression.Type.IsAssignableTo(typeof(ITuple)))
        {
            return TryTranslateArguments(out var sqlArguments)
                ? new ClickHouseRowValueExpression(sqlArguments, newExpression.Type)
                : QueryCompilationContext.NotTranslatedExpression;
        }
        
        return QueryCompilationContext.NotTranslatedExpression;
        
        bool TryTranslateArguments(out SqlExpression[] sqlArguments)
        {
            sqlArguments = new SqlExpression[newExpression.Arguments.Count];
            for (var i = 0; i < sqlArguments.Length; i++)
            {
                var argument = newExpression.Arguments[i];
                if (TranslationFailed(argument, Visit(argument), out var sqlArgument))
                {
                    return false;
                }

                sqlArguments[i] = sqlArgument!;
            }

            return true;
        }
    }

    private static bool IsDateDiffExpression(MemberExpression memberExpression, out Expression? left, out Expression? right, out string? unit)
    {
        left = null;
        right = null;
        unit = null;

        if (memberExpression.Expression is BinaryExpression binaryExpression)
        {
            left = binaryExpression.Left;
            right = binaryExpression.Right;

            return IsDate(left) &&
                   IsDate(right) &&
                   binaryExpression.NodeType == ExpressionType.Subtract &&
                   DateDiffUnits.TryGetValue(memberExpression.Member.Name, out unit);
        }

        return false;
    }

    private static bool IsDate(Expression expression)
    {
        var type = expression.Type;
        return type == typeof(DateOnly) ||
               type == typeof(DateTime) ||
               type == typeof(DateTimeOffset);
    }
    
    [DebuggerStepThrough]
    private static bool TranslationFailed(Expression? original, Expression? translation, out SqlExpression? castTranslation)
    {
        if (original is not null && !(translation is SqlExpression))
        {
            castTranslation = null;
            return true;
        }

        castTranslation = translation as SqlExpression;
        return false;
    }
}
