using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.Reflection;

namespace ClickHouse.EntityFrameworkCore.Query.Internal;

public class ClickHouseTimeOnlyMemberTranslator : IMemberTranslator
{
    private static readonly PropertyInfo Hour = typeof(TimeOnly).GetRuntimeProperty(nameof(TimeOnly.Hour))!;
    private static readonly PropertyInfo Minute = typeof(TimeOnly).GetRuntimeProperty(nameof(TimeOnly.Minute))!;
    private static readonly PropertyInfo Second = typeof(TimeOnly).GetRuntimeProperty(nameof(TimeOnly.Second))!;
    private static readonly PropertyInfo Millisecond = typeof(TimeOnly).GetRuntimeProperty(nameof(TimeOnly.Millisecond))!;
    private static readonly PropertyInfo Microsecond = typeof(TimeOnly).GetRuntimeProperty(nameof(TimeOnly.Microsecond))!;
    private static readonly PropertyInfo Nanosecond = typeof(TimeOnly).GetRuntimeProperty(nameof(TimeOnly.Nanosecond))!;

    private readonly ClickHouseSqlExpressionFactory _sqlExpressionFactory;

    public ClickHouseTimeOnlyMemberTranslator(ClickHouseSqlExpressionFactory sqlExpressionFactory)
    {
        _sqlExpressionFactory = sqlExpressionFactory;
    }

    public SqlExpression? Translate(
        SqlExpression? instance,
        MemberInfo member,
        Type returnType,
        IDiagnosticsLogger<DbLoggerCategory.Query> logger)
    {
        if (member == Hour)
        {
            var toInt64Function = _sqlExpressionFactory.ToInt64(instance!);
            
            return _sqlExpressionFactory.Function(
                "intDiv",
                [toInt64Function, _sqlExpressionFactory.Constant(3600)],
                nullable: true,
                argumentsPropagateNullability: [true, true],
                returnType);
        }

        if (member == Minute)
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

        if (member == Second)
        {
            var totalSeconds = _sqlExpressionFactory.ToInt64(instance!);

            return _sqlExpressionFactory.Function(
                "modulo",
                [totalSeconds, _sqlExpressionFactory.Constant(60)],
                nullable: true,
                argumentsPropagateNullability: [true, true],
                returnType);
        }

        if (member == Millisecond)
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

        if (member == Microsecond)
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

        if (member == Nanosecond)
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
