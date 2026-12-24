using ClickHouse.Driver.ADO.Parameters;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Storage.Json;
using System;
using System.Data.Common;
using System.Globalization;

namespace ClickHouse.EntityFrameworkCore.Storage.Internal.Mapping;

public class ClickHouseDateTimeTypeMapping : RelationalTypeMapping
{
    private const string Format = "yyyy'-'MM'-'dd'T'HH':'mm':'ss";

    public static ClickHouseDateTimeTypeMapping DateTime { get; } = new("DateTime", StoreTypePostfix.None);
    public static ClickHouseDateTimeTypeMapping Default { get; } = new("DateTime64", StoreTypePostfix.Precision, 7);

    public ClickHouseDateTimeTypeMapping(string storeType, StoreTypePostfix storeTypePostfix, int? precision = null)
        : base(
            new RelationalTypeMappingParameters(
                new CoreTypeMappingParameters(
                    typeof(DateTime),
                    jsonValueReaderWriter: JsonDateTimeReaderWriter.Instance),
                storeType,
                dbType: System.Data.DbType.DateTime,
                storeTypePostfix: storeTypePostfix,
                precision: precision))
    {
    }

    protected ClickHouseDateTimeTypeMapping(RelationalTypeMappingParameters parameters) : base(parameters)
    {
    }

    protected override RelationalTypeMapping Clone(RelationalTypeMappingParameters parameters)
    {
        return new ClickHouseDateTimeTypeMapping(parameters);
    }

    protected override void ConfigureParameter(DbParameter parameter)
    {
        ((ClickHouseDbParameter)parameter).ClickHouseType = GetStoreType(parameter.Value);
    }

    protected override string GenerateNonNullSqlLiteral(object value)
    {
        DateTime dateTime = (DateTime)value;
        string format = Format;

        if (Precision is > 0 and <= 7)
        {
            format = format + '.' + new string('f', Precision.Value);
        }

        return $"'{dateTime.ToString(format, CultureInfo.InvariantCulture)}'";
    }

    protected virtual string GetStoreType(bool? isNullable)
    {
        return isNullable == true ? $"Nullable({StoreType})" : StoreType;
    }

    protected virtual string GetStoreType(object? parameterValue)
    {
        return GetStoreType(parameterValue == null || parameterValue == DBNull.Value);
    }
}
