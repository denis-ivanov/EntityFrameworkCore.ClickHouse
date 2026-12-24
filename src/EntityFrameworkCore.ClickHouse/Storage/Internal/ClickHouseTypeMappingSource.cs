using ClickHouse.Driver.Types.Grammar;
using ClickHouse.EntityFrameworkCore.Extensions;
using ClickHouse.EntityFrameworkCore.Storage.Internal.Mapping;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Storage.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace ClickHouse.EntityFrameworkCore.Storage.Internal;

public class ClickHouseTypeMappingSource : RelationalTypeMappingSource
{
    private static readonly RelationalTypeMapping StringTypeMapping = new ClickHouseStringTypeMapping();
    private static readonly RelationalTypeMapping BoolTypeMapping = new ClickHouseBoolTypeMapping();
    private static readonly RelationalTypeMapping ByteTypeMapping = new ClickHouseByteTypeMapping();
    private static readonly RelationalTypeMapping CharTypeMapping = new ClickHouseCharTypeMapping();
    private static readonly RelationalTypeMapping Int8TypeMapping = new ClickHouseInt8TypeMapping();
    private static readonly RelationalTypeMapping Int16TypeMapping = new ClickHouseInt16TypeMapping();
    private static readonly RelationalTypeMapping Int32TypeMapping = new ClickHouseInt32TypeMapping();
    private static readonly RelationalTypeMapping Int64TypeMapping = new ClickHouseInt64TypeMapping();
    private static readonly RelationalTypeMapping Int128TypeMapping = new ClickHouseInt128TypeMapping();
    private static readonly RelationalTypeMapping UInt16TypeMapping = new ClickHouseUInt16TypeMapping();
    private static readonly RelationalTypeMapping UInt32TypeMapping = new ClickHouseUInt32TypeMapping();
    private static readonly RelationalTypeMapping UInt64TypeMapping = new ClickHouseUInt64TypeMapping();
    private static readonly RelationalTypeMapping UInt128TypeMapping = new ClickHouseUInt128TypeMapping();
    private static readonly RelationalTypeMapping Float64TypeMapping = new ClickHouseFloat64TypeMapping();
    private static readonly RelationalTypeMapping Float32TypeMapping = new ClickHouseFloat32TypeMapping();
    private static readonly RelationalTypeMapping UuidTypeMapping = new ClickHouseUuidTypeMapping();
    private static readonly RelationalTypeMapping IPv4TypeMapping = new ClickHouseIPv4TypeMapping();
    private static readonly RelationalTypeMapping IPv6TypeMapping = new ClickHouseIPv6TypeMapping();
    private static readonly RelationalTypeMapping JsonTypeMapping = new ClickHouseJsonTypeMapping();
    private static readonly RelationalTypeMapping StructuralJsonMapping = new ClickHouseJsonTypeMapping(typeof(JsonTypePlaceholder));
    private static readonly RelationalTypeMapping s_structuralJsonTextMapping = new ClickHouseJsonTypeMapping(typeof(JsonTypePlaceholder), "String");

    private static readonly Dictionary<Type, RelationalTypeMapping> ClrTypeMappings = new()
    {
        { typeof(string), StringTypeMapping },
        { typeof(bool), BoolTypeMapping },
        { typeof(byte), ByteTypeMapping },
        { typeof(char), CharTypeMapping },
        { typeof(int), Int32TypeMapping },
        { typeof(ulong), UInt64TypeMapping },
        { typeof(UInt128), UInt128TypeMapping },
        { typeof(long), Int64TypeMapping },
        { typeof(Int128), Int128TypeMapping },
        { typeof(sbyte), Int8TypeMapping },
        { typeof(short), Int16TypeMapping },
        { typeof(uint), UInt32TypeMapping },
        { typeof(ushort), UInt16TypeMapping },
        { typeof(DateTime), ClickHouseDateTimeTypeMapping.Default },
        { typeof(DateOnly), ClickHouseDateTypeMapping.Default },
        { typeof(double), Float64TypeMapping },
        { typeof(float), Float32TypeMapping },
        { typeof(Guid), UuidTypeMapping },
        { typeof(IPAddress), IPv6TypeMapping },
        { typeof(JsonElement), JsonTypeMapping }
    };

