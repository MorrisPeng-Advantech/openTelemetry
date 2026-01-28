using Volo.Abp.Modularity;

namespace AbpOtelDemo;

public abstract class AbpOtelDemoApplicationTestBase<TStartupModule> : AbpOtelDemoTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
