using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using AbpOtelDemo.Data;
using Volo.Abp.DependencyInjection;

namespace AbpOtelDemo.EntityFrameworkCore;

public class EntityFrameworkCoreAbpOtelDemoDbSchemaMigrator
    : IAbpOtelDemoDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreAbpOtelDemoDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolve the AbpOtelDemoDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<AbpOtelDemoDbContext>()
            .Database
            .MigrateAsync();
    }
}
