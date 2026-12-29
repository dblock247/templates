namespace Jetpack.Idp.Persistence.Domain.Entities;

public class UserClaim : Entity
{
    public Guid UserId { get; set; }
    public string Type { get; set; } = null!;
    public string Value { get; set; } = null!;
    public bool Active { get; set; }

    public User User { get; set; } = null!;
}
