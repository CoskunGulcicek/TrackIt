using Volo.Abp.Modularity;

namespace TrackIt;

[DependsOn(
    typeof(TrackItApplicationModule),
    typeof(TrackItDomainTestModule)
)]
public class TrackItApplicationTestModule : AbpModule
{

}
