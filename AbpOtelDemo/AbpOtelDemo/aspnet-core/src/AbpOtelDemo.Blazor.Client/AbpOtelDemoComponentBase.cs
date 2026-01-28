using AbpOtelDemo.Localization;
using Volo.Abp.AspNetCore.Components;

namespace AbpOtelDemo.Blazor.Client;

public abstract class AbpOtelDemoComponentBase : AbpComponentBase
{
    protected AbpOtelDemoComponentBase()
    {
        LocalizationResource = typeof(AbpOtelDemoResource);
    }
}
