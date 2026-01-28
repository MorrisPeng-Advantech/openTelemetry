using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace AbpOtelDemo.Pages;

public class Index_Tests : AbpOtelDemoWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
