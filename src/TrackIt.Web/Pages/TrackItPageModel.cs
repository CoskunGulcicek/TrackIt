using TrackIt.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace TrackIt.Web.Pages;

public abstract class TrackItPageModel : AbpPageModel
{
    protected TrackItPageModel()
    {
        LocalizationResourceType = typeof(TrackItResource);
    }
}
