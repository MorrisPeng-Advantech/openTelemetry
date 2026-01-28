using Microsoft.AspNetCore.Builder;
using AbpOtelDemo;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();

builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("AbpOtelDemo.Web.csproj");
await builder.RunAbpModuleAsync<AbpOtelDemoWebTestModule>(applicationName: "AbpOtelDemo.Web" );

public partial class Program
{
}
