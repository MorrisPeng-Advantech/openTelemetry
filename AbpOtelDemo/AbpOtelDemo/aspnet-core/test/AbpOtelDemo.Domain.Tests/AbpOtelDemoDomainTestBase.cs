using Volo.Abp.Modularity;

namespace AbpOtelDemo;

/* Inherit from this class for your domain layer tests. */
public abstract class AbpOtelDemoDomainTestBase<TStartupModule> : AbpOtelDemoTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
