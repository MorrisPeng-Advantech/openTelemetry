using AbpOtelDemo.Samples;
using Xunit;

namespace AbpOtelDemo.EntityFrameworkCore.Domains;

[Collection(AbpOtelDemoTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<AbpOtelDemoEntityFrameworkCoreTestModule>
{

}
