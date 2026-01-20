using InnovCrm.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace InnovCrm.Permissions;

public class InnovCrmPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(InnovCrmPermissions.GroupName);

        //Define your own permissions here. Example:
        //myGroup.AddPermission(InnovCrmPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<InnovCrmResource>(name);
    }
}
