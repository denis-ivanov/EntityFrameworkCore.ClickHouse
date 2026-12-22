using ClickHouse.Driver.ADO.Parameters;
using ClickHouse.EntityFrameworkCore.Storage.Json;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Data.Common;
using System.Net;
using System.Net.Sockets;

namespace ClickHouse.EntityFrameworkCore.Storage.Internal.Mapping;

public class ClickHouseIPv6TypeMapping : RelationalTypeMapping
{
    public ClickHouseIPv6TypeMapping()
        : base(new RelationalTypeMappingParameters(
            new CoreTypeMappingParameters(typeof(IPAddress), comparer: ClickHouseIPAddressComparer.Instance,
                jsonValueReaderWriter: IPAddressReaderWriter.Instance),
            "IPv6"))
    {
    }

    protected ClickHouseIPv6TypeMapping(RelationalTypeMappingParameters parameters) : base(parameters)
    {
    }

    protected override RelationalTypeMapping Clone(RelationalTypeMappingParameters parameters)
        => new ClickHouseIPv6TypeMapping(parameters);

    protected override string GenerateNonNullSqlLiteral(object value)
    {
        var address = Validate(value);
        return $"toIPv6('{address}')";
    }

    protected override void ConfigureParameter(DbParameter parameter)
    {
        if (parameter.Value is not null and not DBNull)
        {
            Validate(parameter.Value);
        }

        ((ClickHouseDbParameter)parameter).ClickHouseType =
            parameter.Value is null or DBNull ? $"Nullable({StoreType})" : StoreType;
    }

    private static IPAddress Validate(object value)
        => value is IPAddress { AddressFamily: AddressFamily.InterNetworkV6, ScopeId: 0 } address
            ? address
            : throw new ArgumentException("Expected an IPv6 address without a scope ID.", nameof(value));
}
