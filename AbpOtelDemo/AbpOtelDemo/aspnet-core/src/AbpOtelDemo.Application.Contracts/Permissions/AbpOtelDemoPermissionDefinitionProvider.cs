using AbpOtelDemo.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace AbpOtelDemo.Permissions;

public class AbpOtelDemoPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(AbpOtelDemoPermissions.GroupName);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(AbpOtelDemoPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<AbpOtelDemoResource>(name);
    }
}
