using Microsoft.Extensions.Localization;
using InnovCrm.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace InnovCrm;

[Dependency(ReplaceServices = true)]
public class InnovCrmBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<InnovCrmResource> _localizer;

    public InnovCrmBrandingProvider(IStringLocalizer<InnovCrmResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
