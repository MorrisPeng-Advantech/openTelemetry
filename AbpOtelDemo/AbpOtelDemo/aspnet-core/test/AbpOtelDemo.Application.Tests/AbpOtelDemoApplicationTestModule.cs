using Volo.Abp.Modularity;

namespace AbpOtelDemo;

[DependsOn(
    typeof(AbpOtelDemoApplicationModule),
    typeof(AbpOtelDemoDomainTestModule)
)]
public class AbpOtelDemoApplicationTestModule : AbpModule
{

}
