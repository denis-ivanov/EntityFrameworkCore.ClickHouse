using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Numerics;

// ReSharper disable once CheckNamespace
namespace Microsoft.EntityFrameworkCore;

public static class ClickHouseUInt16DbFunctionsExtensions
{
    /// <summary>
    /// Converts an input value to a value of type <see cref="ushort"/>.
    /// Throws an exception in case of an error.
    /// </summary>
    /// <param name="expr">Expression returning a number or a string representation of a number.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <typeparam name="TNumber"></typeparam>
    /// <returns></returns>
    /// <remarks>https://clickhouse.com/docs/sql-reference/functions/type-conversion-functions#toUInt16</remarks>
    public static ushort ToUInt16<TNumber>(this DbFunctions _, TNumber expr) where TNumber : INumber<TNumber>
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt16)));
    }

    /// <summary>
    /// Converts an input value to a value of type <see cref="ushort"/>.
    /// Throws an exception in case of an error.
    /// </summary>
    /// <param name="expr">Expression returning a number or a string representation of a number.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    /// <remarks>https://clickhouse.com/docs/sql-reference/functions/type-conversion-functions#toUInt16</remarks>
    public static ushort ToUInt16(this DbFunctions _, string? expr)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt16)));
    }

    /// <summary>
    /// Like <see cref="ToUInt16"/>, this function converts an input value to a value of type <see cref="ushort"/>
    /// but returns <c>0</c> in case of an error.
    /// </summary>
    /// <param name="expr">A String representation of a number.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    public static ushort ToUInt16OrZero(this DbFunctions _, string? expr)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt16OrZero)));
    }

    /// <summary>
    /// Like <see cref="ToUInt16"/>, this function converts an input value to a value of type <see cref="ushort"/>
    /// but returns <c>null</c> in case of an error.
    /// </summary>
    /// <param name="expr">A String representation of a number.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    public static ushort? ToUInt16OrNull(this DbFunctions _, string? expr)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt16OrNull)));
    }

    /// <summary>
    /// Like <see cref="ToUInt16"/>, this function converts an input value to a value of type <see cref="ushort"/>
    /// but returns the default value in case of an error.
    /// If no default value is passed then <c>0</c> is returned in case of an error.
    /// </summary>
    /// <param name="expr"></param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    /// <remarks>https://clickhouse.com/docs/sql-reference/functions/type-conversion-functions#toUInt16ordefault</remarks>
    public static ushort ToUInt16OrDefault(this DbFunctions _, string? expr)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt16OrDefault)));
    }

    /// <summary>
    /// Like <see cref="ToUInt16"/>, this function converts an input value to a value of type <see cref="ushort"/>
    /// but returns the default value in case of an error.
    /// If no default value is passed then <c>0</c> is returned in case of an error.
    /// </summary>
    /// <param name="expr"></param>
    /// <param name="defaultValue"></param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    /// <remarks>https://clickhouse.com/docs/sql-reference/functions/type-conversion-functions#toUInt16ordefault</remarks>
    public static ushort ToUInt16OrDefault(this DbFunctions _, string? expr, ushort defaultValue)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToUInt16OrDefault)));
    }
}
