using AbpOtelDemo.Samples;
using Xunit;

namespace AbpOtelDemo.EntityFrameworkCore.Applications;

[Collection(AbpOtelDemoTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<AbpOtelDemoEntityFrameworkCoreTestModule>
{

}
