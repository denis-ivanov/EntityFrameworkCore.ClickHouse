using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace ClickHouse.EntityFrameworkCore.Query.Internal;

public class ClickHouseTimeOnlyMethodTranslator : IMethodCallTranslator
{
    private static readonly MethodInfo AddHours = typeof(TimeOnly).GetRuntimeMethod(nameof(TimeOnly.AddHours), [typeof(double)])!;
    private static readonly MethodInfo AddMinutes = typeof(TimeOnly).GetRuntimeMethod(nameof(TimeOnly.AddMinutes), [typeof(double)])!;
    private static readonly MethodInfo AddTimeSpan = typeof(TimeOnly).GetRuntimeMethod(nameof(TimeOnly.Add), [typeof(TimeSpan)])!;
    private static readonly MethodInfo FromDateTime = typeof(TimeOnly).GetRuntimeMethod(nameof(TimeOnly.FromDateTime), [typeof(DateTime)])!;
    private static readonly MethodInfo FromTimeSpan = typeof(TimeOnly).GetRuntimeMethod(nameof(TimeOnly.FromTimeSpan), [typeof(TimeSpan)])!;
    private static readonly MethodInfo IsBetween = typeof(TimeOnly).GetRuntimeMethod(nameof(TimeOnly.IsBetween), [typeof(TimeOnly), typeof(TimeOnly)])!;
    
    private readonly ISqlExpressionFactory _sqlExpressionFactory;

    public ClickHouseTimeOnlyMethodTranslator(ISqlExpressionFactory sqlExpressionFactory)
    {
        _sqlExpressionFactory = sqlExpressionFactory;
    }

    public SqlExpression? Translate(
        SqlExpression? instance,
        MethodInfo method,
        IReadOnlyList<SqlExpression> arguments,
        IDiagnosticsLogger<DbLoggerCategory.Query> logger)
    {
        if (method == AddHours && instance is not null)
        {
            return _sqlExpressionFactory.Function(
                name: "addHours",
                arguments: [instance!, arguments[0]],
                nullable: true,
                argumentsPropagateNullability: [true, true],
                returnType: method.ReturnType,
                typeMapping: instance.TypeMapping);
        }

        if (method == AddMinutes)
        {
            return _sqlExpressionFactory.Function(
                "addMinutes",
                [instance!, arguments[0]],
                nullable: true,
                argumentsPropagateNullability: [true, true],
                method.ReturnType);
        }

        if (method == AddTimeSpan)
        {
            var timeDecimal = _sqlExpressionFactory.Function(
                "toDecimal64",
                [instance!, _sqlExpressionFactory.Constant(9)],
                nullable: true,
                argumentsPropagateNullability: [true, false],
                returnType: typeof(decimal));

            SqlExpression spanSeconds;
            if (arguments[0] is SqlConstantExpression { Value: TimeSpan ts })
            {
                spanSeconds = _sqlExpressionFactory.Constant((decimal)ts.TotalSeconds);
            }
            else
            {
                var spanAsTime64 = _sqlExpressionFactory.Function(
                    "toTime64",
                    [arguments[0], _sqlExpressionFactory.Constant(9)],
                    nullable: true,
                    argumentsPropagateNullability: [true, false],
                    returnType: typeof(TimeSpan));

                spanSeconds = _sqlExpressionFactory.Function(
                    "toDecimal64",
                    [spanAsTime64, _sqlExpressionFactory.Constant(9)],
                    nullable: true,
                    argumentsPropagateNullability: [true, false],
                    returnType: typeof(decimal));
            }

            var sum = _sqlExpressionFactory.Add(timeDecimal, spanSeconds);

            return _sqlExpressionFactory.Function(
                "toTime64",
                [sum, _sqlExpressionFactory.Constant(9)],
                nullable: true,
                argumentsPropagateNullability: [true, false],
                method.ReturnType);
        }

        if (method == FromDateTime)
        {
            return _sqlExpressionFactory.Function(
                "toTime64",
                [arguments[0], _sqlExpressionFactory.Constant(9)],
                nullable: true,
                argumentsPropagateNullability: [true, false],
                method.ReturnType);
        }

        if (method == FromTimeSpan)
        {
            return _sqlExpressionFactory.Function(
                "toTime64",
                [arguments[0], _sqlExpressionFactory.Constant(9)],
                nullable: true,
                argumentsPropagateNullability: [true, false],
                method.ReturnType);
        }
        
        if (method == IsBetween)
        {
            var greaterThanOrEqual = _sqlExpressionFactory.GreaterThanOrEqual(instance!, arguments[0]);
            var lessThanOrEqual = _sqlExpressionFactory.LessThanOrEqual(instance!, arguments[1]);

            return _sqlExpressionFactory.AndAlso(greaterThanOrEqual, lessThanOrEqual);
        }
        
        return null;
    }
}
