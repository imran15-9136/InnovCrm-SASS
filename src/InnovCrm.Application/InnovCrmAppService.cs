using InnovCrm.Localization;
using Volo.Abp.Application.Services;

namespace InnovCrm;

/* Inherit your application services from this class.
 */
public abstract class InnovCrmAppService : ApplicationService
{
    protected InnovCrmAppService()
    {
        LocalizationResource = typeof(InnovCrmResource);
    }
}
