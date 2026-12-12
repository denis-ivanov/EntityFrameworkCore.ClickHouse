using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Update;
using System;
using System.Text;

using ClickHouse.EntityFrameworkCore.Extensions;
using ClickHouse.EntityFrameworkCore.Storage.Internal.Mapping;

namespace ClickHouse.EntityFrameworkCore.Storage.Internal;

public class ClickHouseSqlGenerationHelper : RelationalSqlGenerationHelper
{
    private const string ParameterFormat = "{{{0}:{1}}}";

    public ClickHouseSqlGenerationHelper(RelationalSqlGenerationHelperDependencies dependencies)
        : base(dependencies)
    {
    }

    public void GenerateParameterNamePlaceholder(StringBuilder builder, IColumnModification column) =>
        GenerateParameterNamePlaceholder(builder, column, column.IsNullable.GetValueOrDefault());

    public void GenerateParameterNamePlaceholder(StringBuilder builder, IColumnModification column, bool nullable)
    {
        if (column.TypeMapping is ClickHouseVariantTypeMapping)
        {
            // ClickHouse infers the alternative from HTTP parameter text. Preserve strings
            // such as "42" and "NULL", and read the driver's \N as a database null.
            switch (column.Value)
            {
                case string:
                    GenerateParameterNamePlaceholder(builder, column.ParameterName!, "String");
                    builder.Append("::Variant(String)");
                    return;
                case null or DBNull:
                    GenerateParameterNamePlaceholder(builder, column.ParameterName!, "Nullable(Nothing)");
                    return;
            }
        }

        var type = nullable ? column.ColumnType.GetNullableType() : column.ColumnType;
        GenerateParameterNamePlaceholder(builder, column.ParameterName!, type!);
    }

    public void GenerateParameterNamePlaceholder(StringBuilder builder, string name, string type) =>
        builder.AppendFormat(ParameterFormat, name, type);

    public string GenerateParameterName(string name, string type) =>
        string.Format(ParameterFormat, name, type);

    public override void GenerateParameterName(StringBuilder builder, string name)
    {
        throw new NotImplementedException();
    }

    public override string GenerateParameterName(string name) => name;
}
