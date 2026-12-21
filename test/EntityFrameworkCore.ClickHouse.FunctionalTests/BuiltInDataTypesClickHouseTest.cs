using ClickHouse.EntityFrameworkCore.Diagnostics;
using EntityFrameworkCore.ClickHouse.FunctionalTests.TestUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.TestUtilities;
using System;
using System.Buffers.Binary;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EntityFrameworkCore.ClickHouse.FunctionalTests;

#if NET10_0
public class BuiltInDataTypesClickHouseTest : BuiltInDataTypesTestBase<BuiltInDataTypesClickHouseTest.BuiltInDataTypesClickHouseFixture>
#else
public partial class BuiltInDataTypesClickHouseTest : BuiltInDataTypesTestBase<BuiltInDataTypesClickHouseTest.BuiltInDataTypesClickHouseFixture>
#endif
{
    public BuiltInDataTypesClickHouseTest(BuiltInDataTypesClickHouseFixture fixture) : base(fixture)
    {
    }

#if NET10_0
    [ConditionalFact]
    public override Task Can_insert_and_read_back_all_non_nullable_data_types()
#else
    [Fact]
    public Task Can_insert_and_read_back_all_non_nullable_data_types()
#endif
    {
        using (var context = CreateContext())
        {
            context.Set<BuiltInDataTypes>().Add(
                new BuiltInDataTypes
                {
                    Id = 1,
                    PartitionId = 1,
                    TestInt16 = -1234,
                    TestInt32 = -123456789,
                    TestInt64 = -1234567890123456789L,
                    TestDouble = -1.23456789,
                    TestDecimal = -1234567890.01M,
                    TestDateTime = DateTime.Parse("01/01/2000 12:34:56"),
                    TestDateTimeOffset = new DateTimeOffset(DateTime.Parse("01/01/2000 12:34:56"), TimeSpan.FromHours(-8.0)),
                    TestTimeSpan = new TimeSpan(0, 10, 9, 8, 7),
                    TestSingle = -1.234F,
                    TestBoolean = true,
                    TestByte = 255,
                    TestUnsignedInt16 = 1234,
                    TestUnsignedInt32 = 1234565789U,
                    TestUnsignedInt64 = 1234567890123456789UL,
                    TestCharacter = 'a',
                    TestSignedByte = -128,
                    Enum64 = Enum64.SomeValue,
                    Enum32 = Enum32.SomeValue,
                    Enum16 = Enum16.SomeValue,
                    Enum8 = Enum8.SomeValue,
                    EnumU64 = EnumU64.SomeValue,
                    EnumU32 = EnumU32.SomeValue,
                    EnumU16 = EnumU16.SomeValue,
                    EnumS8 = EnumS8.SomeValue
                });

            Assert.Equal(1, context.SaveChanges());
        }

        using (var context = CreateContext())
        {
            var dt = context.Set<BuiltInDataTypes>().Where(e => e.Id == 1).ToList().Single();

            Assert.Equal((short)-1234, dt.TestInt16);
            Assert.Equal(-123456789, dt.TestInt32);
            Assert.Equal(-1234567890123456789L, dt.TestInt64);
            // https://clickhouse.com/docs/en/sql-reference/data-types/float/
            Assert.Equal(-1.23456789, dt.TestDouble, Fixture.DoublePrecision);
            Assert.Equal(-1234567890.01M, dt.TestDecimal, Fixture.DecimalPrecision);
            Assert.Equal(DateTime.Parse("01/01/2000 12:34:56"), dt.TestDateTime);
            Assert.Equal(new DateTimeOffset(DateTime.Parse("01/01/2000 12:34:56"), TimeSpan.FromHours(-8.0)), dt.TestDateTimeOffset);
            Assert.Equal(new TimeSpan(0, 10, 9, 8, 7), dt.TestTimeSpan);
            Assert.Equal(-1.234F, dt.TestSingle);
            Assert.Equal(true, dt.TestBoolean);
            Assert.Equal((byte)255, dt.TestByte);
            Assert.Equal(Enum64.SomeValue, dt.Enum64);
            Assert.Equal(Enum32.SomeValue, dt.Enum32);
            Assert.Equal(Enum16.SomeValue, dt.Enum16);
            Assert.Equal(Enum8.SomeValue, dt.Enum8);
            Assert.Equal((ushort)1234, dt.TestUnsignedInt16);
            Assert.Equal(1234565789U, dt.TestUnsignedInt32);
            Assert.Equal(1234567890123456789UL, dt.TestUnsignedInt64);
            Assert.Equal('a', dt.TestCharacter);
            Assert.Equal((sbyte)-128, dt.TestSignedByte);
            Assert.Equal(EnumU64.SomeValue, dt.EnumU64);
            Assert.Equal(EnumU32.SomeValue, dt.EnumU32);
            Assert.Equal(EnumU16.SomeValue, dt.EnumU16);
            Assert.Equal(EnumS8.SomeValue, dt.EnumS8);
        }

        return Task.CompletedTask;
    }

#if NET10_0
    [ConditionalFact]
    public override Task Can_insert_and_read_back_all_nullable_data_types_with_values_set_to_non_null()
#else
    [Fact]
    public Task Can_insert_and_read_back_all_nullable_data_types_with_values_set_to_non_null()
#endif
    {
        using (var context = CreateContext())
        {
            context.Set<BuiltInNullableDataTypes>().Add(
                new BuiltInNullableDataTypes
                {
                    Id = 101,
                    PartitionId = 101,
                    TestString = "TestString",
                    TestNullableInt16 = -1234,
                    TestNullableInt32 = -123456789,
                    TestNullableInt64 = -1234567890123456789L,
                    TestNullableDouble = -1.23456789,
                    TestNullableDecimal = -1234567890.01M,
                    TestNullableDateTime = DateTime.Parse("01/01/2000 12:34:56"),
                    TestNullableDateTimeOffset = new DateTimeOffset(DateTime.Parse("01/01/2000 12:34:56"), TimeSpan.FromHours(-8.0)),
                    TestNullableTimeSpan = new TimeSpan(0, 10, 9, 8, 7),
                    TestNullableSingle = -1.234F,
                    TestNullableBoolean = false,
                    TestNullableByte = 255,
                    TestNullableUnsignedInt16 = 1234,
                    TestNullableUnsignedInt32 = 1234565789U,
                    TestNullableUnsignedInt64 = 1234567890123456789UL,
                    TestNullableCharacter = 'a',
                    TestNullableSignedByte = -128,
                    Enum64 = Enum64.SomeValue,
                    Enum32 = Enum32.SomeValue,
                    Enum16 = Enum16.SomeValue,
                    Enum8 = Enum8.SomeValue,
                    EnumU64 = EnumU64.SomeValue,
                    EnumU32 = EnumU32.SomeValue,
                    EnumU16 = EnumU16.SomeValue,
                    EnumS8 = EnumS8.SomeValue
                });

            Assert.Equal(1, context.SaveChanges());
        }

        using (var context = CreateContext())
        {
            var dt = context.Set<BuiltInNullableDataTypes>().Where(ndt => ndt.Id == 101).ToList().Single();

            Assert.Equal("TestString", dt.TestString);
            Assert.Equal((short)-1234, dt.TestNullableInt16);
            Assert.Equal(-123456789, dt.TestNullableInt32);
            Assert.Equal(-1234567890123456789L, dt.TestNullableInt64);
            // https://clickhouse.com/docs/en/sql-reference/data-types/float/
            Assert.Equal(-1.23456789, dt.TestNullableDouble!.Value, Fixture.DoublePrecision);
            Assert.Equal(-1234567890.01M, dt.TestNullableDecimal!.Value, Fixture.DecimalPrecision);
            Assert.Equal(DateTime.Parse("01/01/2000 12:34:56"), dt.TestNullableDateTime);
            Assert.Equal(new DateTimeOffset(DateTime.Parse("01/01/2000 12:34:56"), TimeSpan.FromHours(-8.0)), dt.TestNullableDateTimeOffset);
            Assert.Equal(new TimeSpan(0, 10, 9, 8, 7), dt.TestNullableTimeSpan);
            Assert.Equal(-1.234F, dt.TestNullableSingle);
            Assert.Equal(false, dt.TestNullableBoolean);
            Assert.Equal((byte)255, dt.TestNullableByte);
            Assert.Equal(Enum64.SomeValue, dt.Enum64);
            Assert.Equal(Enum32.SomeValue, dt.Enum32);
            Assert.Equal(Enum16.SomeValue, dt.Enum16);
            Assert.Equal(Enum8.SomeValue, dt.Enum8);
            Assert.Equal((ushort)1234, dt.TestNullableUnsignedInt16);
            Assert.Equal(1234565789U, dt.TestNullableUnsignedInt32);
            Assert.Equal(1234567890123456789UL, dt.TestNullableUnsignedInt64);
            Assert.Equal('a', dt.TestNullableCharacter);
            Assert.Equal((sbyte)-128, dt.TestNullableSignedByte);
            Assert.Equal(EnumU64.SomeValue, dt.EnumU64);
            Assert.Equal(EnumU32.SomeValue, dt.EnumU32);
            Assert.Equal(EnumU16.SomeValue, dt.EnumU16);
            Assert.Equal(EnumS8.SomeValue, dt.EnumS8);
        }

        return Task.CompletedTask;
    }

#if NET10_0
    [ConditionalFact]
    public override Task Can_insert_and_read_back_non_nullable_backed_data_types()
#else
    [Fact]
    public Task Can_insert_and_read_back_non_nullable_backed_data_types()
#endif
    {
        using (var context = CreateContext())
        {
            context.Set<NonNullableBackedDataTypes>().Add(
                new NonNullableBackedDataTypes
                {
                    Id = 101,
                    PartitionId = 101,
                    Int16 = -1234,
                    Int32 = -123456789,
                    Int64 = -1234567890123456789L,
                    Double = -1.23456789,
                    Decimal = -1234567890.01M,
                    DateTime = DateTime.Parse("01/01/2000 12:34:56"),
                    DateTimeOffset = new DateTimeOffset(DateTime.Parse("01/01/2000 12:34:56"), TimeSpan.FromHours(-8.0)),
                    TimeSpan = new TimeSpan(0, 10, 9, 8, 7),
                    Single = -1.234F,
                    Boolean = true,
                    Byte = 255,
                    UnsignedInt16 = 1234,
                    UnsignedInt32 = 1234565789U,
                    UnsignedInt64 = 1234567890123456789UL,
                    Character = 'a',
                    SignedByte = -128,
                    Enum64 = Enum64.SomeValue,
                    Enum32 = Enum32.SomeValue,
                    Enum16 = Enum16.SomeValue,
                    Enum8 = Enum8.SomeValue,
                    EnumU64 = EnumU64.SomeValue,
                    EnumU32 = EnumU32.SomeValue,
                    EnumU16 = EnumU16.SomeValue,
                    EnumS8 = EnumS8.SomeValue
                });

            Assert.Equal(1, context.SaveChanges());
        }

        using (var context = CreateContext())
        {
            var dt = context.Set<NonNullableBackedDataTypes>().Where(ndt => ndt.Id == 101).ToList().Single();

            Assert.Equal((short)-1234, dt.Int16);
            Assert.Equal(-123456789, dt.Int32);
            Assert.Equal(-1234567890123456789L, dt.Int64);
            Assert.Equal(-1234567890123456789L, dt.Int64);
            Assert.Equal(-1.23456789, dt.Double!.Value, 8);
            Assert.Equal(-1234567890.01M, dt.Decimal!.Value, Fixture.DecimalPrecision);
            Assert.Equal(DateTime.Parse("01/01/2000 12:34:56"), dt.DateTime);
            Assert.Equal(new DateTimeOffset(DateTime.Parse("01/01/2000 12:34:56"), TimeSpan.FromHours(-8.0)), dt.DateTimeOffset);
            Assert.Equal(new TimeSpan(0, 10, 9, 8, 7), dt.TimeSpan);
            Assert.Equal(-1.234F, dt.Single);
            Assert.Equal(true, dt.Boolean);
            Assert.Equal((byte)255, dt.Byte);
            Assert.Equal(Enum64.SomeValue, dt.Enum64);
            Assert.Equal(Enum32.SomeValue, dt.Enum32);
            Assert.Equal(Enum16.SomeValue, dt.Enum16);
            Assert.Equal(Enum8.SomeValue, dt.Enum8);
            Assert.Equal((ushort)1234, dt.UnsignedInt16);
            Assert.Equal(1234565789U, dt.UnsignedInt32);
            Assert.Equal(1234567890123456789UL, dt.UnsignedInt64);
            Assert.Equal('a', dt.Character);
            Assert.Equal((sbyte)-128, dt.SignedByte);
            Assert.Equal(EnumU64.SomeValue, dt.EnumU64);
            Assert.Equal(EnumU32.SomeValue, dt.EnumU32);
            Assert.Equal(EnumU16.SomeValue, dt.EnumU16);
            Assert.Equal(EnumS8.SomeValue, dt.EnumS8);
        }

        return Task.CompletedTask;
    }

#if NET10_0
    [ConditionalFact]
    public override Task Can_insert_and_read_back_nullable_backed_data_types()
#else
    [Fact]
    public Task Can_insert_and_read_back_nullable_backed_data_types()
#endif
    {
        using (var context = CreateContext())
        {
            context.Set<NullableBackedDataTypes>().Add(
                new NullableBackedDataTypes
                {
                    Id = 101,
                    PartitionId = 101,
                    Int16 = -1234,
                    Int32 = -123456789,
                    Int64 = -1234567890123456789L,
                    Double = -1.23456789,
                    Decimal = -1234567890.01M,
                    DateTime = DateTime.Parse("01/01/2000 12:34:56"),
                    DateTimeOffset = new DateTimeOffset(DateTime.Parse("01/01/2000 12:34:56"), TimeSpan.FromHours(-8.0)),
                    TimeSpan = new TimeSpan(0, 10, 9, 8, 7),
                    Single = -1.234F,
                    Boolean = false,
                    Byte = 255,
                    UnsignedInt16 = 1234,
                    UnsignedInt32 = 1234565789U,
                    UnsignedInt64 = 1234567890123456789UL,
                    Character = 'a',
                    SignedByte = -128,
                    Enum64 = Enum64.SomeValue,
                    Enum32 = Enum32.SomeValue,
                    Enum16 = Enum16.SomeValue,
                    Enum8 = Enum8.SomeValue,
                    EnumU64 = EnumU64.SomeValue,
                    EnumU32 = EnumU32.SomeValue,
                    EnumU16 = EnumU16.SomeValue,
                    EnumS8 = EnumS8.SomeValue
                });

            Assert.Equal(1, context.SaveChanges());
        }

        using (var context = CreateContext())
        {
            var dt = context.Set<NullableBackedDataTypes>().Where(ndt => ndt.Id == 101).ToList().Single();

            Assert.Equal((short)-1234, dt.Int16);
            Assert.Equal(-123456789, dt.Int32);
            Assert.Equal(-1234567890123456789L, dt.Int64);
            Assert.Equal(-1.23456789, dt.Double, 8);
            Assert.Equal(-1234567890.01M, dt.Decimal, Fixture.DecimalPrecision);
            Assert.Equal(DateTime.Parse("01/01/2000 12:34:56"), dt.DateTime);
            Assert.Equal(new DateTimeOffset(DateTime.Parse("01/01/2000 12:34:56"), TimeSpan.FromHours(-8.0)), dt.DateTimeOffset);
            Assert.Equal(new TimeSpan(0, 10, 9, 8, 7), dt.TimeSpan);
            Assert.Equal(-1.234F, dt.Single);
            Assert.Equal(false, dt.Boolean);
            Assert.Equal((byte)255, dt.Byte);
            Assert.Equal(Enum64.SomeValue, dt.Enum64);
            Assert.Equal(Enum32.SomeValue, dt.Enum32);
            Assert.Equal(Enum16.SomeValue, dt.Enum16);
            Assert.Equal(Enum8.SomeValue, dt.Enum8);
            Assert.Equal((ushort)1234, dt.UnsignedInt16);
            Assert.Equal(1234565789U, dt.UnsignedInt32);
            Assert.Equal(1234567890123456789UL, dt.UnsignedInt64);
            Assert.Equal('a', dt.Character);
            Assert.Equal((sbyte)-128, dt.SignedByte);
            Assert.Equal(EnumU64.SomeValue, dt.EnumU64);
            Assert.Equal(EnumU32.SomeValue, dt.EnumU32);
            Assert.Equal(EnumU16.SomeValue, dt.EnumU16);
            Assert.Equal(EnumS8.SomeValue, dt.EnumS8);
        }

        return Task.CompletedTask;
    }

#if NET10_0
    [ConditionalFact]
#else
    [Fact]
#endif
    public override Task Can_insert_and_read_back_object_backed_data_types()
    {
        using (var context = CreateContext())
        {
            context.Set<ObjectBackedDataTypes>().Add(
                new ObjectBackedDataTypes
                {
                    Id = 101,
                    PartitionId = 101,
                    String = "TestString",
                    Bytes = [10, 9, 8, 7, 6],
                    Int16 = -1234,
                    Int32 = -123456789,
                    Int64 = -1234567890123456789L,
                    Double = -1.23456789,
                    Decimal = -1234567890.01M,
                    DateTime = DateTime.Parse("01/01/2000 12:34:56"),
                    DateTimeOffset = new DateTimeOffset(DateTime.Parse("01/01/2000 12:34:56"), TimeSpan.FromHours(-8.0)),
                    TimeSpan = new TimeSpan(0, 10, 9, 8, 7),
                    Single = -1.234F,
                    Boolean = false,
                    Byte = 255,
                    UnsignedInt16 = 1234,
                    UnsignedInt32 = 1234565789U,
                    UnsignedInt64 = 1234567890123456789UL,
                    Character = 'a',
                    SignedByte = -128,
                    Enum64 = Enum64.SomeValue,
                    Enum32 = Enum32.SomeValue,
                    Enum16 = Enum16.SomeValue,
                    Enum8 = Enum8.SomeValue,
                    EnumU64 = EnumU64.SomeValue,
                    EnumU32 = EnumU32.SomeValue,
                    EnumU16 = EnumU16.SomeValue,
                    EnumS8 = EnumS8.SomeValue
                });

            Assert.Equal(1, context.SaveChanges());
        }

        using (var context = CreateContext())
        {
            var dt = context.Set<ObjectBackedDataTypes>().Where(ndt => ndt.Id == 101).ToList().Single();

            Assert.Equal("TestString", dt.String);
            Assert.Equal([10, 9, 8, 7, 6], dt.Bytes);
            Assert.Equal((short)-1234, dt.Int16);
            Assert.Equal(-123456789, dt.Int32);
            Assert.Equal(-1234567890123456789L, dt.Int64);
            Assert.Equal(-1.23456789, dt.Double, Fixture.DoublePrecision);
            Assert.Equal(-1234567890.01M, dt.Decimal, Fixture.DecimalPrecision);
            Assert.Equal(DateTime.Parse("01/01/2000 12:34:56"), dt.DateTime);
            Assert.Equal(new DateTimeOffset(DateTime.Parse("01/01/2000 12:34:56"), TimeSpan.FromHours(-8.0)), dt.DateTimeOffset);
            Assert.Equal(new TimeSpan(0, 10, 9, 8, 7), dt.TimeSpan);
            Assert.Equal(-1.234F, dt.Single);
            Assert.Equal(false, dt.Boolean);
            Assert.Equal((byte)255, dt.Byte);
            Assert.Equal(Enum64.SomeValue, dt.Enum64);
            Assert.Equal(Enum32.SomeValue, dt.Enum32);
            Assert.Equal(Enum16.SomeValue, dt.Enum16);
            Assert.Equal(Enum8.SomeValue, dt.Enum8);
            Assert.Equal((ushort)1234, dt.UnsignedInt16);
            Assert.Equal(1234565789U, dt.UnsignedInt32);
            Assert.Equal(1234567890123456789UL, dt.UnsignedInt64);
            Assert.Equal('a', dt.Character);
            Assert.Equal((sbyte)-128, dt.SignedByte);
            Assert.Equal(EnumU64.SomeValue, dt.EnumU64);
            Assert.Equal(EnumU32.SomeValue, dt.EnumU32);
            Assert.Equal(EnumU16.SomeValue, dt.EnumU16);
            Assert.Equal(EnumS8.SomeValue, dt.EnumS8);
        }

        return Task.CompletedTask;
    }

#if NET10_0
    [ConditionalFact]
#else
    [Fact]
#endif
    public override async Task Optional_datetime_reading_null_from_database()
    {
        await using var context = CreateContext();
        var expected = (await context.Set<DateTimeEnclosure>().ToListAsync())
            .OrderBy(e => e.Id)
            .Select(e => new { DT = e.DateTimeOffset == null ? (DateTime?)null : e.DateTimeOffset.Value.DateTime.Date })
            .ToList();

        var actual = await context.Set<DateTimeEnclosure>()
            .OrderBy(e => e.Id)
            .Select(e => new { DT = e.DateTimeOffset == null ? (DateTime?)null : e.DateTimeOffset.Value.DateTime.Date })
            .ToListAsync();

        for (var i = 0; i < expected.Count; i++)
        {
            Assert.Equal(expected[i].DT, actual[i].DT);
        }
    }

#if NET10_0
    [ConditionalFact]
#else
    [Fact]
#endif
    public override async Task Object_to_string_conversion()
    {
        await using var context = CreateContext();
        var expected = (await context.Set<BuiltInDataTypes>()
                .Where(e => e.Id == 13)
                .ToListAsync())
            .Select(
                b => new
                {
                    Sbyte = b.TestSignedByte.ToString(),
                    Byte = b.TestByte.ToString(),
                    Short = b.TestInt16.ToString(),
                    Ushort = b.TestUnsignedInt16.ToString(),
                    Int = b.TestInt32.ToString(),
                    Uint = b.TestUnsignedInt32.ToString(),
                    Long = b.TestInt64.ToString(),
                    Ulong = b.TestUnsignedInt64.ToString(),
                    Decimal = b.TestDecimal.ToString("F2", CultureInfo.InvariantCulture),
                    Char = b.TestCharacter.ToString()
                })
            .First();

        Fixture.ListLoggerFactory.Clear();

        var query = await context.Set<BuiltInDataTypes>()
            .Where(e => e.Id == 13)
            .Select(
                b => new
                {
                    Sbyte = b.TestSignedByte.ToString(),
                    Byte = b.TestByte.ToString(),
                    Short = b.TestInt16.ToString(),
                    Ushort = b.TestUnsignedInt16.ToString(),
                    Int = b.TestInt32.ToString(),
                    Uint = b.TestUnsignedInt32.ToString(),
                    Long = b.TestInt64.ToString(),
                    Ulong = b.TestUnsignedInt64.ToString(),
                    Float = b.TestSingle.ToString(),
                    Double = b.TestDouble.ToString(),
                    Decimal = b.TestDecimal.ToString(),
                    Char = b.TestCharacter.ToString(),
                    DateTime = b.TestDateTime.ToString(),
                    DateTimeOffset = b.TestDateTimeOffset.ToString(),
                    TimeSpan = b.TestTimeSpan.ToString(),
                    DateOnly = b.TestDateOnly.ToString(),
                    TimeOnly = b.TestTimeOnly.ToString(),
                })
            .ToListAsync();

        var actual = Assert.Single(query);
        Assert.Equal(expected.Sbyte, actual.Sbyte);
        Assert.Equal(expected.Byte, actual.Byte);
        Assert.Equal(expected.Short, actual.Short);
        Assert.Equal(expected.Ushort, actual.Ushort);
        Assert.Equal(expected.Int, actual.Int);
        Assert.Equal(expected.Uint, actual.Uint);
        Assert.Equal(expected.Long, actual.Long);
        Assert.Equal(expected.Ulong, actual.Ulong);
        Assert.Equal(expected.Decimal, actual.Decimal);
        Assert.Equal(expected.Char, actual.Char);
    }

    [Fact(Skip = "ClickHouse does not support foreign keys")]
    public override Task Can_insert_and_read_back_with_null_binary_foreign_key()
    {
        return base.Can_insert_and_read_back_with_null_binary_foreign_key();
    }

#if NET10_0
    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override Task Can_query_using_any_data_type()
    {
        return base.Can_query_using_any_data_type();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override Task Can_query_using_any_data_type_nullable_shadow()
    {
        return base.Can_query_using_any_data_type_nullable_shadow();
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override Task Can_query_using_any_nullable_data_type()
    {
        return base.Can_query_using_any_nullable_data_type();
    }

    [ConditionalFact]
    public override Task Can_query_using_any_data_type_shadow()
#else
    [Fact]
    public Task Can_query_using_any_data_type_shadow()
#endif
    {
        using var context = CreateContext();
#if NET10_0
        var source = AddTestBuiltInDataTypes(context.Set<BuiltInDataTypesShadow>());
#else
        var source = context.Add(new BuiltInDataTypesShadow { Id = 11 });
        source.CurrentValues.SetValues(new BuiltInDataTypes
        {
            Id = 11,
            PartitionId = 1,
            TestInt16 = -1234,
            TestInt32 = -123456789,
            TestInt64 = -1234567890123456789L,
            TestDouble = -1.23456789,
            TestDecimal = -1234567890.01M,
            TestDateTime = Fixture.DefaultDateTime,
            TestDateTimeOffset = new DateTimeOffset(new DateTime(), TimeSpan.FromHours(-8)),
            TestTimeSpan = new TimeSpan(0, 10, 9, 8, 7),
            TestDateOnly = new DateOnly(2020, 3, 1),
            TestTimeOnly = new TimeOnly(12, 30, 45, 123),
            TestSingle = -1.234F,
            TestBoolean = true,
            TestByte = 255,
            TestUnsignedInt16 = 1234,
            TestUnsignedInt32 = 1234565789U,
            TestUnsignedInt64 = 1234567890123456789UL,
            TestCharacter = 'a',
            TestSignedByte = -128,
            Enum64 = Enum64.SomeValue,
            Enum32 = Enum32.SomeValue,
            Enum16 = Enum16.SomeValue,
            Enum8 = Enum8.SomeValue,
            EnumU64 = EnumU64.SomeValue,
            EnumU32 = EnumU32.SomeValue,
            EnumU16 = EnumU16.SomeValue,
            EnumS8 = EnumS8.SomeValue
        });
#endif

        Assert.Equal(1, context.SaveChanges());

        QueryBuiltInDataTypesTest(source);

        return Task.CompletedTask;
    }

    [Fact(Skip = ClickHouseSkipReasons.Tbd)]
    public override Task Can_read_back_mapped_enum_from_collection_first_or_default()
    {
        return base.Can_read_back_mapped_enum_from_collection_first_or_default();
    }

    [Fact(Skip = "ClickHouse does not support foreign keys")]
    public override Task Can_insert_and_read_back_with_null_string_foreign_key()
    {
        return base.Can_insert_and_read_back_with_null_string_foreign_key();
    }

#if NET10_0
    [ConditionalFact]
#else
    [Fact]
#endif
    public async Task ByteSwap()
    {
        var entity = new BuiltInDataTypes
        {
            Id = 101,
            PartitionId = 101,
            TestSignedByte = -128,
            TestInt16 = -32768,
            TestInt32 = -2147483648,
            TestInt64 = -9223372036854775808L,
            TestByte = 255,
            TestUnsignedInt16 = 65535,
            TestUnsignedInt32 = 4294967295U,
            TestUnsignedInt64 = 18446744073709551615UL,
        };
        
        await using var context = CreateContext();
        context.Set<BuiltInDataTypes>().Add(entity);

        Assert.Equal(1, await context.SaveChangesAsync());
        
        var swaped = await context.Set<BuiltInDataTypes>()
            .Where(e => e.Id == 101)
            .Select(e => new
            {
                Int8 = BinaryPrimitives.ReverseEndianness(e.TestSignedByte),
                Int16 = BinaryPrimitives.ReverseEndianness(e.TestInt16),
                Int32 = BinaryPrimitives.ReverseEndianness(e.TestInt32),
                Int64 = BinaryPrimitives.ReverseEndianness(e.TestInt64),
                UInt8 = BinaryPrimitives.ReverseEndianness(e.TestByte),
                UInt16 = BinaryPrimitives.ReverseEndianness(e.TestUnsignedInt16),
                UInt32 = BinaryPrimitives.ReverseEndianness(e.TestUnsignedInt32),
                UInt64 = BinaryPrimitives.ReverseEndianness(e.TestUnsignedInt64)
            })
            .SingleAsync();

        Assert.Equal(BinaryPrimitives.ReverseEndianness(entity.TestSignedByte), swaped.Int8);
        Assert.Equal(BinaryPrimitives.ReverseEndianness(entity.TestInt16), swaped.Int16);
        Assert.Equal(BinaryPrimitives.ReverseEndianness(entity.TestInt32), swaped.Int32);
        Assert.Equal(BinaryPrimitives.ReverseEndianness(entity.TestInt64), swaped.Int64);

        Assert.Equal(BinaryPrimitives.ReverseEndianness(entity.TestByte), swaped.UInt8);
        Assert.Equal(BinaryPrimitives.ReverseEndianness(entity.TestUnsignedInt16), swaped.UInt16);
        Assert.Equal(BinaryPrimitives.ReverseEndianness(entity.TestUnsignedInt32), swaped.UInt32);
        Assert.Equal(BinaryPrimitives.ReverseEndianness(entity.TestUnsignedInt64), swaped.UInt64);
    }

    private void QueryBuiltInDataTypesTest<TEntity>(EntityEntry<TEntity> source)
        where TEntity : BuiltInDataTypesBase
    {
        using var context = CreateContext();
        var set = context.Set<TEntity>();
        var entity = set.Where(e => e.Id == 11).ToList().Single();
        var entityType = context.Model.FindEntityType(typeof(TEntity));

        var param1 = (short)-1234;
        Assert.Same(
            entity,
            set.Where(e => e.Id == 11 && EF.Property<short>(e, nameof(BuiltInDataTypes.TestInt16)) == param1).ToList().Single());

        var param2 = -123456789;
        Assert.Same(
            entity,
            set.Where(e => e.Id == 11 && EF.Property<int>(e, nameof(BuiltInDataTypes.TestInt32)) == param2).ToList().Single());

        var param3 = -1234567890123456789L;
        if (Fixture.IntegerPrecision == 64)
        {
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<long>(e, nameof(BuiltInDataTypes.TestInt64)) == param3).ToList().Single());
        }

        double? param4 = -1.23456789;
        if (Fixture.StrictEquality)
        {
            Assert.Same(
                entity, set.Where(
                    e => e.Id == 11
                         && EF.Property<double>(e, nameof(BuiltInDataTypes.TestDouble)) == param4).ToList().Single());
        }
        else if (Fixture.SupportsDecimalComparisons)
        {
            double? param4l = -1.234567891;
            double? param4h = -1.234567889;
            Assert.Same(
                entity, set.Where(
                        e => e.Id == 11
                             && (EF.Property<double>(e, nameof(BuiltInDataTypes.TestDouble)) == param4
                                 || (EF.Property<double>(e, nameof(BuiltInDataTypes.TestDouble)) > param4l
                                     && EF.Property<double>(e, nameof(BuiltInDataTypes.TestDouble)) < param4h)))
                    .ToList().Single());
        }

        var param5 = -1234567890.01M;
        Assert.Same(
            entity,
            set.Where(e => e.Id == 11 && EF.Property<decimal>(e, nameof(BuiltInDataTypes.TestDecimal)) == param5).ToList()
                .Single());

        var param6 = Fixture.DefaultDateTime;
        Assert.Same(
            entity,
            set.Where(e => e.Id == 11 && EF.Property<DateTime>(e, nameof(BuiltInDataTypes.TestDateTime)) == param6).ToList()
                .Single());

        if (entityType!.FindProperty(nameof(BuiltInDataTypes.TestDateTimeOffset)) != null)
        {
            var param7 = new DateTimeOffset(new DateTime(), TimeSpan.FromHours(-8.0));
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<DateTimeOffset>(e, nameof(BuiltInDataTypes.TestDateTimeOffset)) == param7)
                    .ToList().Single());
        }

        if (entityType!.FindProperty(nameof(BuiltInDataTypes.TestTimeSpan)) != null)
        {
            var param8 = new TimeSpan(0, 10, 9, 8, 7);
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<TimeSpan>(e, nameof(BuiltInDataTypes.TestTimeSpan)) == param8).ToList()
                    .Single());
        }

        var param9 = -1.234F;
        if (Fixture.StrictEquality)
        {
            Assert.Same(
                entity, set.Where(
                    e => e.Id == 11
                         && EF.Property<float>(e, nameof(BuiltInDataTypes.TestSingle)) == param9).ToList().Single());
        }
        else if (Fixture.SupportsDecimalComparisons)
        {
            var param9l = -1.2341F;
            var param9h = -1.2339F;
            Assert.Same(
                entity, set.Where(
                    e => e.Id == 11
                         && (EF.Property<float>(e, nameof(BuiltInDataTypes.TestSingle)) == param9
                             || (EF.Property<float>(e, nameof(BuiltInDataTypes.TestSingle)) > param9l
                                 && EF.Property<float>(e, nameof(BuiltInDataTypes.TestSingle)) < param9h))).ToList().Single());
        }

        var param10 = true;
        Assert.Same(
            entity,
            set.Where(e => e.Id == 11 && EF.Property<bool>(e, nameof(BuiltInDataTypes.TestBoolean)) == param10).ToList().Single());

        if (entityType.FindProperty(nameof(BuiltInDataTypes.TestByte)) != null)
        {
            var param11 = (byte)255;
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<byte>(e, nameof(BuiltInDataTypes.TestByte)) == param11).ToList().Single());
        }

        var param12 = Enum64.SomeValue;
        Assert.Same(
            entity,
            set.Where(e => e.Id == 11 && EF.Property<Enum64>(e, nameof(BuiltInDataTypes.Enum64)) == param12).ToList().Single());

        var param13 = Enum32.SomeValue;
        Assert.Same(
            entity,
            set.Where(e => e.Id == 11 && EF.Property<Enum32>(e, nameof(BuiltInDataTypes.Enum32)) == param13).ToList().Single());

        var param14 = Enum16.SomeValue;
        Assert.Same(
            entity,
            set.Where(e => e.Id == 11 && EF.Property<Enum16>(e, nameof(BuiltInDataTypes.Enum16)) == param14).ToList().Single());

        if (entityType.FindProperty(nameof(BuiltInDataTypes.Enum8)) != null)
        {
            var param15 = Enum8.SomeValue;
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<Enum8>(e, nameof(BuiltInDataTypes.Enum8)) == param15).ToList().Single());
        }

        if (entityType.FindProperty(nameof(BuiltInDataTypes.TestUnsignedInt16)) != null)
        {
            var param16 = (ushort)1234;
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<ushort>(e, nameof(BuiltInDataTypes.TestUnsignedInt16)) == param16).ToList()
                    .Single());
        }

        if (entityType.FindProperty(nameof(BuiltInDataTypes.TestUnsignedInt32)) != null)
        {
            var param17 = 1234565789U;
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<uint>(e, nameof(BuiltInDataTypes.TestUnsignedInt32)) == param17).ToList()
                    .Single());
        }

        if (entityType.FindProperty(nameof(BuiltInDataTypes.TestUnsignedInt64)) != null)
        {
            var param18 = 1234567890123456789UL;
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<ulong>(e, nameof(BuiltInDataTypes.TestUnsignedInt64)) == param18).ToList()
                    .Single());
        }

        if (entityType.FindProperty(nameof(BuiltInDataTypes.TestCharacter)) != null)
        {
            var param19 = 'a';
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<char>(e, nameof(BuiltInDataTypes.TestCharacter)) == param19).ToList()
                    .Single());
        }

        if (entityType.FindProperty(nameof(BuiltInDataTypes.TestSignedByte)) != null)
        {
            var param20 = (sbyte)-128;
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<sbyte>(e, nameof(BuiltInDataTypes.TestSignedByte)) == param20).ToList()
                    .Single());
        }

        if (entityType.FindProperty(nameof(BuiltInDataTypes.EnumU64)) != null)
        {
            var param21 = EnumU64.SomeValue;
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<EnumU64>(e, nameof(BuiltInDataTypes.EnumU64)) == param21).ToList()
                    .Single());
        }

        if (entityType.FindProperty(nameof(BuiltInDataTypes.EnumU32)) != null)
        {
            var param22 = EnumU32.SomeValue;
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<EnumU32>(e, nameof(BuiltInDataTypes.EnumU32)) == param22).ToList()
                    .Single());
        }

        if (entityType.FindProperty(nameof(BuiltInDataTypes.EnumU16)) != null)
        {
            var param23 = EnumU16.SomeValue;
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<EnumU16>(e, nameof(BuiltInDataTypes.EnumU16)) == param23).ToList()
                    .Single());
        }

        if (entityType.FindProperty(nameof(BuiltInDataTypes.EnumS8)) != null)
        {
            var param24 = EnumS8.SomeValue;
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<EnumS8>(e, nameof(BuiltInDataTypes.EnumS8)) == param24).ToList().Single());
        }

        if (UnwrapNullableType(entityType.FindProperty(nameof(BuiltInDataTypes.Enum64))?.GetProviderClrType()) == typeof(long))
        {
            var param25 = 1;
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<Enum64>(e, nameof(BuiltInDataTypes.Enum64)) == (Enum64)param25).ToList()
                    .Single());
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && (int)EF.Property<Enum64>(e, nameof(BuiltInDataTypes.Enum64)) == param25).ToList()
                    .Single());
        }

        if (UnwrapNullableType(entityType.FindProperty(nameof(BuiltInDataTypes.Enum32))?.GetProviderClrType()) == typeof(int))
        {
            var param26 = 1;
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<Enum32>(e, nameof(BuiltInDataTypes.Enum32)) == (Enum32)param26).ToList()
                    .Single());
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && (int)EF.Property<Enum32>(e, nameof(BuiltInDataTypes.Enum32)) == param26).ToList()
                    .Single());
        }

        if (UnwrapNullableType(entityType.FindProperty(nameof(BuiltInDataTypes.Enum16))?.GetProviderClrType()) == typeof(short))
        {
            var param27 = 1;
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<Enum16>(e, nameof(BuiltInDataTypes.Enum16)) == (Enum16)param27).ToList()
                    .Single());
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && (int)EF.Property<Enum16>(e, nameof(BuiltInDataTypes.Enum16)) == param27).ToList()
                    .Single());
        }

        if (UnwrapNullableType(entityType.FindProperty(nameof(BuiltInDataTypes.Enum8))?.GetProviderClrType()) == typeof(byte))
        {
            var param28 = 1;
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && EF.Property<Enum8>(e, nameof(BuiltInDataTypes.Enum8)) == (Enum8)param28).ToList()
                    .Single());
            Assert.Same(
                entity,
                set.Where(e => e.Id == 11 && (int)EF.Property<Enum8>(e, nameof(BuiltInDataTypes.Enum8)) == param28).ToList()
                    .Single());
        }

        AssertProperties(source, context, entity);
    }

    private void AssertProperties<TEntity>(EntityEntry<TEntity> source, DbContext context, TEntity entity) where TEntity: class
    {
        foreach (var propertyEntry in context.Entry(entity).Properties)
        {
            if (propertyEntry.Metadata.ValueGenerated != ValueGenerated.Never)
            {
                continue;
            }

            if (propertyEntry.CurrentValue is double)
            {
                Assert.Equal(
                    source.Property<double>(propertyEntry.Metadata.Name).CurrentValue,
                    (double)propertyEntry.CurrentValue,
                    Fixture.DoublePrecision);
            }
            else if (propertyEntry.CurrentValue is decimal)
            {
                Assert.Equal(
                    source.Property<decimal>(propertyEntry.Metadata.Name).CurrentValue,
                    (decimal)propertyEntry.CurrentValue,
                    Fixture.DecimalPrecision);
            }
            else if (propertyEntry.CurrentValue is Array && source.Property(propertyEntry.Metadata.Name).CurrentValue is null)
            {
                Assert.Empty((IEnumerable)propertyEntry.CurrentValue);
            }
            else
            {
                Assert.Equal(
                    source.Property(propertyEntry.Metadata.Name).CurrentValue,
                    propertyEntry.CurrentValue);
            }
        }
    }

    private static Type? UnwrapNullableType(Type? type)
        => type == null ? null : Nullable.GetUnderlyingType(type) ?? type;

    public class BuiltInDataTypesClickHouseFixture : BuiltInDataTypesFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory => ClickHouseTestStoreFactory.Instance;

        public override bool StrictEquality => false;

        public override bool SupportsAnsi => true;

        public override bool SupportsUnicodeToAnsiConversion => false;

        public override bool SupportsLargeStringComparisons => false;

        public override bool SupportsBinaryKeys => false;

        public override bool SupportsDecimalComparisons => true;

        public override DateTime DefaultDateTime => DateTime.UnixEpoch;

        public override bool PreservesDateTimeKind => true;

        public int DecimalPrecision { get; set; } = 1;

        public int DoublePrecision { get; set; } = 8;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);

            modelBuilder.Entity<MaxLengthDataTypes>().Property(e => e.ByteArray5).IsRequired();
            modelBuilder.Entity<MaxLengthDataTypes>().Property(e => e.ByteArray9000).IsRequired();
            modelBuilder.Entity<BuiltInDataTypes>().Property(e => e.TestDecimal).HasPrecision(18, 4);
            modelBuilder.Entity<BuiltInNullableDataTypes>().Property(e => e.TestNullableDecimal).HasPrecision(18, 4);
            modelBuilder.Entity<NonNullableBackedDataTypes>().Property(e => e.Decimal).HasPrecision(18, 4);
            modelBuilder.Entity<NullableBackedDataTypes>().Property(e => e.Decimal).HasPrecision(18, 4);