    private static readonly Dictionary<string, RelationalTypeMapping> AliasTypeMapping = new(StringComparer.InvariantCultureIgnoreCase)
    {
        // https://clickhouse.com/docs/en/sql-reference/data-types/string
        ["String"] = StringTypeMapping,
        ["LONGTEXT"] = StringTypeMapping,
        ["MEDIUMTEXT"] = StringTypeMapping,
        ["TINYTEXT"] = StringTypeMapping,
        ["TEXT"] = StringTypeMapping,
        ["LONGBLOB"] = StringTypeMapping,
        ["MEDIUMBLOB"] = StringTypeMapping,
        ["TINYBLOB"] = StringTypeMapping,
        ["BLOB"] = StringTypeMapping,
        ["VARCHAR"] = StringTypeMapping,
        ["CHAR"] = StringTypeMapping,
        ["FixedString(1)"] = CharTypeMapping,

        // https://clickhouse.com/docs/en/sql-reference/data-types/int-uint
        ["Int8"] = Int8TypeMapping,
        ["TINYINT"] = Int8TypeMapping,
        ["INT1"] = Int8TypeMapping,
        ["BYTE"] = Int8TypeMapping,
        ["TINYINT SIGNED"] = Int8TypeMapping,
        ["INT1 SIGNED"] = Int8TypeMapping,

        ["Int16"] = Int16TypeMapping,
        ["SMALLINT"] = Int16TypeMapping,
        ["SMALLINT SIGNED"] = Int16TypeMapping,

        ["Int32"] = Int32TypeMapping,
        ["INTEGER"] = Int32TypeMapping,
        ["MEDIUMINT"] = Int32TypeMapping,
        ["MEDIUMINT SIGNED"] = Int32TypeMapping,
        ["INT SIGNED"] = Int32TypeMapping,
        ["INTEGER SIGNED"] = Int32TypeMapping,

        ["Int64"] = Int64TypeMapping,
        ["Int128"] = Int128TypeMapping,
        ["BIGINT"] = Int64TypeMapping,
        ["SIGNED"] = Int64TypeMapping,
        ["BIGINT SIGNED"] = Int64TypeMapping,
        ["TIME"] = Int64TypeMapping,

        ["UInt8"] = ByteTypeMapping,
        ["TINYINT UNSIGNED"] = ByteTypeMapping,
        ["INT1 UNSIGNED"] = ByteTypeMapping,

        ["UInt16"] = UInt16TypeMapping,
        ["SMALLINT UNSIGNED"] = UInt16TypeMapping,

        ["UInt32"] = UInt32TypeMapping,
        ["MEDIUMINT UNSIGNED"] = UInt32TypeMapping,
        ["INT UNSIGNED"] = UInt32TypeMapping,
        ["INTEGER UNSIGNED"] = UInt32TypeMapping,

        ["UInt64"] = UInt64TypeMapping,
        ["UInt128"] = UInt128TypeMapping,
        ["UNSIGNED"] = UInt64TypeMapping,
        ["BIGINT UNSIGNED"] = UInt64TypeMapping,
        ["BIT"] = UInt64TypeMapping,
        ["SET"] = UInt64TypeMapping,

        // UInt256

        // https://clickhouse.com/docs/en/sql-reference/data-types/float
        ["Float32"] = Float32TypeMapping,
        ["FLOAT"] = Float32TypeMapping,
        ["REAL"] = Float32TypeMapping,
        ["SINGLE"] = Float32TypeMapping,

        ["Float64"] = Float64TypeMapping,
        ["DOUBLE"] = Float64TypeMapping,
        ["DOUBLE PRECISION"] = Float64TypeMapping,

        ["bool"] = BoolTypeMapping,

        ["UUID"] = UuidTypeMapping,
        ["IPv4"] = IPv4TypeMapping,
        ["IPv6"] = IPv6TypeMapping,

        ["Date"] = ClickHouseDateTypeMapping.Date,
        ["Date32"] = ClickHouseDateTypeMapping.Default,
        [ClickHouseDateTimeTypeMapping.DateTime.StoreType] = ClickHouseDateTimeTypeMapping.DateTime,
        [ClickHouseDateTimeTypeMapping.Default.StoreType] = ClickHouseDateTimeTypeMapping.Default,
        ["Json"] = JsonTypeMapping
    };

