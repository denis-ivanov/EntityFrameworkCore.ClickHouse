using ClickHouse.Driver.ADO.Parameters;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections;
using System.Data.Common;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;

namespace ClickHouse.EntityFrameworkCore.Storage.Internal.Mapping;

public class ClickHouseArrayTypeMapping : RelationalTypeMapping
{
    private readonly RelationalTypeMapping _elementMapping;

    public ClickHouseArrayTypeMapping(string storeType, RelationalTypeMapping elementMapping)
        : this(storeType, elementMapping, elementMapping.ClrType.MakeArrayType())
    {
    }

    internal ClickHouseArrayTypeMapping(string storeType, RelationalTypeMapping elementMapping, Type arrayType)
        : this(
            new RelationalTypeMappingParameters(
                new CoreTypeMappingParameters(
                    arrayType,
                    null,
                    CreateComparer(elementMapping, arrayType),
                    // ITuple fields depend on the full SQL column type.
                    elementMapping: arrayType == typeof(ITuple[]) ? null : elementMapping),
                storeType),
            elementMapping)
    {
    }

    protected ClickHouseArrayTypeMapping(RelationalTypeMappingParameters parameters, RelationalTypeMapping elementMapping)
        : base(parameters)
    {
        _elementMapping = elementMapping;
    }

    protected override RelationalTypeMapping Clone(RelationalTypeMappingParameters parameters)
        => new ClickHouseArrayTypeMapping(parameters, (RelationalTypeMapping?)parameters.CoreParameters.ElementTypeMapping ?? _elementMapping);

    protected override string GenerateNonNullSqlLiteral(object value)
    {
        if (TryGetEmptyFunction(value, out var functionName))
        {
            return functionName + "()";
        }

        var arr = (Array)value;

        if (arr.Rank != 1)
        {
            throw new NotSupportedException("Multidimensional array literals aren't supported");
        }

        var sb = new StringBuilder();
        sb.Append('[');
        
        for (var i = 0; i < arr.Length; i++)
        {
            sb.Append(_elementMapping.GenerateSqlLiteral(arr.GetValue(i)));
            
            if (i < arr.Length - 1)
            {
                sb.Append(',');
            }
        }

        sb.Append(']');
        return sb.ToString();
    }

    public override Expression CustomizeDataReaderExpression(Expression expression)
        // Copy the driver's covariant array to an ITuple[] that accepts caller-supplied tuples.
        => ClrType == typeof(ITuple[])
            ? Expression.Call(typeof(Enumerable), nameof(Enumerable.ToArray), [typeof(ITuple)], expression)
            : base.CustomizeDataReaderExpression(expression);

    public bool TryGetEmptyFunction(object? value, [NotNullWhen(true)] out string functionName)
    {
        if (!IsNullOrEmpty(value))
        {
            functionName = null!;
            return false;
        }

        if (ElementTypeMapping is ClickHouseDateTypeMapping { StoreType: "Date" })
        {
            functionName = "emptyArrayDate";
            return true;
        }

        if (ElementTypeMapping is ClickHouseDateTimeTypeMapping { StoreType: "DateTime" })
        {
            functionName = "emptyArrayDateTime";
            return true;
        }

        if (ElementTypeMapping is ClickHouseFloat32TypeMapping)
        {
            functionName = "emptyArrayFloat32";
            return true;
        }
        
        if (ElementTypeMapping is ClickHouseFloat64TypeMapping)
        {
            functionName = "emptyArrayFloat64";
            return true;
        }
        
        if (ElementTypeMapping is ClickHouseInt8TypeMapping)
        {
            functionName = "emptyArrayInt8";
            return true;
        }
        
        if (ElementTypeMapping is ClickHouseInt16TypeMapping)
        {
            functionName = "emptyArrayInt16";
            return true;
        }
        
        if (ElementTypeMapping is ClickHouseInt32TypeMapping)
        {
            functionName = "emptyArrayInt32";
            return true;
        }
        
        if (ElementTypeMapping is ClickHouseInt64TypeMapping)
        {
            functionName = "emptyArrayInt64";
            return true;
        }
        
        if (ElementTypeMapping is ClickHouseByteTypeMapping)
        {
            functionName = "emptyArrayUInt8";
            return true;
        }
        
        if (ElementTypeMapping is ClickHouseUInt16TypeMapping)
        {
            functionName = "emptyArrayUInt16";
            return true;
        }
        
        if (ElementTypeMapping is ClickHouseUInt32TypeMapping)
        {
            functionName = "emptyArrayUInt32";
            return true;
        }
        
        if (ElementTypeMapping is ClickHouseUInt64TypeMapping)
        {
            functionName = "emptyArrayUInt64";
            return true;
        }

        functionName = "empty";
        return true;
    }

    private static bool IsNullOrEmpty(object? value)
    {
        if (value == null)
        {
            return true;
        }

        if (DBNull.Value == value)
        {
            return true;
        }
        
        return value is ICollection collection && collection.Count == 0;
    }
    
    protected override void ConfigureParameter(DbParameter parameter)
    {
        if (ClrType == typeof(ITuple[])
            && _elementMapping is ClickHouseTupleTypeMapping tupleMapping
            && parameter.Value is ITuple[] tuples)
        {
            foreach (var tuple in tuples)
            {
                tupleMapping.ValidateTuple(tuple);
            }
        }

        ((ClickHouseDbParameter)parameter).ClickHouseType = StoreType;
    }

    #region Value Comparison

    private static ValueComparer? CreateComparer(RelationalTypeMapping elementMapping, Type arrayType)
    {
        Debug.Assert(arrayType.IsArray);
        Type elementType = arrayType.GetElementType()!;

        if (arrayType.GetArrayRank() != 1)
        {
            return null;
        }

        ValueComparer elementComparer = elementMapping.Comparer.ToNullableComparer(elementType)!;

        return (ValueComparer)Activator.CreateInstance(
            typeof(SingleDimComparerWithComparer<>).MakeGenericType(elementType),
            elementComparer)!;
    }

    private sealed class SingleDimComparerWithComparer<TElem> : ValueComparer<TElem[]?>
    {
        public SingleDimComparerWithComparer(ValueComparer<TElem> elementComparer) : base(
            (a, b) => Compare(a, b, elementComparer),
            source => GetArrayHashCode(source, elementComparer),
            source => Snapshot(source, elementComparer))
        {
        }

        public override Type Type => typeof(TElem[]);

        static bool Compare(TElem[]? a, TElem[]? b, ValueComparer<TElem> elementComparer)
        {
            if (a == null && b == null)
            {
                return true;
            }

            if (a == null || b == null)
            {
                return false;
            }
            
            if (a.Length != b.Length)
            {
                return false;
            }

            for (var i = 0; i < a.Length; i++)
            {
                if (!elementComparer.Equals(a[i], b[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private static int GetArrayHashCode(TElem[]? source, ValueComparer<TElem> elementComparer)
        {
            if (source == null)
            {
                return 0;
            }

            var hash = new HashCode();

            foreach (var value in source)
            {
                hash.Add(value is null ? 0 : elementComparer.GetHashCode(value));
            }

            return hash.ToHashCode();
        }

        static TElem[]? Snapshot(TElem[]? source, ValueComparer<TElem> elementComparer)
        {
            if (source == null)
            {
                return null;
            }

            var snapshot = new TElem[source.Length];
            
            for (var i = 0; i < source.Length; i++)
            {
                snapshot[i] = elementComparer.Snapshot(source[i]);
            }
            
            return snapshot;
        }
    }

    #endregion Value Comparison
}
