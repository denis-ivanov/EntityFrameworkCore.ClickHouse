#if NET11_0_OR_GREATER
using ClickHouse.EntityFrameworkCore.Infrastructure;
#endif
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
#if NET11_0_OR_GREATER
using Microsoft.EntityFrameworkCore;
#endif
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.TestUtilities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests.Query;

public class PrimitiveCollectionsQueryClickHouseTest : PrimitiveCollectionsQueryRelationalTestBase<PrimitiveCollectionsQueryClickHouseTest.PrimitiveCollectionsQueryClickHouseFixture>
{
    public PrimitiveCollectionsQueryClickHouseTest(PrimitiveCollectionsQueryClickHouseFixture fixture, ITestOutputHelper testOutputHelper) : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

#if NET11_0_OR_GREATER
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Column_collection_inside_json_owned_entity()
    {
        await base.Column_collection_inside_json_owned_entity();
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Parameter_collection_Count_with_column_predicate_with_default_mode(ParameterTranslationMode mode)
    {
        await base.Parameter_collection_Count_with_column_predicate_with_default_mode(mode);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Parameter_collection_Contains_with_default_mode(ParameterTranslationMode mode)
    {
        await base.Parameter_collection_Contains_with_default_mode(mode);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Parameter_collection_Count_with_column_predicate_with_default_mode_EF_Constant(ParameterTranslationMode mode)
    {
        await base.Parameter_collection_Count_with_column_predicate_with_default_mode_EF_Constant(mode);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Parameter_collection_Contains_with_default_mode_EF_Constant(ParameterTranslationMode mode)
    {
        await base.Parameter_collection_Contains_with_default_mode_EF_Constant(mode);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Parameter_collection_Count_with_column_predicate_with_default_mode_EF_Parameter(ParameterTranslationMode mode)
    {
        await base.Parameter_collection_Count_with_column_predicate_with_default_mode_EF_Parameter(mode);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Parameter_collection_Contains_with_default_mode_EF_Parameter(ParameterTranslationMode mode)
    {
        await base.Parameter_collection_Contains_with_default_mode_EF_Parameter(mode);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Parameter_collection_Count_with_column_predicate_with_default_mode_EF_MultipleParameters(ParameterTranslationMode mode)
    {
        await base.Parameter_collection_Count_with_column_predicate_with_default_mode_EF_MultipleParameters(mode);
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Parameter_collection_Contains_with_default_mode_EF_MultipleParameters(ParameterTranslationMode mode)
    {
        await base.Parameter_collection_Contains_with_default_mode_EF_MultipleParameters(mode);
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Parameter_collection_Contains_parameter_bucketization()
    {
        await base.Parameter_collection_Contains_parameter_bucketization();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Multidimensional_array_is_not_supported()
    {
        await base.Multidimensional_array_is_not_supported();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Constant_with_inferred_value_converter()
    {
        await base.Constant_with_inferred_value_converter();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Inline_collection_in_query_filter()
    {
        await base.Inline_collection_in_query_filter();
    }

    [Theory(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Parameter_collection_of_enum_Cast_from_different_enum_type(ParameterTranslationMode mode)
    {
        await base.Parameter_collection_of_enum_Cast_from_different_enum_type(mode);
    }

    protected override DbContextOptionsBuilder SetParameterizedCollectionMode(
        DbContextOptionsBuilder optionsBuilder,
        ParameterTranslationMode parameterizedCollectionMode)
    {
        new ClickHouseDbContextOptionsBuilder(optionsBuilder).UseParameterizedCollectionMode(parameterizedCollectionMode);

        return optionsBuilder;
    }

#endif

    [Fact]
    public override async Task Column_collection_Concat_parameter_collection_equality_inline_collection()
    {
        var ints = new[] { 1, 10 };

        await AssertQuery(
            ss => ss.Set<PrimitiveCollectionsEntity>().Where(c => c.Ints.Concat(ints) == new[] { 1, 11, 111, 1, 10 }),
            ss => ss.Set<PrimitiveCollectionsEntity>().Where(c => c.Ints.Concat(ints).SequenceEqual(new[] { 1, 11, 111, 1, 10 })));

        AssertSql(
            """
            ints={ '1'
            '10' } (DbType = AnsiString)

            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE arrayConcat(p."Ints", {ints:Array(Int32)}) = [1,11,111,1,10]
            """);
    }

    [Fact]
    public override async Task Column_collection_Any()
    {
        await base.Column_collection_Any();

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE notEmpty(p."Ints")
            """);
    }

    [Fact]
    public override async Task Column_collection_Count_method()
    {
        await base.Column_collection_Count_method();

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE length(p."Ints") = 2
            """);
    }

    [Fact]
    public override async Task Column_collection_SelectMany_with_filter()
    {
        await base.Column_collection_SelectMany_with_filter();

        AssertSql(
            """
            SELECT __array_join_i
            FROM "PrimitiveCollectionsEntity" AS p
            ARRAY JOIN arrayFilter((x) -> x > 1, p."Ints") AS __array_join_i
            """);
    }

    [Fact]
    public override async Task Column_collection_Count_with_predicate()
    {
        await base.Column_collection_Count_with_predicate();

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE arrayCount((x) -> x > 1, p."Ints") = 2
            """);
    }

    [Fact]
    public override async Task Column_collection_Distinct()
    {
        await base.Column_collection_Distinct();

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE length(arrayDistinct(p."Ints")) = 3
            """);
    }

    [Fact]
    public override async Task Column_collection_ElementAt()
    {
        await base.Column_collection_ElementAt();

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE arrayElement(p."Ints", 1 + 1) = 10
            """);
    }

    [Fact]
    public override async Task Column_collection_equality_parameter_collection()
    {
        await base.Column_collection_equality_parameter_collection();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Column_collection_in_subquery_Union_parameter_collection()
    {
        await base.Column_collection_in_subquery_Union_parameter_collection();
    }

    [Fact]
    public override async Task Column_collection_Length()
    {
        await base.Column_collection_Length();
        
        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE length(p."Ints") = 2
            """);
    }

    [Fact]
    public override async Task Column_collection_Intersect_inline_collection()
    {
        await base.Column_collection_Intersect_inline_collection();

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE length(arrayIntersect(p."Ints", array(11, 111))) = 2
            """);
    }

    [Fact]
    public override async Task Column_collection_Union_parameter_collection()
    {
        await base.Column_collection_Union_parameter_collection();

        AssertSql(
            """
            ints={ '11'
            '111' } (DbType = AnsiString)

            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE length(arrayUnion(p."Ints", {ints:Array(Int32)})) = 2
            """);
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Column_collection_Join_parameter_collection()
    {
        await base.Column_collection_Join_parameter_collection();
    }

    [Fact]
    public override async Task Inline_collection_of_nullable_value_type_Min()
    {
        await base.Inline_collection_of_nullable_value_type_Min();
        AssertSql(
            """
            i='25' (Nullable = true)

            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE arrayMin(array(30, p."Int", {i:Int32})) = 25
            """);
    }

    [Fact]
    public override async Task Inline_collection_of_nullable_value_type_Max()
    {
        await base.Inline_collection_of_nullable_value_type_Max();
        AssertSql(
            """
            i='35' (Nullable = true)

            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE arrayMax(array(30, p."Int", {i:Int32})) = 35
            """);
    }

    [Fact]
    public override async Task Inline_collection_Contains_with_EF_Parameter()
    {
        await base.Inline_collection_Contains_with_EF_Parameter();

        AssertSql(
            """
            p={ '2'
            '999'
            '1000' } (DbType = AnsiString)

            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE has({p:Array(Int32)}, p."Id") = 1
            """);
    }

    [Fact]
    public override async Task Inline_collection_Contains_with_IEnumerable_EF_Parameter()
    {
        await base.Inline_collection_Contains_with_IEnumerable_EF_Parameter();

        AssertSql(
            """
            Select='System.Linq.Enumerable+ListSelectIterator`2[System.String,System.String]' (DbType = AnsiString)

            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE has({Select:Array(Nullable(String))}, p."NullableString") = 1
            """);
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Parameter_collection_of_enums_Contains()
    {
        await base.Parameter_collection_of_enums_Contains();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Parameter_collection_Count_with_column_predicate_with_EF_Constant()
    {
        await base.Parameter_collection_Count_with_column_predicate_with_EF_Constant();
    }

#if NET10_0
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Parameter_collection_Count_with_huge_number_of_values_over_2_operations_same_parameter_different_type_mapping()
    {
        await base.Parameter_collection_Count_with_huge_number_of_values_over_2_operations_same_parameter_different_type_mapping();
    }
#endif

#if NET10_0
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Parameter_collection_of_ints_Contains_int_with_huge_number_of_values_over_2_operations_same_parameter_different_type_mapping()
    {
        await base.Parameter_collection_of_ints_Contains_int_with_huge_number_of_values_over_2_operations_same_parameter_different_type_mapping();
    }
#endif

    [Fact]
    public override async Task Column_collection_of_ints_Contains()
    {
        await base.Column_collection_of_ints_Contains();

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE has(p."Ints", 10) = 1
            """);
    }

    [Fact]
    public override async Task Column_collection_of_nullable_ints_Contains()
    {
        await base.Column_collection_of_nullable_ints_Contains();
        
        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE has(p."NullableInts", 10) = 1
            """);
    }

#if NET10_0
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Column_collection_of_strings_contains_null()
    {
        await base.Column_collection_of_strings_contains_null();
    }
#endif

    [Fact]
    public override async Task Column_collection_of_bools_Contains()
    {
        await base.Column_collection_of_bools_Contains();

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE has(p."Bools", 1) = 1
            """);
    }

    [Fact]
    public override async Task Column_collection_Skip()
    {
        await base.Column_collection_Skip();

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE length(arraySlice(p."Ints", 2)) = 2
            """);
    }

    [Fact]
    public override async Task Column_collection_Take()
    {
        await base.Column_collection_Take();

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE has(arraySlice(p."Ints", 1, 2), 11) = 1
            """);
    }

    [Fact]
    public override async Task Column_collection_Skip_Take()
    {
        await base.Column_collection_Skip_Take();

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE has(arraySlice(p."Ints", 2, 2), 11) = 1
            """);
    }

    [Fact]
    public override async Task Inline_collection_Join_ordered_column_collection()
    {
        await base.Inline_collection_Join_ordered_column_collection();

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE coalesce((
                SELECT COUNT(*)
                FROM (SELECT CAST(11 AS Int32) AS "Value" UNION ALL SELECT 111) AS v
                WHERE v."Value" = arrayJoin(p."Ints")), 0) = 2
            """);
    }

    [Fact]
    public override async Task Inline_collection_Except_column_collection()
    {
        await base.Inline_collection_Except_column_collection();

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE arrayCount((x) -> (x % 2) = 1, arrayDistinct(arrayExcept(CAST(array(11, 111), 'Array(Int32)'), CAST(p."Ints", 'Array(Int32)')))) = 2
            """);
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Project_empty_collection_of_nullables_and_collection_only_containing_nulls()
    {
        await base.Project_empty_collection_of_nullables_and_collection_only_containing_nulls();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Project_multiple_collections()
    {
        await base.Project_multiple_collections();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override async Task Project_inline_collection()
    {
        await base.Project_inline_collection();
    }

    [Fact]
    public virtual async Task Column_collection_Any_with_predicate()
    {
        await AssertQuery(ss => ss.Set<PrimitiveCollectionsEntity>().Where(c => c.Ints.Any(x => x > 100)));

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE arrayExists((x) -> x > 100, p."Ints") = 1
            """);
    }

    [Fact]
    public virtual async Task Column_collection_reverse()
    {
        await AssertQuery(ss => ss.Set<PrimitiveCollectionsEntity>().Where(c => c.Ints.Reverse().FirstOrDefault() == 111));

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE arrayElement(arrayReverse(p."Ints"), 1) = 111
            """);
    }

    [Fact]
    public virtual async Task Column_collection_sum()
    {
        await AssertQuery(ss => ss.Set<PrimitiveCollectionsEntity>().Where(c => c.Ints.Sum() == 236));

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE arraySum(p."Ints") = 236
            """);
    }

    [Fact]
    public virtual async Task Collection_column_sum_with_selector()
    {
        await AssertQuery(ss => ss.Set<PrimitiveCollectionsEntity>().Where(c => c.Ints.Sum(x => x + 3) == 254));

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE arraySum((x) -> x + 3, p."Ints") = 254
            """);
    }

    [Fact]
    public virtual async Task Collection_column_avg()
    {
        await AssertQuery(
            ss => ss.Set<PrimitiveCollectionsEntity>().Where(c => c.Ints.Length > 0 && c.Ints.Average().Equals(41.0)));

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE notEmpty(p."Ints") AND arrayAvg(p."Ints") = 41.0::Float64
            """);
    }

    [Fact]
    public virtual async Task Collection_column_avg_with_selector()
    {
        await AssertQuery(
            ss => ss.Set<PrimitiveCollectionsEntity>().Where(c => c.Ints.Length > 0 && c.Ints.Average(x => x + 3).Equals(44.0)));

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE notEmpty(p."Ints") AND arrayAvg((x) -> x + 3, p."Ints") = 44.0::Float64
            """);
    }

    [Fact]
    public virtual async Task Column_collection_First_with_predicate()
    {
        await AssertQuery(
            ss => ss.Set<PrimitiveCollectionsEntity>().Where(c => c.Ints.Any(x => x > 10) && c.Ints.First(x => x > 10) == 11));

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE arrayExists((x) -> x > 10, p."Ints") = 1 AND arrayFirst((x0) -> x0 > 10, p."Ints") = 11
            """);
    }

    [Fact]
    public virtual async Task Column_collection_FirstOrDefault_with_predicate()
    {
        await AssertQuery(
            ss => ss.Set<PrimitiveCollectionsEntity>().Where(c => c.NullableInts.Length > 0 && c.NullableInts.FirstOrDefault(x => x > 10) == 11));

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE notEmpty(p."NullableInts") AND arrayFirstOrNull((x) -> CASE
                WHEN x > 10 THEN 1
                ELSE 0
            END, p."NullableInts") = 11
            """);
    }

    [Fact]
    public virtual async Task Column_collection_Last_with_predicate()
    {
        await AssertQuery(
            ss => ss.Set<PrimitiveCollectionsEntity>().Where(c => c.Ints.Any(x => x > 10) && c.Ints.Last(x => x > 10) > 10));

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE arrayExists((x) -> x > 10, p."Ints") = 1 AND arrayLast((x0) -> x0 > 10, p."Ints") > 10
            """);
    }

    [Fact]
    public virtual async Task Column_collection_LastOrDefault_with_predicate()
    {
        await AssertQuery(
            ss => ss.Set<PrimitiveCollectionsEntity>().Where(
                c => c.NullableInts.Length > 0 && c.NullableInts.LastOrDefault(x => x > 10) == 11));

        AssertSql(
            """
            SELECT p."Id", p."Bool", p."Bools", p."DateTime", p."DateTimes", p."Enum", p."Enums", p."Int", p."Ints", p."NullableInt", p."NullableInts", p."NullableString", p."NullableStrings", p."NullableWrappedId", p."NullableWrappedIdWithNullableComparer", p."String", p."Strings", p."WrappedId"
            FROM "PrimitiveCollectionsEntity" AS p
            WHERE notEmpty(p."NullableInts") AND arrayLastOrNull((x) -> CASE
                WHEN x > 10 THEN 1
                ELSE 0
            END, p."NullableInts") = 11
            """);
    }

    public override async Task Parameter_collection_in_subquery_Union_another_parameter_collection_as_compiled_query()
    {
        var compiledQuery = EF.CompileQuery((PrimitiveCollectionsContext context, int[] ints1, int[] ints2)
            => context.Set<PrimitiveCollectionsEntity>().Where(p => ints1.Skip(1).Union(ints2).Count() == 3));

        await using var context = Fixture.CreateContext();
        var ints1 = new[] { 10, 111 };
        var ints2 = new[] { 7, 42 };

        _ = compiledQuery(context, ints1, ints2).ToList();
    }

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);
    
    public class PrimitiveCollectionsQueryClickHouseFixture : PrimitiveCollectionsQueryFixtureBase, ITestSqlLoggerFactory
    {
        public TestSqlLoggerFactory TestSqlLoggerFactory
            => (TestSqlLoggerFactory)ListLoggerFactory;

        protected override ITestStoreFactory TestStoreFactory
            => ClickHouseTestStoreFactory.Instance;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);

            modelBuilder.Entity<PrimitiveCollectionsEntity>()
                .PrimitiveCollection(entity => entity.NullableStrings)
                .HasColumnType("Array(Nullable(String))");
        }
    }
}
