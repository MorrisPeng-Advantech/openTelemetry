using Microsoft.Extensions.Localization;
using AbpOtelDemo.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace AbpOtelDemo.Blazor.WebApp.Tiered.Client;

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
