using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;

public static class TestEnvironment
{
    static TestEnvironment()
    {
        AppContext.SetData("ClickHouse.Driver.DisableReplacingParameters", true);

        var configBuilder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables();

        Configuration = configBuilder.Build().GetSection("Test:ClickHouse");
    }

    public static IConfiguration Configuration { get; }

    public static string DefaultConnection => Configuration["DefaultConnection"]!;
}
