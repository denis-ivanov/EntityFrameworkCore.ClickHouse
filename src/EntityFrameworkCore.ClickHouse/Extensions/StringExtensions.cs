using System;

namespace ClickHouse.EntityFrameworkCore.Extensions;

internal static class StringExtensions
{
    private const string Json = nameof(Json);
    private const string VariantPrefix = "Variant(";

    internal static string? GetNullableType(this string? type)
    {
        return type.IsJson() || type.IsVariant()
            || type?.StartsWith("Nullable(", StringComparison.OrdinalIgnoreCase) == true
            || type?.StartsWith("Array(", StringComparison.OrdinalIgnoreCase) == true
            || type?.StartsWith("Map(", StringComparison.OrdinalIgnoreCase) == true
            ? type
            : $"Nullable({type})";
    }

    internal static bool IsVariant(this string? type)
        => type?.StartsWith(VariantPrefix, StringComparison.OrdinalIgnoreCase) == true
            && type.EndsWith(')')
            && !type.AsSpan()[VariantPrefix.Length..^1].IsWhiteSpace();

    private static bool IsJson(this string? type) => Json.Equals(type, StringComparison.InvariantCultureIgnoreCase);
}
