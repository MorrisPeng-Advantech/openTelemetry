using System;
using Volo.Abp.Data;
using Volo.Abp.Modularity;

namespace AbpOtelDemo.MongoDB;

[DependsOn(
    typeof(AbpOtelDemoApplicationTestModule),
    typeof(AbpOtelDemoMongoDbModule)
)]
public class AbpOtelDemoMongoDbTestModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpDbConnectionOptions>(options =>
        {
            options.ConnectionStrings.Default = AbpOtelDemoMongoDbFixture.GetRandomConnectionString();
        });
    }
}
