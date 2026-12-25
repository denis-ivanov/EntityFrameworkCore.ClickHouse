using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.Reflection;

namespace ClickHouse.EntityFrameworkCore.Query.Internal;

public class ClickHouseDateOnlyMemberTranslator : IMemberTranslator
{
    private static readonly PropertyInfo Day = typeof(DateOnly).GetRuntimeProperty(nameof(DateOnly.Day))!;
    private static readonly PropertyInfo DayNumber = typeof(DateOnly).GetRuntimeProperty(nameof(DateOnly.DayNumber))!;
    private static readonly PropertyInfo DayOfYear = typeof(DateOnly).GetRuntimeProperty(nameof(DateOnly.DayOfYear))!;
    private static readonly PropertyInfo DayOfWeek = typeof(DateOnly).GetRuntimeProperty(nameof(DateOnly.DayOfWeek))!;
    private static readonly PropertyInfo Month = typeof(DateOnly).GetRuntimeProperty(nameof(DateOnly.Month))!;
    private static readonly PropertyInfo Year = typeof(DateOnly).GetRuntimeProperty(nameof(DateOnly.Year))!;

    private readonly ClickHouseSqlExpressionFactory _sqlExpressionFactory;

    public ClickHouseDateOnlyMemberTranslator(ClickHouseSqlExpressionFactory sqlExpressionFactory)
    {
        _sqlExpressionFactory = sqlExpressionFactory;
    }

    public SqlExpression? Translate(SqlExpression? instance, MemberInfo member, Type returnType, IDiagnosticsLogger<DbLoggerCategory.Query> logger)
    {
        if (member == Day)
        {
            return _sqlExpressionFactory.Function(
                "toDayOfMonth",
                [instance!],
                nullable: true,
                argumentsPropagateNullability: [true],
                returnType);
        }

        if (member == DayNumber && instance is not null)
        {
            var toDaysSinceYearZero = _sqlExpressionFactory.Function(
                name: "toDaysSinceYearZero",
                arguments: [instance],
                nullable: true,
                argumentsPropagateNullability: [true],
                returnType: typeof(uint));

            var days366 = _sqlExpressionFactory.Constant(366U, typeof(uint));
            var subtracted = _sqlExpressionFactory.Subtract(toDaysSinceYearZero, days366);
            
            return _sqlExpressionFactory.ToInt32(subtracted);
        }
        
        if (member == DayOfYear)
        {
            return _sqlExpressionFactory.Function(
                name: "toDayOfYear",
                arguments: [instance!],
                nullable: true,
                argumentsPropagateNullability: [true],
                returnType);
        }

        if (member == DayOfWeek)
        {
            return _sqlExpressionFactory.Function(
                name: "toDayOfWeek",
                arguments: [instance!],
                nullable: true,
                argumentsPropagateNullability: [true],
                returnType);
        }

        if (member == Month)
        {
            return _sqlExpressionFactory.Function(
                "toMonth",
                [instance!],
                nullable: true,
                argumentsPropagateNullability: [true],
                returnType);
        }
        
        if (member == Year)
        {
            return _sqlExpressionFactory.Function(
                "toYear",
                [instance!],
                nullable: true,
                argumentsPropagateNullability: [true],
                returnType);
        }
        
        return null;
    }
}
