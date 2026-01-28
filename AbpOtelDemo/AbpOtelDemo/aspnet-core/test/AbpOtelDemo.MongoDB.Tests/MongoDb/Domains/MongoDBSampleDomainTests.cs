using AbpOtelDemo.Samples;
using Xunit;

namespace AbpOtelDemo.MongoDB.Domains;

[Collection(AbpOtelDemoTestConsts.CollectionDefinitionName)]
public class MongoDBSampleDomainTests : SampleDomainTests<AbpOtelDemoMongoDbTestModule>
{

}
