using ClickHouse.Driver;
using Microsoft.EntityFrameworkCore.Query.Associations.Navigations;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query.Associations.Navigations;

public class NavigationsCollectionClickHouseTest : NavigationsCollectionRelationalTestBase<NavigationsClickHouseFixture>
{
    public NavigationsCollectionClickHouseTest(NavigationsClickHouseFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }

    [Fact]
    public override async Task Distinct()
    {
        // TODO Try to convert to ClickHouse SQL
        /*
          SELECT r."Id", r."Name", r."OptionalAssociateId", r."RequiredAssociateId", s."Id", s."CollectionRootId", s."Int", s."Ints", s."Name", s."OptionalNestedAssociateId", s."RequiredNestedAssociateId", s."String", s."Id0", s."CollectionAssociateId", s."Int0", s."Ints0", s."Name0", s."String0", s."Id1", s."CollectionAssociateId0", s."Int1", s."Ints1", s."Name1", s."String1", s."Id2", s."CollectionAssociateId1", s."Int2", s."Ints2", s."Name2", s."String2", a1."Id", a1."CollectionRootId", a1."Int", a1."Ints", a1."Name", a1."OptionalNestedAssociateId", a1."RequiredNestedAssociateId", a1."String", n6."Id", n6."CollectionAssociateId", n6."Int", n6."Ints", n6."Name", n6."String", n."Id", n."CollectionAssociateId", n."Int", n."Ints", n."Name", n."String", n0."Id", n0."CollectionAssociateId", n0."Int", n0."Ints", n0."Name", n0."String", a2."Id", a2."CollectionRootId", a2."Int", a2."Ints", a2."Name", a2."OptionalNestedAssociateId", a2."RequiredNestedAssociateId", a2."String", n7."Id", n7."CollectionAssociateId", n7."Int", n7."Ints", n7."Name", n7."String", n1."Id", n1."CollectionAssociateId", n1."Int", n1."Ints", n1."Name", n1."String", n2."Id", n2."CollectionAssociateId", n2."Int", n2."Ints", n2."Name", n2."String"
            FROM "RootEntity" AS r
            LEFT JOIN "AssociateType" AS a1 ON r."OptionalAssociateId" = a1."Id"
            LEFT JOIN "NestedAssociateType" AS n ON a1."OptionalNestedAssociateId" = n."Id"
            LEFT JOIN "NestedAssociateType" AS n0 ON a1."RequiredNestedAssociateId" = n0."Id"
            INNER JOIN "AssociateType" AS a2 ON r."RequiredAssociateId" = a2."Id"
            LEFT JOIN "NestedAssociateType" AS n1 ON a2."OptionalNestedAssociateId" = n1."Id"
            INNER JOIN "NestedAssociateType" AS n2 ON a2."RequiredNestedAssociateId" = n2."Id"
            LEFT JOIN (
                SELECT a3."Id" AS "Id", a3."CollectionRootId" AS "CollectionRootId", a3."Int" AS "Int", a3."Ints" AS "Ints", a3."Name" AS "Name", a3."OptionalNestedAssociateId" AS "OptionalNestedAssociateId", a3."RequiredNestedAssociateId" AS "RequiredNestedAssociateId", a3."String" AS "String", n5."Id" AS "Id0", n5."CollectionAssociateId" AS "CollectionAssociateId", n5."Int" AS "Int0", n5."Ints" AS "Ints0", n5."Name" AS "Name0", n5."String" AS "String0", n3."Id" AS "Id1", n3."CollectionAssociateId" AS "CollectionAssociateId0", n3."Int" AS "Int1", n3."Ints" AS "Ints1", n3."Name" AS "Name1", n3."String" AS "String1", n4."Id" AS "Id2", n4."CollectionAssociateId" AS "CollectionAssociateId1", n4."Int" AS "Int2", n4."Ints" AS "Ints2", n4."Name" AS "Name2", n4."String" AS "String2"
                FROM "AssociateType" AS a3
                LEFT JOIN "NestedAssociateType" AS n3 ON a3."OptionalNestedAssociateId" = n3."Id"
                INNER JOIN "NestedAssociateType" AS n4 ON a3."RequiredNestedAssociateId" = n4."Id"
                LEFT JOIN "NestedAssociateType" AS n5 ON a3."Id" = n5."CollectionAssociateId"
            ) AS s ON r."Id" = s."CollectionRootId"
            LEFT JOIN "NestedAssociateType" AS n6 ON a1."Id" = n6."CollectionAssociateId"
            LEFT JOIN "NestedAssociateType" AS n7 ON a2."Id" = n7."CollectionAssociateId"
            WHERE (
                SELECT COUNT(*)
                FROM (
                    SELECT DISTINCT a."Id", a."CollectionRootId", a."Int", a."Ints", a."Name", a."OptionalNestedAssociateId", a."RequiredNestedAssociateId", a."String"
                    FROM "AssociateType" AS a
                    WHERE r."Id" = a."CollectionRootId"
                ) AS a0) = 2
            ORDER BY r."Id", s."Id", s."Id0", n6."Id"
            SETTINGS join_use_nulls = 1
        */
        var exception = await Assert.ThrowsAsync<ClickHouseServerException>(() => base.Distinct());
        Assert.Contains(ClickHouseErrorCodes.NotImplemented, exception.Message);
    }

