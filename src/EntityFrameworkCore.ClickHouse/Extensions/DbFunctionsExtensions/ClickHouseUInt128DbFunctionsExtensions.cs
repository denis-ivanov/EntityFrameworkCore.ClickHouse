using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Numerics;

// ReSharper disable once CheckNamespace
namespace Microsoft.EntityFrameworkCore;

public static class ClickHouseUInt128DbFunctionsExtensions
{
    /// <summary>
    /// Converts an input value to a value of type <see cref="UInt128"/>.
    /// Throws an exception in case of an error.
    /// </summary>
    /// <param name="expr">Expression returning a number or a string representation of a number.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <typeparam name="TNumber"></typeparam>
    /// <returns></returns>
    /// <remarks>https://clickhouse.com/docs/sql-reference/functions/type-conversion-functions#toUInt128</remarks>
    public static UInt128 ToUInt128<TNumber>(this DbFunctions _, TNumber expr) where TNumber : INumber<TNumber>
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt128)));
    }

    /// <summary>
    /// Converts an input value to a value of type <see cref="UInt128"/>.
    /// Throws an exception in case of an error.
    /// </summary>
    /// <param name="expr">Expression returning a number or a string representation of a number.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    /// <remarks>https://clickhouse.com/docs/sql-reference/functions/type-conversion-functions#toUInt128</remarks>
    public static UInt128 ToUInt128(this DbFunctions _, string? expr)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt128)));
    }

    /// <summary>
    /// Like <see cref="ToUInt128"/>, this function converts an input value to a value of type <see cref="UInt128"/>
    /// but returns <c>0</c> in case of an error.
    /// </summary>
    /// <param name="expr">A String representation of a number.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    public static UInt128 ToUInt128OrZero(this DbFunctions _, string? expr)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt128OrZero)));
    }

    /// <summary>
    /// Like <see cref="ToUInt128"/>, this function converts an input value to a value of type <see cref="UInt128"/>
    /// but returns <c>null</c> in case of an error.
    /// </summary>
    /// <param name="expr">A String representation of a number.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    public static UInt128? ToUInt128OrNull(this DbFunctions _, string? expr)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt128OrNull)));
    }

    /// <summary>
    /// Like <see cref="ToUInt128"/>, this function converts an input value to a value of type <see cref="UInt128"/>
    /// but returns the default value in case of an error.
    /// If no default value is passed then <c>0</c> is returned in case of an error.
    /// </summary>
    /// <param name="expr"></param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    /// <remarks>https://clickhouse.com/docs/sql-reference/functions/type-conversion-functions#toUInt128ordefault</remarks>
    public static UInt128 ToUInt128OrDefault(this DbFunctions _, string? expr)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt128OrDefault)));
    }

    /// <summary>
    /// Like <see cref="ToUInt128"/>, this function converts an input value to a value of type <see cref="UInt128"/>
    /// but returns the default value in case of an error.
    /// If no default value is passed then <c>0</c> is returned in case of an error.
    /// </summary>
    /// <param name="expr"></param>
    /// <param name="defaultValue"></param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    /// <remarks>https://clickhouse.com/docs/sql-reference/functions/type-conversion-functions#toUInt128ordefault</remarks>
    public static UInt128 ToUInt128OrDefault(this DbFunctions _, string? expr, UInt128 defaultValue)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt128OrDefault)));
    }
}
