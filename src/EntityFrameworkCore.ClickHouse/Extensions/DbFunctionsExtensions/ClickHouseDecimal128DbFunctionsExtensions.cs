using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.ComponentModel.DataAnnotations;
using System.Numerics;

// ReSharper disable once CheckNamespace
namespace Microsoft.EntityFrameworkCore;

public static class ClickHouseDecimal128DbFunctionsExtensions
{
    /// <summary>
    /// Converts an input value to a value of type Decimal(38, S) with scale of S. Throws an exception in case of an error.
    /// </summary>
    /// <param name="number">Expression returning a number or a string representation of a number.</param>
    /// <param name="scale">Scale parameter between 0 and 38, specifying how many digits the fractional part of a number can have.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    public static decimal ToDecimal128(this DbFunctions _, string number, [Range(0, 38)] byte scale)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToDecimal128)));
    }

    /// <summary>
    /// Converts an input value to a value of type Decimal(38, S) with scale of S. Throws an exception in case of an error.
    /// </summary>
    /// <param name="number">Expression returning a number or a string representation of a number.</param>
    /// <param name="scale">Scale parameter between 0 and 38, specifying how many digits the fractional part of a number can have.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    public static decimal ToDecimal128<TNumber>(this DbFunctions _, TNumber number, [Range(0, 38)] byte scale) where TNumber : INumber<TNumber>
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToDecimal128)));
    }

    /// <summary>
    /// Like <see cref="ToDecimal128" />, this function converts an input value to a value of type Decimal(38, S) but returns <c>0</c> in case of an error.
    /// </summary>
    /// <param name="number">A String representation of a number.</param>
    /// <param name="scale">Scale parameter between 0 and 38, specifying how many digits the fractional part of a number can have.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    public static decimal ToDecimal128OrZero(this DbFunctions _, string? number, [Range(0, 38)] byte scale)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToDecimal128OrZero)));
    }

    /// <summary>
    /// Like <see cref="ToDecimal128"/>, this function converts an input value to a value of type
    /// Nullable(Decimal(38, S)) but returns <c>null</c> in case of an error.
    /// </summary>
    /// <param name="number">A String representation of a number.</param>
    /// <param name="scale">Scale parameter between 0 and 38, specifying how many digits the fractional part of a number can have.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static decimal? ToDecimal128OrNull(this DbFunctions _, string? number, [Range(0, 38)] byte scale)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToDecimal128OrNull)));
    }

    /// <summary>
    /// Like <see cref="ToDecimal128"/>, this function converts an input value to a value of type Decimal(38, S) but returns the default value in case of an error.
    /// </summary>
    /// <param name="number">A String representation of a number.</param>
    /// <param name="scale">Scale parameter between 0 and 38, specifying how many digits the fractional part of a number can have.</param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    public static decimal ToDecimal128OrDefault(this DbFunctions _, string? number, [Range(0, 38)] byte scale)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToDecimal128OrDefault)));
    }

    /// <summary>
    /// Like <see cref="ToDecimal128"/>, this function converts an input value to a value of type Decimal(38, S) but returns the default value in case of an error.
    /// </summary>
    /// <param name="number">A String representation of a number.</param>
    /// <param name="scale">Scale parameter between 0 and 38, specifying how many digits the fractional part of a number can have.</param>
    /// <param name="defaultValue"></param>
    /// <param name="_">DbFunctions instance.</param>
    /// <returns></returns>
    public static decimal ToDecimal128OrDefault(this DbFunctions _, string? number, [Range(0, 38)] byte scale, decimal defaultValue)
    {
        throw new InvalidOperationException(CoreStrings.FunctionOnClient(nameof(ToDecimal128OrDefault)));
    }
}
