using TrackIt.Books;
using Xunit;

namespace TrackIt.EntityFrameworkCore.Applications.Books;

[Collection(TrackItTestConsts.CollectionDefinitionName)]
public class EfCoreBookAppService_Tests : BookAppService_Tests<TrackItEntityFrameworkCoreTestModule>
{

}