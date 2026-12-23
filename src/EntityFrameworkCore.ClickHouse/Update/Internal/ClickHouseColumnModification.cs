using ClickHouse.EntityFrameworkCore.Storage.Internal.Mapping;
using Microsoft.EntityFrameworkCore.Update;

namespace ClickHouse.EntityFrameworkCore.Update.Internal;

public class ClickHouseColumnModification : ColumnModification
{
    public ClickHouseColumnModification(in ColumnModificationParameters columnModificationParameters)
        : base(in columnModificationParameters)
    {
    }

    public override bool UseParameter
    {
        get
        {
            if (TypeMapping is ClickHouseArrayTypeMapping arrayTypeMapping)
            {
                return !arrayTypeMapping.TryGetEmptyFunction(Value, out string _);
            }

            return base.UseParameter;
        }
    }
}
