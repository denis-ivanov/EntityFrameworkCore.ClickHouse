using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Net;
using System.Net.Sockets;

namespace ClickHouse.EntityFrameworkCore.Storage.Internal.Mapping;

internal sealed class ClickHouseIPAddressComparer : ValueComparer<IPAddress>
{
    public static ClickHouseIPAddressComparer Instance { get; } = new();

    private ClickHouseIPAddressComparer()
        : base(
            (left, right) => object.Equals(left, right),
            address => address.GetHashCode(),
            address => Snapshot(address))
    {
    }

    private static IPAddress Snapshot(IPAddress address)
        => address.AddressFamily == AddressFamily.InterNetworkV6
            ? new IPAddress(address.GetAddressBytes(), address.ScopeId)
            : new IPAddress(address.GetAddressBytes());
}
