using Volo.Abp.Settings;

namespace InnovCrm.Settings;

public class InnovCrmSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(InnovCrmSettings.MySetting1));
    }
}
