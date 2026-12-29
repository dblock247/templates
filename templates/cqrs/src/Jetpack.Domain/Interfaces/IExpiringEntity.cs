using System;

namespace Jetpack.Domain.Interfaces;

public interface IExpiringEntity
{
    public DateTime EffectiveOnUtc { get; }
    public DateTime? ExpiredOnUtc { get; }

    public void Expire(DateTime? expiredOn = null);
}
