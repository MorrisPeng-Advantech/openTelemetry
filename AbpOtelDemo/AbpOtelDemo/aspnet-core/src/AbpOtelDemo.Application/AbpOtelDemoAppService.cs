using System;
using System.Collections.Generic;
using System.Text;
using AbpOtelDemo.Localization;
using Volo.Abp.Application.Services;

namespace AbpOtelDemo;

/* Inherit your application services from this class.
 */
public abstract class AbpOtelDemoAppService : ApplicationService
{
    protected AbpOtelDemoAppService()
    {
        LocalizationResource = typeof(AbpOtelDemoResource);
    }
}
