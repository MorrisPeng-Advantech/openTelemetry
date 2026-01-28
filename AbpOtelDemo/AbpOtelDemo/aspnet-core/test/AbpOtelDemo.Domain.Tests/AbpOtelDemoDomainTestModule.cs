using Volo.Abp.Modularity;

namespace AbpOtelDemo;

[DependsOn(
    typeof(AbpOtelDemoDomainModule),
    typeof(AbpOtelDemoTestBaseModule)
)]
public class AbpOtelDemoDomainTestModule : AbpModule
{

}
