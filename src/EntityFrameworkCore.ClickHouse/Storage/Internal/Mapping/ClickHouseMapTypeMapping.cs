using ClickHouse.Driver.ADO.Parameters;
using ClickHouse.Driver.Types.Grammar;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace ClickHouse.EntityFrameworkCore.Storage.Internal.Mapping;

public class ClickHouseMapTypeMapping : RelationalTypeMapping
{
    public ClickHouseMapTypeMapping(string storeType, Type clrType, RelationalTypeMapping keyMapping, RelationalTypeMapping valueMapping)
        : this(
            new RelationalTypeMappingParameters(
                new CoreTypeMappingParameters(
                    clrType,
                    comparer: (ValueComparer)Activator.CreateInstance(
                        typeof(MapComparer<,>).MakeGenericType(clrType.GetGenericArguments()),
                        keyMapping.Comparer, valueMapping.Comparer)!),
                storeType),
            keyMapping, valueMapping)
    {
    }

    protected ClickHouseMapTypeMapping(
        RelationalTypeMappingParameters parameters, RelationalTypeMapping keyMapping, RelationalTypeMapping valueMapping)
        : base(parameters)
    {
        KeyMapping = keyMapping;
        ValueMapping = valueMapping;
    }

    public RelationalTypeMapping KeyMapping { get; }
    public RelationalTypeMapping ValueMapping { get; }
    public string KeyStoreType => Parser.Parse(StoreType).ChildNodes[0].ToString();
    public string ValueStoreType => Parser.Parse(StoreType).ChildNodes[1].ToString();

    protected override RelationalTypeMapping Clone(RelationalTypeMappingParameters parameters)
        => new ClickHouseMapTypeMapping(parameters, KeyMapping, ValueMapping);

    protected override void ConfigureParameter(DbParameter parameter)
        => ((ClickHouseDbParameter)parameter).ClickHouseType = StoreType;

    protected override string GenerateNonNullSqlLiteral(object value)
    {
        var sql = new StringBuilder("CAST(map(");
        var first = true;
        foreach (DictionaryEntry item in (IDictionary)value)
        {
            if (!first)
            {
                sql.Append(", ");
            }

            sql.Append(KeyMapping.GenerateSqlLiteral(item.Key)).Append(", ")
                .Append(ValueMapping.GenerateSqlLiteral(item.Value));
            first = false;
        }

        return sql.Append(") AS ").Append(StoreType).Append(')').ToString();
    }

    private sealed class MapComparer<TKey, TValue> : ValueComparer<Dictionary<TKey, TValue>> where TKey : notnull
    {
        public MapComparer(ValueComparer keyComparer, ValueComparer valueComparer)
            : base(
                (left, right) => Equal(left, right, keyComparer, valueComparer),
                value => Hash(value, keyComparer, valueComparer),
                value => Snapshot(value, keyComparer, valueComparer))
        {
        }

        private static bool Equal(
            Dictionary<TKey, TValue>? left, Dictionary<TKey, TValue>? right, ValueComparer keyComparer, ValueComparer valueComparer)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }

            if (left is null || right is null || left.Count != right.Count)
            {
                return false;
            }

            var otherEntries = right.ToArray();
            var matched = new bool[otherEntries.Length];
            foreach (var pair in left)
            {
                var found = false;
                for (var i = 0; i < otherEntries.Length; i++)
                {
                    var other = otherEntries[i];
                    if (!matched[i] && keyComparer.Equals(pair.Key, other.Key) && valueComparer.Equals(pair.Value, other.Value))
                    {
                        matched[i] = true;
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    return false;
                }
            }

            return true;
        }

        private static int Hash(Dictionary<TKey, TValue> value, ValueComparer keyComparer, ValueComparer valueComparer)
        {
            var hash = 0;
            foreach (var pair in value)
            {
                hash ^= HashCode.Combine(keyComparer.GetHashCode(pair.Key), pair.Value is null ? 0 : valueComparer.GetHashCode(pair.Value));
            }

            return hash;
        }

        private static Dictionary<TKey, TValue> Snapshot(
            Dictionary<TKey, TValue> value, ValueComparer keyComparer, ValueComparer valueComparer)
        {
            var copy = new Dictionary<TKey, TValue>(value.Count, value.Comparer);
            foreach (var pair in value)
            {
                copy.Add((TKey)keyComparer.Snapshot(pair.Key)!, (TValue)valueComparer.Snapshot(pair.Value)!);
            }

            return copy;
        }
    }
}
