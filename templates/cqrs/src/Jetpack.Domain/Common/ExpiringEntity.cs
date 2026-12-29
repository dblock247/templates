using System;
using Jetpack.Domain.Interfaces;

namespace Jetpack.Domain.Common;

public abstract class ExpiringEntity : BaseEntity, IExpiringEntity
{
    public DateTime EffectiveOnUtc { get; set; }
    public DateTime? ExpiredOnUtc { get; set; }

    public void Expire(DateTime? expiredOn = null)
    {
        ExpiredOnUtc = expiredOn ?? DateTime.UtcNow;
    }
}
