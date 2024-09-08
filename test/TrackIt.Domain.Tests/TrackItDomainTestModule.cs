using Volo.Abp.Modularity;

namespace TrackIt;

[DependsOn(
    typeof(TrackItDomainModule),
    typeof(TrackItTestBaseModule)
)]
public class TrackItDomainTestModule : AbpModule
{

}
