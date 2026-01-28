using Volo.Abp.Data;
using Volo.Abp.MongoDB;

namespace AbpOtelDemo.MongoDB;

[ConnectionStringName("Default")]
public class AbpOtelDemoMongoDbContext : AbpMongoDbContext
{
    /* Add mongo collections here. Example:
     * public IMongoCollection<Question> Questions => Collection<Question>();
     */

    protected override void CreateModel(IMongoModelBuilder modelBuilder)
    {
        base.CreateModel(modelBuilder);

        //modelBuilder.Entity<YourEntity>(b =>
        //{
        //    //...
        //});
    }
}
