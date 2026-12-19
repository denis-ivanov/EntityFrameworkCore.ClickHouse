using ClickHouse.EntityFrameworkCore.Query.Expressions.Internal;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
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

    public ClickHouseSqlTranslatingExpressionVisitor(RelationalSqlTranslatingExpressionVisitorDependencies dependencies, QueryCompilationContext queryCompilationContext, QueryableMethodTranslatingExpressionVisitor queryableMethodTranslatingExpressionVisitor) : base(dependencies, queryCompilationContext, queryableMethodTranslatingExpressionVisitor)
    {
    }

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
