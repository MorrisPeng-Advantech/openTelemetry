using Microsoft.Extensions.Localization;
using AbpOtelDemo.Localization;
using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;

namespace AbpOtelDemo.Web;

[Dependency(ReplaceServices = true)]
public class AbpOtelDemoBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<AbpOtelDemoResource> _localizer;

    public AbpOtelDemoBrandingProvider(IStringLocalizer<AbpOtelDemoResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
