using System.Threading.Tasks;

namespace AbpOtelDemo.Data;

public interface IAbpOtelDemoDbSchemaMigrator
{
    Task MigrateAsync();
}
