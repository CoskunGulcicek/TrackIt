using TrackIt.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace TrackIt.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class TrackItController : AbpControllerBase
{
    protected TrackItController()
    {
        LocalizationResource = typeof(TrackItResource);
    }
}
