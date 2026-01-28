using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;

namespace AbpOtelDemo.Web.Pages;

public class IndexModel : AbpOtelDemoPageModel
{
    public void OnGet()
    {

    }

    public async Task OnPostLoginAsync()
    {
        await HttpContext.ChallengeAsync("oidc");
    }
}
