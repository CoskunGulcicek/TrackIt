using TrackIt.Samples;
using Xunit;

namespace TrackIt.EntityFrameworkCore.Applications;

[Collection(TrackItTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<TrackItEntityFrameworkCoreTestModule>
{

}
