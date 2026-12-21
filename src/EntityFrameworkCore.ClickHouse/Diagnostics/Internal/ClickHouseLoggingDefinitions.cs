using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ClickHouse.EntityFrameworkCore.Diagnostics.Internal;

public class ClickHouseLoggingDefinitions : RelationalLoggingDefinitions
{
    public EventDefinition<string, string>? ForeignKeyCreationIgnored;
    public EventDefinition<string, string>? ForeignKeyRemovalIgnored;
}
