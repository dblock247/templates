using System.Text;
using Jetpack.Idp.Pages.Device;
using Jetpack.Idp.Persistence.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Jetpack.Idp.Pages.User.Activation;

[SecurityHeaders]
[AllowAnonymous]
public class Index : PageModel
{
    private readonly ILocalUserService _localUserService;

    public Index(ILocalUserService localUserService)
    {
        _localUserService = localUserService;
    }

    public ViewModel View { get; set; }

    [BindProperty] public InputModel Input { get; set; } = new InputModel();

    public async Task<IActionResult> OnGet(string securityCode)
    {
        if (await _localUserService.ActivateUserAsync(securityCode))
        {
            var sb = new StringBuilder("Your account was successfully activated. ")
                .Append("Navigate to your client application to log in");

            Input.Message = sb.ToString();
        }
        else
        {
            var sb = new StringBuilder("Your account couldn't be  activated, ")
                .Append("please contact your administrator");

            Input.Message = sb.ToString();
        }

        await _localUserService.SaveChangesAsync();

        return Page();
    }

    public void OnPost()
    {

    }
}
