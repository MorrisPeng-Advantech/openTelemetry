using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace AbpOtelDemo.Data;

/* This is used if database provider does't define
 * IAbpOtelDemoDbSchemaMigrator implementation.
 */
public class NullAbpOtelDemoDbSchemaMigrator : IAbpOtelDemoDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
