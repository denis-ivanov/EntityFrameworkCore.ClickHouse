using ClickHouse.Driver.ADO;
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestUtilities;
using System;
using System.Linq;
using System.Runtime.CompilerServices;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests;

public class NestedDataClickHouseTest(NestedDataClickHouseTest.NestedDataFixture fixture)
    : IClassFixture<NestedDataClickHouseTest.NestedDataFixture>
{
    private const string WideFields = "A UInt32, `some label` String, C Nullable(UInt32), D UInt32, E UInt32, F UInt32, G UInt32, H Array(UInt32)";
    private static readonly Tuple<uint, uint>[] s_goals = [Tuple.Create(7u, 840u), Tuple.Create(11u, 978u)];

    [Fact]
    public void Can_round_trip_unflattened_nested()
        => RoundTrip<UnflattenedNested, Tuple<uint, uint>>("Nested(ID UInt32, CurrencyID UInt32)", s_goals);

    [Fact]
    public void Can_round_trip_an_array_of_named_tuples()
        => RoundTrip<NamedTupleArray, Tuple<uint, uint>>("Array(Tuple(ID UInt32, CurrencyID UInt32))", s_goals);

    [Fact]
    public void Can_round_trip_and_track_wide_nested_tuples()
        => RoundTrip<UnflattenedNested, ITuple>($"Nested({WideFields})", [CreateWideTuple()], AssertWideTupleTracking);

    [Fact]
    public void Can_round_trip_and_track_wide_tuple_arrays()
        => RoundTrip<NamedTupleArray, ITuple>($"Array(Tuple({WideFields}))", [CreateWideTuple()], AssertWideTupleTracking);

    [Fact]
    public void Can_round_trip_an_array_with_an_empty_tuple()
        => RoundTrip<EmptyTupleArray, ITuple>("Array(Tuple())", [new ValueTuple()], (context, visit) =>
        {
            var mapping = context.Entry(visit).Property(value => value.Goals).Metadata.GetRelationalTypeMapping();
            Assert.Equal("[tuple()]", mapping.GenerateSqlLiteral(visit.Goals));
        });

    private void RoundTrip<TModel, TTuple>(
        string storeType,
        TTuple[] goals,
        Action<VisitsContext<TModel, TTuple>, Visit<TTuple>>? verify = null)
        where TTuple : ITuple
    {
        var store = (ClickHouseTestStore)fixture.TestStore;

        using var context = new VisitsContext<TModel, TTuple>(store.AddProviderOptions(new DbContextOptionsBuilder()).Options, storeType);

        var settings = ((ClickHouseConnection)context.Database.GetDbConnection()).CustomSettings;
        settings["flatten_nested"] = "0";
        settings["mutations_sync"] = "1";

        store.ExecuteNonQuery($"CREATE TABLE visits (CounterID UInt32, Goals {storeType}) ENGINE = MergeTree ORDER BY CounterID");

        try
        {
            context.AddRange(new Visit<TTuple> { CounterId = 1, Goals = goals }, new Visit<TTuple> { CounterId = 2 });

            Assert.Equal(2, context.SaveChanges());

            context.ChangeTracker.Clear();

            var visits = context.Set<Visit<TTuple>>().OrderBy(visit => visit.CounterId).ToArray();

            Assert.Collection(
                visits,
                visit =>
                {
                    Assert.IsType<TTuple[]>(visit.Goals);
                    Assert.Equal(goals.Length, visit.Goals.Length);
                    for (var i = 0; i < goals.Length; i++)
                    {
                        Assert.Equal(goals[i].Length, visit.Goals[i].Length);
                        for (var field = 0; field < goals[i].Length; field++)
                        {
                            Assert.Equal(goals[i][field], visit.Goals[i][field]);
                        }
                    }

                    verify?.Invoke(context, visit);
                },
                visit => Assert.Empty(visit.Goals));
        }
        finally
        {
            store.ExecuteNonQuery("DROP TABLE visits SYNC");
        }
    }

    private static ITuple CreateWideTuple()
        => Tuple.Create(1u, "sample", (uint?)null, 4u, 5u, 6u, 7u, new uint[] { 8 });

    private static void AssertWideTupleTracking<TModel>(VisitsContext<TModel, ITuple> context, Visit<ITuple> visit)
    {
        var entry = context.Entry(visit).Property(value => value.Goals);
        var comparer = entry.Metadata.GetValueComparer()!;
        var equalGoals = new ITuple[] { CreateWideTuple() };
        Assert.Equal(comparer.GetHashCode(visit.Goals), comparer.GetHashCode(equalGoals));

        var mapping = entry.Metadata.GetRelationalTypeMapping();
        using var command = context.Database.GetDbConnection().CreateCommand();
        var invalidGoals = new ITuple[]
        {
            new Tuple<uint, uint, uint, uint, uint, uint, uint, Tuple<uint, uint>>(
                1u, 2u, 3u, 4u, 5u, 6u, 7u, Tuple.Create(8u, 9u))
        };
        Assert.Throws<ArgumentException>(() => mapping.CreateParameter(command, "goals", invalidGoals));
        Assert.Throws<ArgumentException>(() => mapping.GenerateSqlLiteral(invalidGoals));
        Assert.Throws<ArgumentException>(() => mapping.GenerateSqlLiteral(new ITuple[] { null! }));

        visit.Goals[0] = equalGoals[0];
        context.ChangeTracker.DetectChanges();
        Assert.False(entry.IsModified);

        ((uint[])visit.Goals[0][7]!)[0] = 90;
        context.ChangeTracker.DetectChanges();
        Assert.True(entry.IsModified);
        Assert.Equal("[tuple(1, 'sample', NULL, 4, 5, 6, 7, [90])]", mapping.GenerateSqlLiteral(visit.Goals));
        Assert.Equal(1, context.SaveChanges());

        context.ChangeTracker.Clear();
        var saved = context.Set<Visit<ITuple>>().Single(value => value.CounterId == 1);
        Assert.Equal(new uint[] { 90 }, Assert.IsType<uint[]>(saved.Goals[0][7]));
    }

    public class NestedDataFixture : SharedStoreFixtureBase<PoolableDbContext>
    {
        protected override string StoreName => nameof(NestedDataClickHouseTest);

        protected override ITestStoreFactory TestStoreFactory => ClickHouseTestStoreFactory.Instance;
    }

    private sealed class UnflattenedNested;
    private sealed class NamedTupleArray;
    private sealed class EmptyTupleArray;

    private sealed class VisitsContext<TModel, TTuple>(DbContextOptions options, string storeType) : DbContext(options)
        where TTuple : ITuple
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var visit = modelBuilder.Entity<Visit<TTuple>>().ToTable("visits");
            visit.HasKey(value => value.CounterId);
            visit.Property(value => value.CounterId).HasColumnName("CounterID").ValueGeneratedNever();
            visit.Property(value => value.Goals).HasColumnType(storeType);
        }
    }

    private sealed class Visit<TTuple> where TTuple : ITuple
    {
        public uint CounterId { get; set; }
        public TTuple[] Goals { get; set; } = [];
    }
}
