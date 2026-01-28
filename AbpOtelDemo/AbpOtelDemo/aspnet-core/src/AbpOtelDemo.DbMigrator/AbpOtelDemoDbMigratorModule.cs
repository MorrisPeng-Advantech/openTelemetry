using AbpOtelDemo.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace AbpOtelDemo.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AbpOtelDemoEntityFrameworkCoreModule),
    typeof(AbpOtelDemoApplicationContractsModule)
    )]
public class AbpOtelDemoDbMigratorModule : AbpModule
{
}
