using System;

namespace Jetpack.Application.Settings;

public class UserSession : IUserSession
{
    public Guid? ClientId { get; set; }
    public Guid? UserId { get; set; }
    public string? UserName { get; set; }
}
