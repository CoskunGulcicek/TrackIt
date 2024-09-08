using TrackIt.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace TrackIt.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(TrackItEntityFrameworkCoreModule),
    typeof(TrackItApplicationContractsModule)
)]
public class TrackItDbMigratorModule : AbpModule
{
}