    public ClickHouseTypeMappingSource(TypeMappingSourceDependencies dependencies, RelationalTypeMappingSourceDependencies relationalDependencies)
        : base(dependencies, relationalDependencies)
    {
    }

    public override RelationalTypeMapping? FindMapping(Type type)
    {
        return FindMapping(new RelationalTypeMappingInfo(type)) ?? base.FindMapping(type);
    }

    protected override RelationalTypeMapping? FindMapping(in RelationalTypeMappingInfo mappingInfo)
    {
        if (mappingInfo.StoreTypeName is { } ipStoreType)
        {
            var nullable = ipStoreType.StartsWith("Nullable(", StringComparison.OrdinalIgnoreCase)
                && ipStoreType.EndsWith(')');
            var underlyingType = nullable ? ipStoreType[9..^1].Trim() : ipStoreType;
            if (string.Equals(underlyingType, "IPv4", StringComparison.OrdinalIgnoreCase)
                || string.Equals(underlyingType, "IPv6", StringComparison.OrdinalIgnoreCase))
            {
                return mappingInfo.ClrType is null || mappingInfo.ClrType == typeof(IPAddress)
                    ? string.Equals(underlyingType, "IPv4", StringComparison.OrdinalIgnoreCase)
                        ? IPv4TypeMapping
                        : IPv6TypeMapping
                    : null;
            }

            if (mappingInfo.ClrType == typeof(IPAddress))
            {
                return null;
            }
        }

        if (mappingInfo.StoreTypeName is string storeType && storeType.IsVariant())
        {
            return mappingInfo.ClrType == null || mappingInfo.ClrType == typeof(object)
                ? new ClickHouseVariantTypeMapping(storeType, this)
                : null;
        }

        if (mappingInfo.ClrType == typeof(JsonTypePlaceholder))
        {
            if (string.Equals(mappingInfo.StoreTypeName, s_structuralJsonTextMapping.StoreType, StringComparison.OrdinalIgnoreCase))
            {
                return s_structuralJsonTextMapping;
            }

            return string.IsNullOrEmpty(mappingInfo.StoreTypeName)
                || string.Equals(mappingInfo.StoreTypeName, StructuralJsonMapping.StoreType, StringComparison.OrdinalIgnoreCase)
                    ? StructuralJsonMapping
                    : null;
        }

        RelationalTypeMapping? mapping = FindExistingMapping(mappingInfo)
            ?? FindFixedStringTypeMapping(mappingInfo)
            ?? FindTupleArrayMapping(mappingInfo)
            ?? FindMapMapping(mappingInfo)
            ?? FindArrayMapping(mappingInfo)
            ?? FindTupleMapping(mappingInfo)
            ?? FindDecimalMapping(mappingInfo)
            ?? base.FindMapping(in mappingInfo);

        return mapping == null ? null : WithJsonReaderWriter(mapping);
    }

    private RelationalTypeMapping WithJsonReaderWriter(RelationalTypeMapping mapping)
    {
        if (mapping.JsonValueReaderWriter == null
            && Dependencies.JsonValueReaderWriterSource.FindReaderWriter(mapping.ClrType) is JsonValueReaderWriter readerWriter)
        {
            return (RelationalTypeMapping)mapping.WithComposedConverter(null, jsonValueReaderWriter: readerWriter);
        }

        return mapping;
    }

