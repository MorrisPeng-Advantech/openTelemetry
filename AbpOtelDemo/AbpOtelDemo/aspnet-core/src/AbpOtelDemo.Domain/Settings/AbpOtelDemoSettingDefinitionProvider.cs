using Volo.Abp.Settings;

namespace AbpOtelDemo.Settings;

public class AbpOtelDemoSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(AbpOtelDemoSettings.MySetting1));
    }
}
