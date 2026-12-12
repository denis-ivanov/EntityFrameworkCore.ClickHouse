using ClickHouse.Driver.ADO.Parameters;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Data.Common;

namespace ClickHouse.EntityFrameworkCore.Storage.Internal.Mapping;

public class ClickHouseVariantTypeMapping : RelationalTypeMapping
{
    private readonly IRelationalTypeMappingSource _mappingSource;

    public ClickHouseVariantTypeMapping(string storeType, IRelationalTypeMappingSource mappingSource)
        : base(storeType, typeof(object), System.Data.DbType.Object)
    {
        _mappingSource = mappingSource;
    }

    private ClickHouseVariantTypeMapping(RelationalTypeMappingParameters parameters, IRelationalTypeMappingSource mappingSource)
        : base(parameters)
    {
        _mappingSource = mappingSource;
    }

    protected override RelationalTypeMapping Clone(RelationalTypeMappingParameters parameters)
        => new ClickHouseVariantTypeMapping(parameters, _mappingSource);

    protected override void ConfigureParameter(DbParameter parameter)
        => ((ClickHouseDbParameter)parameter).ClickHouseType = StoreType;

    protected override string GenerateNonNullSqlLiteral(object value)
    {
        var mapping = _mappingSource.GetMapping(value.GetType());
        var literal = mapping.GenerateSqlLiteral(value).Replace("\\", "\\\\", StringComparison.Ordinal);
        
        // Type the literal before widening it. For example, ClickHouse infers 42 as UInt8
        // and would parse '42' as a number if cast directly to Variant(Int32, String).
        var type = value is string ? "Variant(String)" : mapping.StoreType;
        
        return $"CAST(CAST({literal} AS {type}) AS {StoreType})";
    }
}
