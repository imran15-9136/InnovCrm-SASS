using InnovCrm.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace InnovCrm.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class InnovCrmController : AbpControllerBase
{
    protected InnovCrmController()
    {
        LocalizationResource = typeof(InnovCrmResource);
    }
}
