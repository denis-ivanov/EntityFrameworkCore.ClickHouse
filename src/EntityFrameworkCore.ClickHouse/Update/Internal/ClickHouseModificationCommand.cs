using Microsoft.EntityFrameworkCore.Update;

namespace ClickHouse.EntityFrameworkCore.Update.Internal;

public class ClickHouseModificationCommand : ModificationCommand
{
    public ClickHouseModificationCommand(in ModificationCommandParameters modificationCommandParameters)
        : base(in modificationCommandParameters)
    {
    }

    public ClickHouseModificationCommand(in NonTrackedModificationCommandParameters modificationCommandParameters)
        : base(in modificationCommandParameters)
    {
    }

    protected override IColumnModification CreateColumnModification(in ColumnModificationParameters columnModificationParameters)
    {
        return new ClickHouseColumnModification(in columnModificationParameters);
    }
}
