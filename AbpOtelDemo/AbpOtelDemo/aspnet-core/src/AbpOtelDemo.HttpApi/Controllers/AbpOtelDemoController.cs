using AbpOtelDemo.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace AbpOtelDemo.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class AbpOtelDemoController : AbpControllerBase
{
    protected AbpOtelDemoController()
    {
        LocalizationResource = typeof(AbpOtelDemoResource);
    }
}
