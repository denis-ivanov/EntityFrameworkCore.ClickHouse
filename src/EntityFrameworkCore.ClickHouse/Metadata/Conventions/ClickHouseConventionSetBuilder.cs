using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Metadata.Conventions.Infrastructure;

namespace ClickHouse.EntityFrameworkCore.Metadata.Conventions;

public class ClickHouseConventionSetBuilder : RelationalConventionSetBuilder
{
    public ClickHouseConventionSetBuilder(ProviderConventionSetBuilderDependencies dependencies, RelationalConventionSetBuilderDependencies relationalDependencies)
        : base(dependencies, relationalDependencies)
    {
    }

    public override ConventionSet CreateConventionSet()
    {
        var conventionSet = base.CreateConventionSet();
        conventionSet.Remove(typeof(ForeignKeyIndexConvention));
        conventionSet.ModelFinalizingConventions.Add(new ClickHouseJsonStorageConvention());
#if NET11_0_OR_GREATER
        conventionSet.ModelFinalizingConventions.Add(new ClickHouseForeignKeyConvention());
#else
        conventionSet.ModelFinalizingConventions.Add(new ClickHouseJsonOwnershipConvention());
#endif
        conventionSet.Replace<RuntimeModelConvention>(new ClickHouseRuntimeModelConvention(Dependencies, RelationalDependencies));

        return conventionSet;
    }
}