    [Fact]
    public override async Task GroupBy()
    {
        // TODO Try to convert to ClickHouse SQL
        /*
         SELECT r."Id", r."Name", r."OptionalAssociateId", r."RequiredAssociateId", s."Id", s."CollectionRootId", s."Int", s."Ints", s."Name", s."OptionalNestedAssociateId", s."RequiredNestedAssociateId", s."String", s."Id0", s."CollectionAssociateId", s."Int0", s."Ints0", s."Name0", s."String0", s."Id1", s."CollectionAssociateId0", s."Int1", s."Ints1", s."Name1", s."String1", s."Id2", s."CollectionAssociateId1", s."Int2", s."Ints2", s."Name2", s."String2", a0."Id", a0."CollectionRootId", a0."Int", a0."Ints", a0."Name", a0."OptionalNestedAssociateId", a0."RequiredNestedAssociateId", a0."String", n6."Id", n6."CollectionAssociateId", n6."Int", n6."Ints", n6."Name", n6."String", n."Id", n."CollectionAssociateId", n."Int", n."Ints", n."Name", n."String", n0."Id", n0."CollectionAssociateId", n0."Int", n0."Ints", n0."Name", n0."String", a1."Id", a1."CollectionRootId", a1."Int", a1."Ints", a1."Name", a1."OptionalNestedAssociateId", a1."RequiredNestedAssociateId", a1."String", n7."Id", n7."CollectionAssociateId", n7."Int", n7."Ints", n7."Name", n7."String", n1."Id", n1."CollectionAssociateId", n1."Int", n1."Ints", n1."Name", n1."String", n2."Id", n2."CollectionAssociateId", n2."Int", n2."Ints", n2."Name", n2."String"
        FROM "RootEntity" AS r
        LEFT JOIN "AssociateType" AS a0 ON r."OptionalAssociateId" = a0."Id"
        LEFT JOIN "NestedAssociateType" AS n ON a0."OptionalNestedAssociateId" = n."Id"
        LEFT JOIN "NestedAssociateType" AS n0 ON a0."RequiredNestedAssociateId" = n0."Id"
        INNER JOIN "AssociateType" AS a1 ON r."RequiredAssociateId" = a1."Id"
        LEFT JOIN "NestedAssociateType" AS n1 ON a1."OptionalNestedAssociateId" = n1."Id"
        INNER JOIN "NestedAssociateType" AS n2 ON a1."RequiredNestedAssociateId" = n2."Id"
        LEFT JOIN (
            SELECT a2."Id" AS "Id", a2."CollectionRootId" AS "CollectionRootId", a2."Int" AS "Int", a2."Ints" AS "Ints", a2."Name" AS "Name", a2."OptionalNestedAssociateId" AS "OptionalNestedAssociateId", a2."RequiredNestedAssociateId" AS "RequiredNestedAssociateId", a2."String" AS "String", n5."Id" AS "Id0", n5."CollectionAssociateId" AS "CollectionAssociateId", n5."Int" AS "Int0", n5."Ints" AS "Ints0", n5."Name" AS "Name0", n5."String" AS "String0", n3."Id" AS "Id1", n3."CollectionAssociateId" AS "CollectionAssociateId0", n3."Int" AS "Int1", n3."Ints" AS "Ints1", n3."Name" AS "Name1", n3."String" AS "String1", n4."Id" AS "Id2", n4."CollectionAssociateId" AS "CollectionAssociateId1", n4."Int" AS "Int2", n4."Ints" AS "Ints2", n4."Name" AS "Name2", n4."String" AS "String2"
            FROM "AssociateType" AS a2
            LEFT JOIN "NestedAssociateType" AS n3 ON a2."OptionalNestedAssociateId" = n3."Id"
            INNER JOIN "NestedAssociateType" AS n4 ON a2."RequiredNestedAssociateId" = n4."Id"
            LEFT JOIN "NestedAssociateType" AS n5 ON a2."Id" = n5."CollectionAssociateId"
        ) AS s ON r."Id" = s."CollectionRootId"
        LEFT JOIN "NestedAssociateType" AS n6 ON a0."Id" = n6."CollectionAssociateId"
        LEFT JOIN "NestedAssociateType" AS n7 ON a1."Id" = n7."CollectionAssociateId"
        WHERE 16 IN (
            SELECT COALESCE(SUM(a."Int"), 0)
            FROM "AssociateType" AS a
            WHERE r."Id" = a."CollectionRootId"
            GROUP BY a."String"
        )
        ORDER BY r."Id", s."Id", s."Id0", n6."Id"
        SETTINGS join_use_nulls = 1
         */
        var exception = await Assert.ThrowsAsync<ClickHouseServerException>(() => base.GroupBy());
        Assert.Contains(ClickHouseErrorCodes.NotImplemented, exception.Message);
    }

    [Fact]
    public override async Task Select_within_Select_within_Select_with_aggregates()
    {
        // TODO Try to convert to ClickHouse SQL
        /*
         SELECT coalesce((
            SELECT COALESCE(SUM((
                SELECT MAX(n."Int")
                FROM "NestedAssociateType" AS n
                WHERE a."Id" = n."CollectionAssociateId")), 0)
            FROM "AssociateType" AS a
            WHERE r."Id" = a."CollectionRootId"), 0)
        FROM "RootEntity" AS r
         */
        var exception = await Assert.ThrowsAsync<ClickHouseServerException>(() => base.Select_within_Select_within_Select_with_aggregates());
        Assert.Contains(ClickHouseErrorCodes.NotImplemented, exception.Message);
    }
}
