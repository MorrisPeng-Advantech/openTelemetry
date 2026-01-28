using AbpOtelDemo.Localization;
using Volo.Abp.AspNetCore.Components;

namespace AbpOtelDemo.Blazor.WebApp;

public abstract class AbpOtelDemoComponentBase : AbpComponentBase
{
    protected AbpOtelDemoComponentBase()
    {
        LocalizationResource = typeof(AbpOtelDemoResource);
    }
}
