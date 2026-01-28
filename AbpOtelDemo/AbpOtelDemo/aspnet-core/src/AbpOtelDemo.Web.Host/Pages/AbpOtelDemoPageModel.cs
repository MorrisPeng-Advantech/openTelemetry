using AbpOtelDemo.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace AbpOtelDemo.Web.Pages;

public abstract class AbpOtelDemoPageModel : AbpPageModel
{
    protected AbpOtelDemoPageModel()
    {
        LocalizationResourceType = typeof(AbpOtelDemoResource);
    }
}
