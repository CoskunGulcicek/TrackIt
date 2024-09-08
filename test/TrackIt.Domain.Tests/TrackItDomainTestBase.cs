using Volo.Abp.Modularity;

namespace TrackIt;

/* Inherit from this class for your domain layer tests. */
public abstract class TrackItDomainTestBase<TStartupModule> : TrackItTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