    private RelationalTypeMapping? FindExistingMapping(in RelationalTypeMappingInfo mappingInfo)
    {
        if (string.Equals(mappingInfo.StoreTypeNameBase, "DateTime64", StringComparison.OrdinalIgnoreCase))
        {
            return ClickHouseDateTimeTypeMapping.Default.WithTypeMappingInfo(mappingInfo);
        }

        if (string.Equals(mappingInfo.StoreTypeNameBase, "Date32", StringComparison.OrdinalIgnoreCase))
        {
            return ClickHouseDateTypeMapping.Default.WithTypeMappingInfo(mappingInfo);
        }

        if (!string.IsNullOrWhiteSpace(mappingInfo.StoreTypeNameBase) &&
            AliasTypeMapping.TryGetValue(mappingInfo.StoreTypeNameBase, out var mapAsAlias1))
        {
            return mapAsAlias1;
        }

        if (!string.IsNullOrWhiteSpace(mappingInfo.StoreTypeName) &&
            AliasTypeMapping.TryGetValue(mappingInfo.StoreTypeName, out var mapAsAlias2))
        {
            return mapAsAlias2;
        }

        if (string.Equals("Time", mappingInfo.StoreTypeNameBase, StringComparison.InvariantCultureIgnoreCase) ||
            string.Equals("Time64", mappingInfo.StoreTypeNameBase, StringComparison.InvariantCultureIgnoreCase))
        {
            return new ClickHouseTimeTypeMapping(
                mappingInfo.ClrType ?? typeof(TimeSpan),
                mappingInfo.StoreTypeName!,
                mappingInfo.Precision ?? ClickHouseTimeTypeMapping.MaxPrecision);
        }

        if (mappingInfo.ClrType == typeof(TimeSpan) || mappingInfo.ClrType == typeof(TimeOnly))
        {
            return new ClickHouseTimeTypeMapping(
                mappingInfo.ClrType,
                "Time64",
                mappingInfo.Precision ?? ClickHouseTimeTypeMapping.MaxPrecision);
        }

        if (mappingInfo.ClrType != null && ClrTypeMappings.TryGetValue(mappingInfo.ClrType, out var map))
        {
            return map;
        }

        return null;
    }

    private RelationalTypeMapping? FindTupleArrayMapping(in RelationalTypeMappingInfo mappingInfo)
    {
        if (mappingInfo is not
            {
                StoreTypeNameBase: "Nested" or "Array",
                StoreTypeName: { } storeType,
                ClrType: { IsSZArray: true } arrayType
            })
        {
            return null;
        }

        var tupleType = arrayType.GetElementType()!;

        bool useInterfaceTuple = tupleType == typeof(ITuple);

        if (!useInterfaceTuple
            && (tupleType is not { IsGenericType: true, Namespace: "System" }
                || !tupleType.Name.StartsWith("Tuple`", StringComparison.Ordinal)))
        {
            return null;
        }

        var tupleNode = Parser.Parse(storeType);

        if (tupleNode is { Value: "Array", ChildNodes: [{ Value: "Tuple" } elementNode] })
        {
            tupleNode = elementNode;
        }
        else if (tupleNode?.Value != "Nested")
        {
            return null;
        }

        // Wide and empty tuples are exposed by the driver through ITuple.
        int fieldCount = tupleNode.ChildNodes.Count;

        if ((fieldCount == 0 && tupleNode.Value == "Nested") || (fieldCount > 7 && !useInterfaceTuple))
        {
            return null;
        }

        var elementMapping = useInterfaceTuple
            ? FindInterfaceTupleMapping(tupleNode.ChildNodes)
            : FindTupleMapping(tupleType, fieldCount);

        return elementMapping == null ? null : CreateArrayMapping(mappingInfo, storeType, elementMapping, arrayType);
    }

    private RelationalTypeMapping? FindInterfaceTupleMapping(IList<SyntaxTreeNode> fields)
    {
        var mappings = new RelationalTypeMapping[fields.Count];

        for (var i = 0; i < fields.Count; i++)
        {
            if (FindTupleFieldMapping(fields[i]) is not { } mapping)
            {
                return null;
            }

            mappings[i] = mapping;
        }

        return new ClickHouseTupleTypeMapping(typeof(ITuple), mappings);
    }