#if NET10_0
            modelBuilder.Entity<BuiltInNullableDataTypes>().Ignore(e => e.TestByteArray);
#endif
            modelBuilder.Entity<ObjectBackedDataTypes>().Property(e => e.Bytes).IsRequired();
            modelBuilder.Entity<ObjectBackedDataTypes>().Property(e => e.Decimal).HasPrecision(18, 4);
#if NET10_0
            modelBuilder.Entity<BuiltInDataTypesShadow>().Property("TestDecimal").HasPrecision(18, 4);
#else
            modelBuilder.Entity<BuiltInDataTypesShadow>(builder =>
            {
                foreach (var property in modelBuilder.Entity<BuiltInDataTypes>().Metadata.GetProperties())
                {
                    if (property.Name != nameof(BuiltInDataTypes.Id))
                    {
                        builder.Property(property.ClrType, property.Name);
                    }
                }

                builder.Property(e => e.Id).ValueGeneratedNever();
                builder.Property<decimal>(nameof(BuiltInDataTypes.TestDecimal)).HasPrecision(18, 4);
            });
#endif
        }

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
        {
            return base.AddOptions(builder)
                .ConfigureWarnings(w => w
                    .Ignore(ClickHouseEventId.ForeignKeyCreationIgnored)
                    .Ignore(ClickHouseEventId.ForeignKeyRemovalIgnored));
        }
    }
}
