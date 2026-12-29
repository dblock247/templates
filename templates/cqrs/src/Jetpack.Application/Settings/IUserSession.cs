using System;

namespace Jetpack.Application.Settings;

public interface IUserSession
{
    public Guid? ClientId { get; }
    public Guid? UserId { get; }
    public string? UserName { get; }
}
