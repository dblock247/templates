using Duende.IdentityModel;
using Duende.IdentityServer;
using Duende.IdentityServer.Services;
using Jetpack.Idp.Pages.Device;
using Jetpack.Idp.Persistence.Domain.Entities;
using Jetpack.Idp.Persistence.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Jetpack.Idp.Pages.User.Registration;

[AllowAnonymous]
[SecurityHeaders]
public class Index : PageModel
{
    private readonly ILocalUserService _localUserService;
    private readonly IIdentityServerInteractionService _interaction;

    public Index(ILocalUserService localUserService
        , IIdentityServerInteractionService interaction)
    {
        _localUserService = localUserService;
        _interaction = interaction;
    }

    public ViewModel ViewModel { get; set; }

    [BindProperty]
    public InputModel Input { get; set; }

    public IActionResult OnGet(string returnUrl)
    {
        BuildModel(returnUrl);

        return Page();
    }

    private void BuildModel(string returnUrl)
    {
        Input = new InputModel
        {
            ReturnUrl = returnUrl
        };
    }

    public async Task<IActionResult> OnPost(string returnUrl)
    {
        if (!ModelState.IsValid)
        {
            BuildModel(Input.ReturnUrl);
            return Page();
        }

        var user = new Persistence.Domain.Entities.User
        {
            UserName = Input.UserName,
            Subject = Guid.CreateVersion7().ToString(),
            Email = Input.Email,
            Active = false
        };

        user.Claims.Add(new UserClaim
        {
            Type = "country",
            Value = Input.Country
        });

        user.Claims.Add(new UserClaim
        {
            Type = JwtClaimTypes.GivenName,
            Value = Input.GivenName
        });

        user.Claims.Add(new UserClaim
        {
            Type = JwtClaimTypes.FamilyName,
            Value = Input.FamilyName
        });

        _localUserService.AddUser(user, Input.Password);
        await _localUserService.SaveChangesAsync();

        var activationLink = Url.PageLink("/user/activation/index"
            , values: new { securityCode = user.SecurityCode });

        Console.WriteLine(activationLink);
        return Redirect("~/User/ActivationCodeSent");

        // var isUser = new IdentityServerUser(user.Subject)
        // {
        //     DisplayName = user.UserName
        // };
        //
        // await HttpContext.SignInAsync(isUser);
        //
        // if (_interaction.IsValidReturnUrl(Input.ReturnUrl)
        //     || Url.IsLocalUrl(Input.ReturnUrl))
        // {
        //     return Redirect(Input.ReturnUrl);
        // }
        //
        // return Redirect("~/");
    }
}
