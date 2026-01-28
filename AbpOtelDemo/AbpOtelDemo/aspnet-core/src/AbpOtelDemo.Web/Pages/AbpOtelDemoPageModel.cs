using AbpOtelDemo.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace AbpOtelDemo.Web.Pages;

/* Inherit your PageModel classes from this class.
 */
public abstract class AbpOtelDemoPageModel : AbpPageModel
{
    protected AbpOtelDemoPageModel()
    {
        LocalizationResourceType = typeof(AbpOtelDemoResource);
    }
}
