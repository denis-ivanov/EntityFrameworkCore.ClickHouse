namespace EntityFrameworkCore.ClickHouse.FunctionalTests;

internal static class ClickHouseSkipReasons
{
    public const string Tbd = "TBD";
    public const string ForeignKeysNotSupported = "ClickHouse does not support foreign keys";
}
