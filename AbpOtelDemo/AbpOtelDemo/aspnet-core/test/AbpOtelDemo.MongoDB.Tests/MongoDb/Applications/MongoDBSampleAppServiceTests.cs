using AbpOtelDemo.MongoDB;
using AbpOtelDemo.Samples;
using Xunit;

namespace AbpOtelDemo.MongoDb.Applications;

[Collection(AbpOtelDemoTestConsts.CollectionDefinitionName)]
public class MongoDBSampleAppServiceTests : SampleAppServiceTests<AbpOtelDemoMongoDbTestModule>
{

}
