#if NET11_0_OR_GREATER
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Query.Translations;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.TestUtilities;
using System.Linq;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Translations;

public class JsonTranslationsClickHouseTest : JsonTranslationsRelationalTestBase<JsonTranslationsClickHouseTest.JsonTranslationsQueryClickHouseFixture>
{
    public JsonTranslationsClickHouseTest(JsonTranslationsQueryClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    public class JsonTranslationsQueryClickHouseFixture : JsonTranslationsQueryFixtureBase, ITestSqlLoggerFactory
    {
        protected override ITestStoreFactory TestStoreFactory
            => ClickHouseTestStoreFactory.WithSynchronousMutations;

        protected override string RemoveJsonProperty(string column, string property)
            => $"JSONRemove({column}, '$.{property}')";

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);

            // Text storage preserves the distinction between null and missing JSON properties.
            modelBuilder.Entity<JsonTranslationsEntity>()
                .ComplexProperty(entity => entity.JsonComplexType)
                .Metadata.ComplexType.SetContainerColumnType("String");
            modelBuilder.Entity<JsonTranslationsEntity>()
                .OwnsOne(entity => entity.JsonOwnedType)
                .OwnedEntityType.SetContainerColumnType("String");

            modelBuilder.Entity<JsonTranslationsEntity>()
                .ToTable("JsonTranslationsEntity", tb => tb
                    .UseMergeTreeEngine()
                    .WithPrimaryKey("Id"));
        }

        protected override async Task SeedAsync(JsonTranslationsQueryContext context)
        {
            var data = new JsonTranslationsData();
            context.AddRange(data.JsonTranslationsEntities);
            await context.SaveChangesAsync();

            var entityType = context.Model.FindEntityType(typeof(JsonTranslationsEntity))!;
            var sqlGenerationHelper = context.GetService<ISqlGenerationHelper>();
            var table = sqlGenerationHelper.DelimitIdentifier(entityType.GetTableName()!);
            var idColumn = sqlGenerationHelper.DelimitIdentifier(
                entityType.FindProperty(nameof(JsonTranslationsEntity.Id))!.GetColumnName());
            var complexTypeColumn = sqlGenerationHelper.DelimitIdentifier(
                entityType.FindComplexProperty(nameof(JsonTranslationsEntity.JsonComplexType))!.ComplexType.GetContainerColumnName()!);
            var ownedColumn = sqlGenerationHelper.DelimitIdentifier(
                entityType.FindNavigation(nameof(JsonTranslationsEntity.JsonOwnedType))!.TargetEntityType.GetContainerColumnName()!);

            var complexTypeColumnAsString = "toString(" + complexTypeColumn + ")";
            var ownedColumnAsString = "toString(" + ownedColumn + ")";
            
            await context.Database.ExecuteSqlRawAsync(
                $$"""
                  ALTER TABLE {{table}} UPDATE {{complexTypeColumn}} = {{RemoveJsonProperty(complexTypeColumnAsString, "OptionalInt")}} WHERE {{idColumn}} = 4;
                  """);
            
            await context.Database.ExecuteSqlRawAsync(
                $$"""
                  ALTER TABLE {{table}} UPDATE {{ownedColumn}} = {{RemoveJsonProperty(ownedColumnAsString, "OptionalInt")}} WHERE {{idColumn}} = 4;
                  """);
        }
    }
}
#endif
