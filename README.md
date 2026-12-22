![logo](https://raw.githubusercontent.com/denis-ivanov/EntityFrameworkCore.ClickHouse/master/Logo.png)

# ClickHouse provider for Entity Framework Core

[![GitHub Tag](https://img.shields.io/github/tag/denis-ivanov/EntityFrameworkCore.ClickHouse.svg?style=flat-square)](https://github.com/denis-ivanov/EntityFrameworkCore.ClickHouse/releases)
[![NuGet Count](https://img.shields.io/nuget/dt/EntityFrameworkCore.ClickHouse.svg?style=flat-square)](https://www.nuget.org/packages/EntityFrameworkCore.ClickHouse/)
[![Issues Open](https://img.shields.io/github/issues/denis-ivanov/EntityFrameworkCore.ClickHouse.svg?style=flat-square)](https://github.com/denis-ivanov/EntityFrameworkCore.ClickHouse/issues)
[![Code Coverage](https://codecov.io/gh/denis-ivanov/EntityFrameworkCore.ClickHouse/graph/badge.svg)](https://app.codecov.io/gh/denis-ivanov/EntityFrameworkCore.ClickHouse)

## Framework compatibility

| Application target | Entity Framework Core |
| --- | --- |
| .NET 10 (net10.0) | 10.x |
| .NET 11 (net11.0) | 11.x |

Use the EF Core major version that matches your application's target framework.

Building the solution requires the .NET 11 SDK. Running tests for both targets also requires the .NET 10 runtime.

# Quick start

1. Create console app
2. Install the necessary packages

```
dotnet add package EntityFrameworkCore.ClickHouse
dotnet add package Spectre.Console.Cli
```

```csharp
class MyFirstTable
{
    public uint UserId { get; set; }

    public string Message { get; set; }

    public DateTime Timestamp { get; set; }

    public float Metric { get; set; }
}

class QuickStartDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        optionsBuilder.UseClickHouse("Host=localhost;Protocol=http;Port=8123;Database=QuickStart");
    }

    public DbSet<MyFirstTable> MyFirstTable { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entityTypeBuilder = modelBuilder.Entity<MyFirstTable>();

        entityTypeBuilder.Property(e => e.UserId).HasColumnName("user_id");
        entityTypeBuilder.Property(e => e.Message).HasColumnName("message");
        entityTypeBuilder.Property(e => e.Timestamp).HasColumnName("timestamp");
        entityTypeBuilder.Property(e => e.Metric).HasColumnName("metric");

        entityTypeBuilder.HasKey(e => new { e.UserId, e.Timestamp });

        entityTypeBuilder.ToTable("my_first_table", table => table
            .HasMergeTreeEngine()
            .WithPrimaryKey("user_id", "timestamp"));
    }
}

class Program
{
    static async Task Main(string[] args)
    {
        await using var context = new QuickStartDbContext();
        await context.Database.EnsureCreatedAsync();

        await context.MyFirstTable.AddRangeAsync(
            new MyFirstTable
            {
                UserId = 101,
                Message = "Hello, ClickHouse!",
                Timestamp = DateTime.Now,
                Metric = -1f
            },
            new MyFirstTable
            {
                UserId = 102,
                Message = "Insert a lot of rows per batch",
                Timestamp = DateTime.Now.AddDays(-1),
                Metric = 1.41421f
            },
            new MyFirstTable
            {
                UserId = 102,
                Message = "Sort your data based on your commonly-used queries",
                Timestamp = DateTime.Today,
                Metric = 2.718f
            },
            new MyFirstTable
            {
                UserId = 101,
                Message = "Granules are the smallest chunks of data read",
                Timestamp = DateTime.Now.AddSeconds(5),
                Metric = 3.14159f
            });

        await context.SaveChangesAsync();

        var data = context.MyFirstTable.OrderBy(e => e.Timestamp).ToArray();

        var table = new Table()
            .AddColumns(
                new TableColumn("user_id").RightAligned(),
                new TableColumn("message").LeftAligned(),
                new TableColumn("timestamp").RightAligned(),
                new TableColumn("metric").RightAligned());

        Array.ForEach(data, d => table.AddRow(
            d.UserId.ToString(),
            d.Message,
            d.Timestamp.ToString(CultureInfo.InvariantCulture),
            d.Metric.ToString(CultureInfo.InvariantCulture)));

        AnsiConsole.Write(table);
    }
}
```

```
┌─────────┬────────────────────────────────────────────────────┬─────────────────────┬─────────┐
│ user_id │ message                                            │           timestamp │  metric │
├─────────┼────────────────────────────────────────────────────┼─────────────────────┼─────────┤
│     102 │ Insert a lot of rows per batch                     │ 04/29/2024 21:05:26 │ 1.41421 │
│     102 │ Sort your data based on your commonly-used queries │ 04/30/2024 00:00:00 │   2.718 │
│     101 │ Hello, ClickHouse!                                 │ 04/30/2024 21:05:26 │      -1 │
│     101 │ Granules are the smallest chunks of data read      │ 04/30/2024 21:05:31 │ 3.14159 │
└─────────┴────────────────────────────────────────────────────┴─────────────────────┴─────────┘
```

## Mapping a Variant column

Declare the property as `object?` (or `dynamic?`) and specify all the ClickHouse alternatives with `HasColumnType`. EF Core cannot infer them from `object` alone.

```csharp
public class Data
{
    public int Id { get; set; }
    public object? Value { get; set; }
}

// In OnModelCreating
modelBuilder.Entity<Data>()
    .Property(row => row.Value)
    .HasColumnType("Variant(Int32, String, Array(Int32))");
```

In this example, each row can hold an `int`, a `string`, an `int[]`, or `null`. [ClickHouse Variant](https://clickhouse.com/docs/reference/data-types/variant) already allows nulls, so use the type directly without wrapping it in `Nullable(...)`.

Use `object.Equals(row.Value, "42")` in a LINQ filter to match the string `"42"` separately from the integer `42`.

## Mapping IP addresses

`System.Net.IPAddress` defaults to ClickHouse `IPv6`. Configure IPv4 properties explicitly:

```csharp
modelBuilder.Entity<Data>().Property(row => row.Address).HasColumnType("IPv4");
```

Values must match the configured address family; IPv6 scope IDs are not supported.

## Querying dotted columns and tuple subcolumns

For an existing ClickHouse table that exposes `ResourceAttributes.ServiceName` as a dotted column or a named `Tuple` subcolumn, configure the full name on the scalar member of the EF Core complex property.

```csharp
modelBuilder.Entity<OtelTrace>()
    .HasNoKey()
    .ToTable("otel_traces", table => table.ExcludeFromMigrations())
    .ComplexProperty(trace => trace.ResourceAttributes, attributes =>
        attributes.Property(value => value.ServiceName)
            .HasColumnName("ResourceAttributes.ServiceName"));
```

You can then use `trace.ResourceAttributes.ServiceName` in LINQ projections and filters.
`HasColumnName("ServiceName")` targets a column named `ServiceName` on the table.
