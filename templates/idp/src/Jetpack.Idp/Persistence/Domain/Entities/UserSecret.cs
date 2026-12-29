using System.ComponentModel.DataAnnotations;

namespace Jetpack.Idp.Persistence.Domain.Entities;

public class UserSecret : Entity
{
    [Required]
    public string Name { get; set; } = null!;

    [Required]
    public string Secret { get; set; } = null!;

    [Required]
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;
}
