using Xunit;

namespace AbpOtelDemo.EntityFrameworkCore;

[CollectionDefinition(AbpOtelDemoTestConsts.CollectionDefinitionName)]
public class AbpOtelDemoEntityFrameworkCoreCollection : ICollectionFixture<AbpOtelDemoEntityFrameworkCoreFixture>
{

}
