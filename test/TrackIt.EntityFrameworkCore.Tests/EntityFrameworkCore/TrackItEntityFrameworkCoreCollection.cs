using Xunit;

namespace TrackIt.EntityFrameworkCore;

[CollectionDefinition(TrackItTestConsts.CollectionDefinitionName)]
public class TrackItEntityFrameworkCoreCollection : ICollectionFixture<TrackItEntityFrameworkCoreFixture>
{

}
