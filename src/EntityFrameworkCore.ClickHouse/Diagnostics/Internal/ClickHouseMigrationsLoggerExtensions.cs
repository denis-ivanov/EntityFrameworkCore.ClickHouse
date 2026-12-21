using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace ClickHouse.EntityFrameworkCore.Diagnostics.Internal;

internal static class ClickHouseMigrationsLoggerExtensions
{
    public static void ForeignKeyCreationIgnored(
        this IDiagnosticsLogger<DbLoggerCategory.Migrations> diagnostics, string table, string name)
        => LogForeignKeyIgnored(diagnostics, table, name, creation: true);

    public static void ForeignKeyRemovalIgnored(
        this IDiagnosticsLogger<DbLoggerCategory.Migrations> diagnostics, string table, string name)
        => LogForeignKeyIgnored(diagnostics, table, name, creation: false);

    private static void LogForeignKeyIgnored(
        IDiagnosticsLogger<DbLoggerCategory.Migrations> diagnostics, string table, string name, bool creation)
    {
        var definitions = (ClickHouseLoggingDefinitions)diagnostics.Definitions;
        var eventId = creation ? ClickHouseEventId.ForeignKeyCreationIgnored : ClickHouseEventId.ForeignKeyRemovalIgnored;
        var definition = creation
            ? definitions.ForeignKeyCreationIgnored ??= CreateDefinition(diagnostics, eventId, true)
            : definitions.ForeignKeyRemovalIgnored ??= CreateDefinition(diagnostics, eventId, false);

        if (diagnostics.ShouldLog(definition))
        {
            definition.Log(diagnostics, name, table);
        }

        if (diagnostics.NeedsEventData(definition, out var diagnosticSourceEnabled, out var simpleLogEnabled))
        {
            var eventData = new ForeignKeyIgnoredEventData(definition, name, table);
            diagnostics.DispatchEventData(definition, eventData, diagnosticSourceEnabled, simpleLogEnabled);
        }
    }

    private static EventDefinition<string, string> CreateDefinition(
        IDiagnosticsLogger diagnostics, EventId eventId, bool creation)
        => new(
            diagnostics.Options,
            eventId,
            LogLevel.Warning,
            $"ClickHouseEventId.{(creation ? nameof(ClickHouseEventId.ForeignKeyCreationIgnored) : nameof(ClickHouseEventId.ForeignKeyRemovalIgnored))}",
            level => LoggerMessage.Define<string, string>(
                level, eventId, creation
                    ? "Creation of foreign key '{ForeignKey}' on table '{Table}' was ignored because ClickHouse does not support foreign keys."
                    : "Removal of foreign key '{ForeignKey}' on table '{Table}' was ignored because ClickHouse does not support foreign keys."));

    private sealed class ForeignKeyIgnoredEventData(EventDefinition<string, string> definition, string name, string table)
        : EventData(definition, static (eventDefinition, eventData) =>
        {
            var data = (ForeignKeyIgnoredEventData)eventData;
            return ((EventDefinition<string, string>)eventDefinition).GenerateMessage(data.Name, data.Table);
        })
    {
        public string Name { get; } = name;
        public string Table { get; } = table;
    }
}
