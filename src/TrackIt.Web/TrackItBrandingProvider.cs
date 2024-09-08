using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;
using Microsoft.Extensions.Localization;
using TrackIt.Localization;

namespace TrackIt.Web;

[Dependency(ReplaceServices = true)]
public class TrackItBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<TrackItResource> _localizer;

    public TrackItBrandingProvider(IStringLocalizer<TrackItResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
