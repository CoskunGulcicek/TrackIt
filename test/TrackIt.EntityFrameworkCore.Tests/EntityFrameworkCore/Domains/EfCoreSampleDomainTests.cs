using TrackIt.Samples;
using Xunit;

namespace TrackIt.EntityFrameworkCore.Domains;

[Collection(TrackItTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<TrackItEntityFrameworkCoreTestModule>
{

}
