using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace TrackIt.Pages;

[Collection(TrackItTestConsts.CollectionDefinitionName)]
public class Index_Tests : TrackItWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
