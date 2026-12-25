using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace ClickHouse.EntityFrameworkCore.Query.Internal;

public class ClickHouseDateOnlyMethodTranslator : IMethodCallTranslator
{
    private static readonly MethodInfo AddDays = typeof(DateOnly).GetRuntimeMethod(nameof(DateOnly.AddDays), [typeof(int)])!;
    private static readonly MethodInfo AddMonths = typeof(DateOnly).GetRuntimeMethod(nameof(DateOnly.AddMonths), [typeof(int)])!;
    private static readonly MethodInfo AddYears = typeof(DateOnly).GetRuntimeMethod(nameof(DateOnly.AddYears), [typeof(int)])!;
    private static readonly MethodInfo FromDateTime = typeof(DateOnly).GetRuntimeMethod(nameof(DateOnly.FromDateTime), [typeof(DateTime)])!;
    private static readonly MethodInfo ToDateTime = typeof(DateOnly).GetRuntimeMethod(nameof(DateOnly.ToDateTime), [typeof(TimeOnly)])!;

    private static readonly Type DateFunctions = typeof(ClickHouseDateDbFunctionsExtensions);

    private readonly ClickHouseSqlExpressionFactory _sqlExpressionFactory;
    private readonly IRelationalTypeMappingSource _typeMappings;

    public ClickHouseDateOnlyMethodTranslator(ClickHouseSqlExpressionFactory sqlExpressionFactory, IRelationalTypeMappingSource typeMappings)
    {
        _sqlExpressionFactory = sqlExpressionFactory;
        _typeMappings = typeMappings;
    }

    public SqlExpression? Translate(
        SqlExpression? instance,
        MethodInfo method,
        IReadOnlyList<SqlExpression> arguments,
        IDiagnosticsLogger<DbLoggerCategory.Query> logger)
    {
        if (method == AddDays && instance is not null)
        {
            return _sqlExpressionFactory.Function(
                name: "addDays",
                arguments: [instance!, arguments[0]],
                nullable: true,
                argumentsPropagateNullability: [true, true],
                returnType: method.ReturnType,
                typeMapping: instance.TypeMapping);
        }

        if (method == AddMonths && instance is not null)
        {
            return _sqlExpressionFactory.Function(
                name: "addMonths",
                arguments: [instance, arguments[0]],
                nullable: true,
                argumentsPropagateNullability: [true, true],
                returnType: method.ReturnType,
                typeMapping: instance.TypeMapping);
        }
        
        if (method == AddYears && instance is not null)
        {
            return _sqlExpressionFactory.Function(
                name: "addYears",
                arguments: [instance, arguments[0]],
                nullable: true,
                argumentsPropagateNullability: [true, true],
                method.ReturnType,
                typeMapping: instance.TypeMapping);
        }

        if (method == FromDateTime)
        {
            return _sqlExpressionFactory.Function(
                name: "toDate32",
                arguments: [arguments[0]],
                nullable: true,
                argumentsPropagateNullability: [true],
                returnType: method.ReturnType);
        }

        if (method == ToDateTime && instance is not null)
        {
            var dateOnlyExpression = instance;
            var timeOnlyExpression = arguments[0];
            SqlExpression? totalNanosecondsExpression = null;

            if (timeOnlyExpression is SqlConstantExpression { Value: TimeOnly constantTime })
            {
                totalNanosecondsExpression = _sqlExpressionFactory.Constant(
                    constantTime.Ticks * 100L,
                    typeof(long),
                    _typeMappings.FindMapping(typeof(long)));
            }
            else
            {
                switch (timeOnlyExpression.TypeMapping?.StoreTypeNameBase)
                {
                    case "Time":
                        totalNanosecondsExpression = _sqlExpressionFactory.Multiply(
                            _sqlExpressionFactory.ToInt64(timeOnlyExpression),
                            _sqlExpressionFactory.Constant(1000000000L, typeof(long)));
                        break;

                    case "Time64":
                        var floatSeconds = _sqlExpressionFactory.ToFloat64(timeOnlyExpression);

                        var nanosFloat = _sqlExpressionFactory.Multiply(
                            floatSeconds,
                            _sqlExpressionFactory.Constant(1000000000.0, typeof(double)));

                        totalNanosecondsExpression = _sqlExpressionFactory.ToInt64(nanosFloat);
                        break;

                    default:
                        return null;
                }
            }

            return _sqlExpressionFactory.AddNanoseconds(
                _sqlExpressionFactory.ToDateTime64(dateOnlyExpression, 7),
                totalNanosecondsExpression);
        }

        return method.Name switch
        {
            nameof(DateOnly.FromDateTime) when method.DeclaringType == typeof(DateOnly) => _sqlExpressionFactory.ToDate(arguments[0]),
            nameof(ClickHouseDateDbFunctionsExtensions.ToDate) when method.DeclaringType == DateFunctions
                => arguments.Count == 2
                    ? _sqlExpressionFactory.ToDate(arguments[1])
                    : _sqlExpressionFactory.ToDate(arguments[1], arguments[2]),
            nameof(ClickHouseDateDbFunctionsExtensions.ToDateOrZero) when method.DeclaringType == DateFunctions
                => _sqlExpressionFactory.ToDateOrZero(arguments[1]),
            nameof(ClickHouseDateDbFunctionsExtensions.ToDateOrNull) when method.DeclaringType == DateFunctions
                => _sqlExpressionFactory.ToDateOrNull(arguments[1]),
            nameof(ClickHouseDateDbFunctionsExtensions.ToDateOrDefault) when method.DeclaringType == DateFunctions
                => arguments.Count == 2
                    ? _sqlExpressionFactory.ToDateOrDefault(arguments[1])
                    : _sqlExpressionFactory.ToDateOrDefault(arguments[1], arguments[2]),
            _ => null
        };
    }
}
