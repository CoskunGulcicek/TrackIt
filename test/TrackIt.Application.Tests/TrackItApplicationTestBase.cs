using Volo.Abp.Modularity;

namespace TrackIt;

public abstract class TrackItApplicationTestBase<TStartupModule> : TrackItTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
