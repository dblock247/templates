using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Jetpack.Idp.Pages.User.Registration;

public class InputModel
{
    public string ReturnUrl { get; set; } = null!;

    [MaxLength(200)]
    [Display(Name = "Username")]
    public string UserName { get; set; } = null!;

    [MaxLength(250)]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = null!;

    [MaxLength(250)]
    [Display(Name = "Email")]
    public string Email { get; set; } = null!;

    [MaxLength(250)]
    [Display(Name = "Given name")]
    public string GivenName { get; set; } = null!;

    [Required]
    [MaxLength(200)]
    [Display(Name = "Family name")]
    public string FamilyName { get; set; } = null!;

    [Required]
    [MaxLength(2)]
    [Display(Name = "Country")]
    public string Country { get; set; } = null!;

    public SelectList CountryCodes { get; set; }
        = new(new[]
        {
            new { Id = "be", Value = "Belgium" },
            new { Id = "us", Value = "United States of America" },
            new { Id = "in", Value = "India" },
        }, "Id", "Value");
}
