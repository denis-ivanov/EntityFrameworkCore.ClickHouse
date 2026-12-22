using Microsoft.EntityFrameworkCore.Storage.Json;
using System.Buffers;
using System.Linq.Expressions;
using System.Net;
using System.Reflection;
using System.Text.Json;

namespace ClickHouse.EntityFrameworkCore.Storage.Json;

public sealed class IPAddressReaderWriter : JsonValueReaderWriter<IPAddress>
{
    private static readonly PropertyInfo InstanceProperty = typeof(IPAddressReaderWriter).GetProperty(nameof(Instance))!;

    public static IPAddressReaderWriter Instance { get; } = new();

    private IPAddressReaderWriter()
    {
    }

    public override IPAddress FromJsonTyped(ref Utf8JsonReaderManager manager, object? existingObject = null)
    {
        var reader = manager.CurrentReader;
        if (reader.TokenType != JsonTokenType.String || !IPAddress.TryParse(reader.GetString(), out var address))
        {
            throw new JsonException("Expected a valid IP address string.");
        }

        return address;
    }

    public override void ToJsonTyped(Utf8JsonWriter writer, IPAddress value)
        => writer.WriteStringValue(value.ToString());

    public override Expression ConstructorExpression
        => Expression.Property(null, InstanceProperty);
}
