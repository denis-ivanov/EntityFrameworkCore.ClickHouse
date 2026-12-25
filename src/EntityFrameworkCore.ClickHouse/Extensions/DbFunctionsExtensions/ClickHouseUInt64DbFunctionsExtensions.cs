using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Numerics;

// ReSharper disable once CheckNamespace
namespace Microsoft.EntityFrameworkCore;

public static class ClickHouseUInt64DbFunctionsExtensions
{
    /// <summary>
    /// Converts an input value to a value of type <see cref="ulong"/>.
    /// Throws an exception in case of an error.
    /// </summary>
    /// <param name="expr">Expression returning a number or a string representation of a number.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <typeparam name="TNumber"></typeparam>
    /// <returns></returns>
    /// <remarks>https://clickhouse.com/docs/sql-reference/functions/type-conversion-functions#toUInt64</remarks>
    public static ulong ToUInt64<TNumber>(this DbFunctions _, TNumber expr) where TNumber : INumber<TNumber>
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt64)));
    }

    /// <summary>
    /// Converts an input value to a value of type <see cref="ulong"/>.
    /// Throws an exception in case of an error.
    /// </summary>
    /// <param name="expr">Expression returning a number or a string representation of a number.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    /// <remarks>https://clickhouse.com/docs/sql-reference/functions/type-conversion-functions#toUInt64</remarks>
    public static ulong ToUInt64(this DbFunctions _, string? expr)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt64)));
    }

    /// <summary>
    /// Like <see cref="ToUInt64"/>, this function converts an input value to a value of type <see cref="ulong"/>
    /// but returns <c>0</c> in case of an error.
    /// </summary>
    /// <param name="expr">A String representation of a number.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    public static ulong ToUInt64OrZero(this DbFunctions _, string? expr)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt64OrZero)));
    }

    /// <summary>
    /// Like <see cref="ToUInt64"/>, this function converts an input value to a value of type <see cref="ulong"/>
    /// but returns <c>null</c> in case of an error.
    /// </summary>
    /// <param name="expr">A String representation of a number.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    public static ulong? ToUInt64OrNull(this DbFunctions _, string? expr)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt64OrNull)));
    }

    /// <summary>
    /// Like <see cref="ToUInt64"/>, this function converts an input value to a value of type <see cref="ulong"/>
    /// but returns the default value in case of an error.
    /// If no default value is passed then <c>0</c> is returned in case of an error.
    /// </summary>
    /// <param name="expr"></param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    /// <remarks>https://clickhouse.com/docs/sql-reference/functions/type-conversion-functions#toUInt64ordefault</remarks>
    public static ulong ToUInt64OrDefault(this DbFunctions _, string? expr)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt64OrDefault)));
    }

    /// <summary>
    /// Like <see cref="ToUInt64"/>, this function converts an input value to a value of type <see cref="ulong"/>
    /// but returns the default value in case of an error.
    /// If no default value is passed then <c>0</c> is returned in case of an error.
    /// </summary>
    /// <param name="expr"></param>
    /// <param name="defaultValue"></param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    /// <remarks>https://clickhouse.com/docs/sql-reference/functions/type-conversion-functions#toUInt64ordefault</remarks>
    public static ulong ToUInt64OrDefault(this DbFunctions _, string? expr, ulong defaultValue)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt64OrDefault)));
    }
}
