using ClickHouse.Driver.ADO.Parameters;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Text;

namespace ClickHouse.EntityFrameworkCore.Storage.Internal.Mapping;

public class ClickHouseTupleTypeMapping : RelationalTypeMapping
{
    public ClickHouseTupleTypeMapping(Type clrType, IReadOnlyList<RelationalTypeMapping> elementsMappings)
        : this(
            new RelationalTypeMappingParameters(
                new CoreTypeMappingParameters(
                    clrType,
                    comparer: clrType == typeof(ITuple) ? new InterfaceTupleComparer(elementsMappings) : null),
                "Tuple",
                dbType: System.Data.DbType.Object),
            elementsMappings)
    {
    }

    protected ClickHouseTupleTypeMapping(
        RelationalTypeMappingParameters parameters,
        IReadOnlyList<RelationalTypeMapping> elementsMappings)
        : base(parameters)
    {
        ElementsMappings = elementsMappings;
    }

    protected override string SqlLiteralFormatString => "tuple{0}";

    protected IReadOnlyList<RelationalTypeMapping> ElementsMappings { get; set; }

    protected override RelationalTypeMapping Clone(RelationalTypeMappingParameters parameters)
    {
        return new ClickHouseTupleTypeMapping(parameters, ElementsMappings);
    }

    protected override void ConfigureParameter(DbParameter parameter)
    {
        ((ClickHouseDbParameter)parameter).ClickHouseType = GetStoreType(parameter.Value);
    }

    public override string GenerateProviderValueSqlLiteral(object? value)
    {
        if (ClrType == typeof(ITuple))
        {
            ValidateTuple(value as ITuple);
        }

        return base.GenerateProviderValueSqlLiteral(value);
    }

    protected override string GenerateNonNullSqlLiteral(object value)
    {
        var tuple = (ITuple)value;
        var sb = new StringBuilder("tuple(");

        for (var i = 0; i < ElementsMappings.Count; i++)
        {
            var elementValue = tuple[i];
            var elementMapping = ElementsMappings[i];
            sb.Append(elementMapping.GenerateSqlLiteral(elementValue));

            if (i < ElementsMappings.Count - 1)
            {
                sb.Append(", ");
            }
        }

        sb.Append(')');

        return sb.ToString();
    }
    
    internal void ValidateTuple(ITuple? tuple)
        => ValidateFieldCount(tuple, ElementsMappings.Count);

    private static void ValidateFieldCount(ITuple? tuple, int fieldCount)
    {
        if (tuple == null || tuple.Length != fieldCount)
        {
            throw new ArgumentException($"Expected a non-null tuple with {fieldCount} fields.", nameof(tuple));
        }
    }

    private sealed class InterfaceTupleComparer : ValueComparer<ITuple>
    {
        public InterfaceTupleComparer(IReadOnlyList<RelationalTypeMapping> fields)
            : base(
                  (left, right) => Compare(left, right, fields),
                  value => GetTupleHashCode(value, fields),
                  value => SnapshotTuple(value, fields))
        {

        }

        private static bool Compare(ITuple? left, ITuple? right, IReadOnlyList<RelationalTypeMapping> fields)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }

            if (left?.Length != fields.Count || right?.Length != fields.Count)
            {
                return false;
            }

            for (var i = 0; i < fields.Count; i++)
            {
                if (!fields[i].Comparer.Equals(left[i], right[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private static int GetTupleHashCode(ITuple value, IReadOnlyList<RelationalTypeMapping> fields)
        {
            ValidateFieldCount(value, fields.Count);
            
            var hash = new HashCode();
            
            for (var i = 0; i < fields.Count; i++)
            {
                hash.Add(value[i] is { } item ? fields[i].Comparer.GetHashCode(item) : 0);
            }

            return hash.ToHashCode();
        }

        private static ITuple SnapshotTuple(ITuple value, IReadOnlyList<RelationalTypeMapping> fields)
        {
            ValidateFieldCount(value, fields.Count);
            
            var values = new object?[fields.Count];
            
            for (var i = 0; i < fields.Count; i++)
            {
                values[i] = fields[i].Comparer.Snapshot(value[i]);
            }

            return new TupleSnapshot(values);
        }
    }

    private sealed class TupleSnapshot(object?[] values) : ITuple
    {
        public int Length => values.Length;
        public object? this[int index] => values[index];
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