    private RelationalTypeMapping? FindTupleFieldMapping(SyntaxTreeNode field)
    {
        var definition = field.ToString();

        int typeStart = field.Value.AsSpan().LastIndexOfAny(" \t\r\n") + 1;

        if (typeStart > 0 && FindMapping(definition) is { } aliasMapping)
        {
            return aliasMapping;
        }

        var typeName = field.Value.AsSpan(typeStart);

        if ((typeName.SequenceEqual("Nullable") || typeName.SequenceEqual("LowCardinality"))
            && field.ChildNodes is [var underlyingType])
        {
            return FindTupleFieldMapping(underlyingType);
        }

        return FindMapping(definition[typeStart..]);
    }

    private RelationalTypeMapping? FindArrayMapping(in RelationalTypeMappingInfo mappingInfo)
    {
        if (mappingInfo.StoreTypeName is { } storeType
            && storeType.StartsWith("Array(", StringComparison.OrdinalIgnoreCase)
            && storeType.EndsWith(')'))
        {
            string elementStoreType = storeType[6..^1].Trim();
            bool nullableElement = elementStoreType.StartsWith("Nullable(", StringComparison.OrdinalIgnoreCase)
                && elementStoreType.EndsWith(')');

            if (nullableElement)
            {
                elementStoreType = elementStoreType[9..^1].Trim();
            }

            if (!AliasTypeMapping.TryGetValue(elementStoreType, out RelationalTypeMapping? elementMapping))
            {
                return null;
            }

            Type elementClrType = elementMapping.ClrType;

            if (nullableElement && elementClrType.IsValueType)
            {
                elementClrType = typeof(Nullable<>).MakeGenericType(elementClrType);
            }

            return CreateArrayMapping(mappingInfo, storeType, elementMapping, elementClrType.MakeArrayType());
        }

        if (mappingInfo.ClrType is not { IsArray: true } arrayType || arrayType.GetArrayRank() != 1)
        {
            return null;
        }

        Type arrayElementType = arrayType.GetElementType()!;
        Type? underlyingType = Nullable.GetUnderlyingType(arrayElementType);

        if (!ClrTypeMappings.TryGetValue(underlyingType ?? arrayElementType, out RelationalTypeMapping? clrElementMapping))
        {
            return null;
        }

        string clrElementStoreType = underlyingType == null
            ? clrElementMapping.StoreType
            : $"Nullable({clrElementMapping.StoreType})";

        return CreateArrayMapping(mappingInfo, $"Array({clrElementStoreType})", clrElementMapping, arrayType);
    }

