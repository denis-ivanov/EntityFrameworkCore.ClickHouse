using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace ClickHouse.EntityFrameworkCore.Diagnostics;

public static class ClickHouseEventId
{
    public static readonly EventId ForeignKeyCreationIgnored = new(
        CoreEventId.ProviderBaseId, "Microsoft.EntityFrameworkCore.Migrations.ClickHouse.ForeignKeyCreationIgnored");

    public static readonly EventId ForeignKeyRemovalIgnored = new(
        CoreEventId.ProviderBaseId + 1, "Microsoft.EntityFrameworkCore.Migrations.ClickHouse.ForeignKeyRemovalIgnored");
}
