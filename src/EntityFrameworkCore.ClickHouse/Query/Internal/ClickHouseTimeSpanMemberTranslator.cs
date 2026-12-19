using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.Reflection;

namespace ClickHouse.EntityFrameworkCore.Query.Internal;

public class ClickHouseTimeSpanMemberTranslator : IMemberTranslator
{
    private static readonly PropertyInfo Hours = typeof(TimeSpan).GetRuntimeProperty(nameof(TimeSpan.Hours))!;
    private static readonly PropertyInfo Minutes = typeof(TimeSpan).GetRuntimeProperty(nameof(TimeSpan.Minutes))!;
    private static readonly PropertyInfo Seconds = typeof(TimeSpan).GetRuntimeProperty(nameof(TimeSpan.Seconds))!;
    private static readonly PropertyInfo Milliseconds = typeof(TimeSpan).GetRuntimeProperty(nameof(TimeSpan.Milliseconds))!;
    private static readonly PropertyInfo Microseconds = typeof(TimeSpan).GetRuntimeProperty(nameof(TimeSpan.Microseconds))!;
    private static readonly PropertyInfo Nanoseconds = typeof(TimeSpan).GetRuntimeProperty(nameof(TimeSpan.Nanoseconds))!;
    
    private readonly ClickHouseSqlExpressionFactory _sqlExpressionFactory;

    public ClickHouseTimeSpanMemberTranslator(ClickHouseSqlExpressionFactory sqlExpressionFactory)
    {
        _sqlExpressionFactory = sqlExpressionFactory;
    }

    public SqlExpression? Translate(
        SqlExpression? instance,
        MemberInfo member,
        Type returnType,
        IDiagnosticsLogger<DbLoggerCategory.Query> logger)
    {
        if (member == Hours)
        {
            var totalSeconds = _sqlExpressionFactory.ToInt64(instance!);
            var secondsWithinDay = _sqlExpressionFactory.Modulo(totalSeconds, _sqlExpressionFactory.Constant(86400));
            
            return _sqlExpressionFactory.Function(
                "intDiv",
                [secondsWithinDay, _sqlExpressionFactory.Constant(3600)],
                nullable: true,
                argumentsPropagateNullability: [true, true],
                returnType);
        }

        if (member == Minutes)
        {
            var totalSeconds = _sqlExpressionFactory.ToInt64(instance!);
            var secondsWithinHour = _sqlExpressionFactory.Modulo(totalSeconds, _sqlExpressionFactory.Constant(3600));
            
            return _sqlExpressionFactory.Function(
                "intDiv",
                [secondsWithinHour, _sqlExpressionFactory.Constant(60)],
                nullable: true,
                argumentsPropagateNullability: [true, true],
                returnType);
        }
        
        if (member == Seconds)
        {
            var totalSeconds = _sqlExpressionFactory.ToInt64(instance!);
            var secondsWithinMinute = _sqlExpressionFactory.Modulo(totalSeconds, _sqlExpressionFactory.Constant(60));
            
            return _sqlExpressionFactory.Function(
                "intDiv",
                [secondsWithinMinute, _sqlExpressionFactory.Constant(1)],
                nullable: true,
                argumentsPropagateNullability: [true, true],
                returnType);
        }
        
        if (member == Milliseconds)
        {
            var timeString = _sqlExpressionFactory.Function(
                "toString",
                [instance!],
                nullable: true,
                argumentsPropagateNullability: [true],
                returnType: typeof(string));

            var dateTimeString = _sqlExpressionFactory.Function(
                "concat",
                [_sqlExpressionFactory.Constant("1970-01-01 "), timeString],
                nullable: true,
                argumentsPropagateNullability: [false, true],
                returnType: typeof(string));

            var dateTime64 = _sqlExpressionFactory.Function(
                "toDateTime64",
                [dateTimeString, _sqlExpressionFactory.Constant(9)],
                nullable: true,
                argumentsPropagateNullability: [true, false],
                returnType: typeof(DateTime));

            return _sqlExpressionFactory.Function(
                "toMillisecond",
                [dateTime64],
                nullable: true,
                argumentsPropagateNullability: [true],
                returnType);
        }
        
        if (member == Microseconds)
        {
            var timeString = _sqlExpressionFactory.Function(
                "toString",
                [instance!],
                nullable: true,
                argumentsPropagateNullability: [true],
                returnType: typeof(string));

            var dateTimeString = _sqlExpressionFactory.Function(
                "concat",
                [_sqlExpressionFactory.Constant("1970-01-01 "), timeString],
                nullable: true,
                argumentsPropagateNullability: [false, true],
                returnType: typeof(string));

            var dateTime64 = _sqlExpressionFactory.Function(
                "toDateTime64",
                [dateTimeString, _sqlExpressionFactory.Constant(9)],
                nullable: true,
                argumentsPropagateNullability: [true, false],
                returnType: typeof(DateTime));

            var microsecond = _sqlExpressionFactory.Function(
                "toMicrosecond",
                [dateTime64],
                nullable: true,
                argumentsPropagateNullability: [true],
                returnType);

            return _sqlExpressionFactory.Modulo(
                microsecond,
                _sqlExpressionFactory.Constant(1000));
        }
        
        if (member == Nanoseconds)
        {
            var timeString = _sqlExpressionFactory.Function(
                "toString",
                [instance!],
                nullable: true,
                argumentsPropagateNullability: [true],
                returnType: typeof(string));

            var dateTimeString = _sqlExpressionFactory.Function(
                "concat",
                [_sqlExpressionFactory.Constant("1970-01-01 "), timeString],
                nullable: true,
                argumentsPropagateNullability: [false, true],
                returnType: typeof(string));

            var dateTime64 = _sqlExpressionFactory.Function(
                "toDateTime64",
                [dateTimeString, _sqlExpressionFactory.Constant(9)],
                nullable: true,
                argumentsPropagateNullability: [true, false],
                returnType: typeof(DateTime));

            var nanosecond = _sqlExpressionFactory.Function(
                "toNanosecond",
                [dateTime64],
                nullable: true,
                argumentsPropagateNullability: [true],
                returnType);

            return _sqlExpressionFactory.Modulo(
                nanosecond,
                _sqlExpressionFactory.Constant(1000));
        }
        
        return null;
    }
}