    private RelationalTypeMapping? FindMapMapping(in RelationalTypeMappingInfo mappingInfo)
    {
        var clrType = mappingInfo.ClrType;
        if (clrType is not null
            && (!clrType.IsGenericType || clrType.GetGenericTypeDefinition() != typeof(Dictionary<,>)))
        {
            return null;
        }

        var storeType = mappingInfo.StoreTypeName;
        if (storeType is not null && !storeType.StartsWith("Map(", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        RelationalTypeMapping? keyMapping;
        RelationalTypeMapping? valueMapping;
        Type? keyType;
        Type? valueType;
        if (storeType is not null)
        {
            var node = Parser.Parse(storeType);
            if (node is not { ChildNodes: [var keyNode, var valueNode] })
            {
                return null;
            }

            var keyStoreType = keyNode.ToString();
            var valueStoreType = valueNode.ToString();
            var nullableValue = valueNode.Value.Equals("Nullable", StringComparison.OrdinalIgnoreCase)
                && valueNode.ChildNodes.Count == 1;
            keyMapping = FindMapping(keyStoreType);
            valueMapping = FindMapping(nullableValue ? valueNode.ChildNodes[0].ToString() : valueStoreType);
            if (keyMapping is null || valueMapping is null)
            {
                return null;
            }

            keyType = keyMapping.ClrType;
            valueType = nullableValue && valueMapping.ClrType.IsValueType
                ? typeof(Nullable<>).MakeGenericType(valueMapping.ClrType)
                : valueMapping.ClrType;
            if (clrType is not null
                && (clrType.GenericTypeArguments[0] != keyType || clrType.GenericTypeArguments[1] != valueType))
            {
                return null;
            }
        }
        else
        {
            if (clrType is null)
            {
                return null;
            }

            keyType = clrType.GenericTypeArguments[0];
            valueType = clrType.GenericTypeArguments[1];
            if (Nullable.GetUnderlyingType(keyType) is not null)
            {
                return null;
            }

            var underlyingValueType = Nullable.GetUnderlyingType(valueType);
            keyMapping = FindMapping(keyType);
            valueMapping = FindMapping(underlyingValueType ?? valueType);
            if (keyMapping is null || valueMapping is null)
            {
                return null;
            }

            var valueStoreType = underlyingValueType is null ? valueMapping.StoreType : $"Nullable({valueMapping.StoreType})";
            storeType = $"Map({keyMapping.StoreType}, {valueStoreType})";
        }

        clrType ??= typeof(Dictionary<,>).MakeGenericType(keyType, valueType);
        return new ClickHouseMapTypeMapping(storeType, clrType, keyMapping, valueMapping);
    }

    private RelationalTypeMapping CreateArrayMapping(
        in RelationalTypeMappingInfo mappingInfo,
        string storeType,
        RelationalTypeMapping elementMapping,
        Type arrayType)
    {
        elementMapping = WithJsonReaderWriter(elementMapping);
        ClickHouseArrayTypeMapping mapping = new(storeType, elementMapping, arrayType);
        CoreTypeMapping? jsonElementMapping = elementMapping;
        if (!TryFindJsonCollectionMapping(mappingInfo.CoreTypeMappingInfo, arrayType, null,
                ref jsonElementMapping, out _, out JsonValueReaderWriter? readerWriter))
        {
            return mapping;
        }

        return (RelationalTypeMapping)mapping.WithComposedConverter(null, jsonValueReaderWriter: readerWriter);
    }

    private RelationalTypeMapping? FindDecimalMapping(in RelationalTypeMappingInfo mappingInfo)
    {
        return mappingInfo.ClrType == typeof(decimal) || mappingInfo.StoreTypeNameBase == "Decimal"
            ? new ClickHouseDecimalTypeMapping(mappingInfo.Precision, mappingInfo.Scale, mappingInfo.Size)
            : null;
    }



    private RelationalTypeMapping? FindTupleMapping(RelationalTypeMappingInfo mappingInfo, int? expectedFieldCount = null)
    {
        return FindTupleMapping(mappingInfo.ClrType!, expectedFieldCount);
    }

    private RelationalTypeMapping? FindTupleMapping(Type clrType, int? expectedFieldCount = null)
    {
        if (clrType is { IsGenericType: true } && clrType.IsAssignableTo(typeof(ITuple)))
        {
            var genericArguments = clrType.GetGenericArguments();

            if (expectedFieldCount is int count && genericArguments.Length != count)
            {
                return null;
            }

            var elementsMappings = new RelationalTypeMapping[genericArguments.Length];

            for (var i = 0; i < genericArguments.Length; i++)
            {
                if (FindMapping(new RelationalTypeMappingInfo(genericArguments[i])) is not { } elementMapping)
                {
                    return null;
                }

                elementsMappings[i] = elementMapping;
            }

            return new ClickHouseTupleTypeMapping(clrType, elementsMappings);
        }

        return null;
    }

    private RelationalTypeMapping? FindFixedStringTypeMapping(in RelationalTypeMappingInfo mappingInfo)
    {
        if (mappingInfo is { Size: > 0, IsFixedLength: true })
        {
            if (mappingInfo.ClrType == typeof(string))
            {
                return new ClickHouseFixedStringTypeMapping(
                    mappingInfo.ClrType!,
                    mappingInfo.IsUnicode ?? true,
                    mappingInfo.Size.Value);
            }

            if (mappingInfo.ClrType == typeof(byte[]))
            {
                return new ClickHouseFixedStringTypeMapping(
                    mappingInfo.ClrType,
                    false,
                    mappingInfo.Size.Value);
            }
        }

        return null;
    }
}
