using EntityFrameworkCore.ClickHouse.FunctionalTests.Types;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Types;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Translations;

public class MapTranslationsClickHouseTest : IClassFixture<MapTranslationsClickHouseTest.MapQueryFixture>
{
    private readonly MapQueryFixture _fixture;

    public MapTranslationsClickHouseTest(MapQueryFixture fixture, ITestOutputHelper testOutputHelper)
    {
        _fixture = fixture;
        _fixture.TestSqlLoggerFactory.Clear();
        _fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Fact]
    public async Task Count_projects_populated_and_empty_maps()
    {
        using var context = _fixture.CreateContext();
        var result = await Maps(context).OrderBy(e => e.Id).Select(e => e.Value.Count).ToArrayAsync();
        Assert.Equal(new[] { 2, 0, 1 }, result);
        AssertSql(
            """
            SELECT cardinality(t."Value")
            FROM "TypeEntity" AS t
            ORDER BY t."Id"
            """);
    }

    [Fact]
    public async Task ContainsKey_filters_present_and_absent_keys()
    {
        using var context = _fixture.CreateContext();
        var present = await Maps(context).Where(e => e.Value.ContainsKey("alpha")).Select(e => e.Id).ToArrayAsync();
        var absent = await Maps(context).Where(e => e.Value.ContainsKey("missing")).Select(e => e.Id).ToArrayAsync();
        Assert.Equal(new[] { 1 }, present);
        Assert.Empty(absent);
        AssertSql(
            """
            SELECT t."Id"
            FROM "TypeEntity" AS t
            WHERE mapContainsKey(t."Value", 'alpha')
            """,
            """
            SELECT t."Id"
            FROM "TypeEntity" AS t
            WHERE mapContainsKey(t."Value", 'missing')
            """);
    }

    [Fact]
    public async Task ContainsValue_filters_present_and_absent_values()
    {
        using var context = _fixture.CreateContext();
        var present = await Maps(context).Where(e => e.Value.ContainsValue(20)).Select(e => e.Id).ToArrayAsync();
        var absent = await Maps(context).Where(e => e.Value.ContainsValue(99)).Select(e => e.Id).ToArrayAsync();
        Assert.Equal(new[] { 1, 3 }, present.OrderBy(id => id));
        Assert.Empty(absent);
        AssertSql(
            """
            SELECT t."Id"
            FROM "TypeEntity" AS t
            WHERE mapContainsValue(t."Value", 20)
            """,
            """
            SELECT t."Id"
            FROM "TypeEntity" AS t
            WHERE mapContainsValue(t."Value", 99)
            """);
    }

    [Fact]
    public async Task ContainsKey_and_ContainsValue_use_captured_parameters()
    {
        using var context = _fixture.CreateContext();
        var key = "alpha";
        var value = 20;
        var keys = Maps(context).Where(e => e.Value.ContainsKey(key)).Select(e => e.Id);
        var values = Maps(context).Where(e => e.Value.ContainsValue(value)).OrderBy(e => e.Id).Select(e => e.Id);

        Assert.Equal(new[] { 1 }, await keys.ToArrayAsync());
        key = "gamma";
        Assert.Equal(new[] { 3 }, await keys.ToArrayAsync());
        Assert.Equal(new[] { 1, 3 }, await values.ToArrayAsync());
        value = 99;
        Assert.Empty(await values.ToArrayAsync());

        AssertSql(
            """
            key='alpha'

            SELECT t."Id"
            FROM "TypeEntity" AS t
            WHERE mapContainsKey(t."Value", {key:String})
            """,
            """
            key='gamma'

            SELECT t."Id"
            FROM "TypeEntity" AS t
            WHERE mapContainsKey(t."Value", {key:String})
            """,
            """
            value='20'

            SELECT t."Id"
            FROM "TypeEntity" AS t
            WHERE mapContainsValue(t."Value", {value:Int32})
            ORDER BY t."Id"
            """,
            """
            value='99'

            SELECT t."Id"
            FROM "TypeEntity" AS t
            WHERE mapContainsValue(t."Value", {value:Int32})
            ORDER BY t."Id"
            """);
    }

    [Fact]
    public async Task Keys_ToArray_projects_populated_and_empty_maps()
    {
        using var context = _fixture.CreateContext();
        var result = await Maps(context).OrderBy(e => e.Id).Select(e => e.Value.Keys.ToArray()).ToArrayAsync();
        Assert.Collection(result,
            keys => Assert.Equal(new[] { "alpha", "beta" }, keys.OrderBy(x => x)),
            keys => Assert.Empty(keys),
            keys => Assert.Equal(new[] { "gamma" }, keys));
        AssertSql(
            """
            SELECT mapKeys(t."Value")
            FROM "TypeEntity" AS t
            ORDER BY t."Id"
            """);
    }

    [Fact]
    public async Task Keys_ToList_projects_populated_and_empty_maps()
    {
        using var context = _fixture.CreateContext();
        var result = await Maps(context).OrderBy(e => e.Id).Select(e => e.Value.Keys.ToList()).ToArrayAsync();
        Assert.Collection(result,
            keys => Assert.Equal(new[] { "alpha", "beta" }, keys.OrderBy(x => x)),
            keys => Assert.Empty(keys),
            keys => Assert.Equal(new[] { "gamma" }, keys));
        AssertSql(
            """
            SELECT mapKeys(t."Value")
            FROM "TypeEntity" AS t
            ORDER BY t."Id"
            """);
    }

    [Fact]
    public async Task Values_ToArray_projects_populated_and_empty_maps()
    {
        using var context = _fixture.CreateContext();
        var result = await Maps(context).OrderBy(e => e.Id).Select(e => e.Value.Values.ToArray()).ToArrayAsync();
        Assert.Collection(result,
            values => Assert.Equal(new[] { 10, 20 }, values.OrderBy(x => x)),
            values => Assert.Empty(values),
            values => Assert.Equal(new[] { 20 }, values));
        AssertSql(
            """
            SELECT mapValues(t."Value")
            FROM "TypeEntity" AS t
            ORDER BY t."Id"
            """);
    }

    [Fact]
    public async Task Values_ToList_projects_populated_and_empty_maps()
    {
        using var context = _fixture.CreateContext();
        var result = await Maps(context).OrderBy(e => e.Id).Select(e => e.Value.Values.ToList()).ToArrayAsync();
        Assert.Collection(result,
            values => Assert.Equal(new[] { 10, 20 }, values.OrderBy(x => x)),
            values => Assert.Empty(values),
            values => Assert.Equal(new[] { 20 }, values));
        AssertSql(
            """
            SELECT mapValues(t."Value")
            FROM "TypeEntity" AS t
            ORDER BY t."Id"
            """);
    }

    private static IQueryable<TypeEntity<Dictionary<string, int>>> Maps(DbContext context)
        => context.Set<TypeEntity<Dictionary<string, int>>>();

    private void AssertSql(params string[] expected)
        => _fixture.TestSqlLoggerFactory.AssertBaseline(expected);

    public class MapQueryFixture : ClickHouseMapTypeTest.MapFixture
    {
        protected override string StoreName => nameof(MapTranslationsClickHouseTest);
        protected override async Task SeedAsync(DbContext context)
        {
            await base.SeedAsync(context);
            context.Add(new TypeEntity<Dictionary<string, int>>
            {
                Id = 3,
                Value = new() { ["gamma"] = 20 },
                OtherValue = new(),
#if NET11_0_OR_GREATER
                ArrayValue = [],
#endif
            });
            await context.SaveChangesAsync();
        }
    }
}
