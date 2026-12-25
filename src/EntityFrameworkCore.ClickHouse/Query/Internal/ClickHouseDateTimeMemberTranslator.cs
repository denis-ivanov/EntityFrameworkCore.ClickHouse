using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace ClickHouse.EntityFrameworkCore.Query.Internal;

public class ClickHouseDateTimeMemberTranslator : IMemberTranslator
{
    private static readonly Dictionary<MemberInfo, Tuple<string, bool>> Members = new()
    {
        { typeof(DateTime).GetRuntimeProperty(nameof(DateTime.Year))!, Tuple.Create("toYear", true) },
        { typeof(DateTime).GetRuntimeProperty(nameof(DateTime.Month))!, Tuple.Create("toMonth", true) },
        { typeof(DateTime).GetRuntimeProperty(nameof(DateTime.Day))!, Tuple.Create("toDayOfMonth", true) },
        { typeof(DateTime).GetRuntimeProperty(nameof(DateTime.Hour))!, Tuple.Create("toHour", true) },
        { typeof(DateTime).GetRuntimeProperty(nameof(DateTime.DayOfYear))!, Tuple.Create("toDayOfYear", true) },
        { typeof(DateTime).GetRuntimeProperty(nameof(DateTime.Minute))!, Tuple.Create("toMinute", true) },
        { typeof(DateTime).GetRuntimeProperty(nameof(DateTime.Second))!, Tuple.Create("toSecond", true) },
        { typeof(DateTime).GetRuntimeProperty(nameof(DateTime.Millisecond))!, Tuple.Create("toMillisecond", true) },
        { typeof(DateTime).GetRuntimeProperty(nameof(DateTime.DayOfWeek))!, Tuple.Create("toDayOfWeek", false) },
    };

    private static readonly Dictionary<PropertyInfo, string> ClassMembers = new()
    {
        { typeof(DateTime).GetRuntimeProperty(nameof(DateTime.UtcNow))!, "UTCTimestamp" },
        { typeof(DateTime).GetRuntimeProperty(nameof(DateTime.Today))!, "today" }
    };

    private static readonly PropertyInfo Ticks = typeof(DateTime).GetRuntimeProperty(nameof(DateTime.Ticks))!;
    private static readonly PropertyInfo Date = typeof(DateTime).GetRuntimeProperty(nameof(DateTime.Date))!;
    private static readonly PropertyInfo TimeOfDay = typeof(DateTime).GetRuntimeProperty(nameof(DateTime.TimeOfDay))!;
    private static readonly PropertyInfo Now = typeof(DateTime).GetRuntimeProperty(nameof(DateTime.Now))!;

    private readonly ClickHouseSqlExpressionFactory _sqlExpressionFactory;

    public ClickHouseDateTimeMemberTranslator(ClickHouseSqlExpressionFactory sqlExpressionFactory)
    {
        _sqlExpressionFactory = sqlExpressionFactory;
    }

    public SqlExpression? Translate(
        SqlExpression? instance,
        MemberInfo member,
        Type returnType,
        IDiagnosticsLogger<DbLoggerCategory.Query> logger)
    {
        if (Members.TryGetValue(member, out var function))
        {
            var expression = _sqlExpressionFactory.Function(
                function.Item1,
                [instance!],
                nullable: true,
                argumentsPropagateNullability: [true],
                returnType);

            return function.Item2
                ? _sqlExpressionFactory.Convert(expression, returnType)
                : expression;
        }

        if (member.Equals(Ticks))
        {
            var unixSeconds = _sqlExpressionFactory.Function(
                "toUnixTimestamp",
                [instance!],
                nullable: true,
                argumentsPropagateNullability: [true],
                typeof(long));

            var ticksFromUnix = _sqlExpressionFactory.Multiply(
                unixSeconds,
                _sqlExpressionFactory.Constant(10000000L));

            return _sqlExpressionFactory.Add(
                ticksFromUnix,
                _sqlExpressionFactory.Constant(621355968000000000L));
        }

        if (member is PropertyInfo pi && ClassMembers.TryGetValue(pi, out var f))
        {
            return _sqlExpressionFactory.Function(
                f,
                [],
                false,
                argumentsPropagateNullability: [],
                returnType: returnType);
        }

        if (member == Date)
        {
            var toDateExpression = _sqlExpressionFactory.Function(
                "toDate32",
                [instance!],
                nullable: true,
                argumentsPropagateNullability: [true],
                returnType);

            return _sqlExpressionFactory.ToDateTime64(toDateExpression, 7);
        }

        if (member == TimeOfDay && instance is not null)
        {
            var scale = _sqlExpressionFactory.Constant((byte)7, typeof(byte));
            
            return _sqlExpressionFactory.Function(
                name: "toTime64",
                arguments: [instance, scale],
                nullable: true,
                argumentsPropagateNullability: [true, true],
                returnType: typeof(TimeSpan));
        }

        if (member == Now)
        {
            return _sqlExpressionFactory.Function(
                "now64",
                [_sqlExpressionFactory.Constant((byte)7, typeof(byte))],
                nullable: false,
                argumentsPropagateNullability: [true],
                returnType);
        }

        return null;
    }
}
