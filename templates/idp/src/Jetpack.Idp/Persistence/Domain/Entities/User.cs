using System.ComponentModel.DataAnnotations;

namespace Jetpack.Idp.Persistence.Domain.Entities;

public class User : Entity
{
    [MaxLength(250)]
    public string Subject { get; set; } = null!;

    [MaxLength(250)]
    public string UserName { get; set; } = null!;

    [MaxLength(200)]
    public string Password { get; set; } = null!;

    [Required]
    public bool Active { get; set; }

    [MaxLength(200)]
    public string Email { get; set; } = null!;

    [MaxLength(200)]
    public string? SecurityCode { get; set; } = null!;

    [MaxLength(200)]
    public DateTime SecurityCoeExpirationDate { get; set; }

    public List<UserClaim> Claims { get; set; } = [];
    public List<UserSecret> Secrets { get; set; } = [];
}
