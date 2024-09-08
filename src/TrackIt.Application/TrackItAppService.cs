using TrackIt.Localization;
using Volo.Abp.Application.Services;

namespace TrackIt;

/* Inherit your application services from this class.
 */
public abstract class TrackItAppService : ApplicationService
{
    protected TrackItAppService()
    {
        LocalizationResource = typeof(TrackItResource);
    }
}
