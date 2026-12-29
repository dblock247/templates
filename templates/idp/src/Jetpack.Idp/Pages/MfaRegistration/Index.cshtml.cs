using System.Net;
using System.Security.Cryptography;
using System.Text;
using CodeGlyphX;
using CodeGlyphX.Rendering;
using Duende.IdentityModel;
using Jetpack.Idp.Persistence.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Jetpack.Idp.Pages.MfaRegistration;

[SecurityHeaders]
[Authorize]
public class Index : PageModel
{
    private readonly ILocalUserService _localUserService;

    private readonly char[] _chars =
        "ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".ToCharArray();

    public Index(ILocalUserService localUserService)
    {
        _localUserService = localUserService;
    }


    public ViewModel View { get; set; }

    [BindProperty]
    public InputModel Input { get; set; }

    public async Task<IActionResult> OnGet()
    {
        // var tokenData = RandomNumberGenerator.GetBytes(64);

        // var result = new StringBuilder();
        // for (var i = 0; i < 16; i++)
        // {
        //     var rnd = BitConverter.ToUInt32(tokenData, i * 4);
        //     var idx = rnd % _chars.Length;
        //     result.Append(_chars[idx]);
        // }

        // var secret = result.ToString();
        var subject = User.FindFirst(JwtClaimTypes.Subject)?.Value;
        var user = await _localUserService.GetUserBySubjectAsync(subject);



        // var keyUri = string.Format(
        //     "otpauth://totp/{0}:{1}?secret={2}&issuer={0}"
        //     , WebUtility.UrlEncode("jetpack.technologies")
        //     , WebUtility.UrlEncode(user.Email)
        //     , secret);

        var secret = OtpAuthSecret.ToBase32(
            RandomNumberGenerator.GetBytes(20));

        var qrCode = Otp
            .Totp("jetpack.technologies", user!.Email, secret);

        var uri = qrCode.Uri();
        var dataUri = qrCode.Render(OutputFormat.Png)
            .ToArray().ToPngDataUri();

        View = new ViewModel { KeyUri = uri, ImageSrc = dataUri };
        Input = new InputModel { Secret = secret };

        var bytes = qrCode.Render(OutputFormat.Png).ToArray();
        await System.IO.File.WriteAllBytesAsync(
            "/tmp/totp.png",
            bytes);

        return Page();
    }

    public async Task<IActionResult> OnPost()
    {
        if (!ModelState.IsValid) return Page();
        var subject = User.FindFirst(JwtClaimTypes.Subject)?.Value;
        if (!await _localUserService.AddUserSecret(subject, "TOTP", Input.Secret))
            throw new Exception("MFA registration error");

        await _localUserService.SaveChangesAsync();
        return Redirect("~/");

    }
}
