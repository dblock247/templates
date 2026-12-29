using System;
using Jetpack.Domain.Interfaces;

namespace Jetpack.Domain.Common;

public abstract class DeletableEntity : BaseEntity, ISoftDeletable
{
    public DateTime? DeletedOnUtc { get; set; }

    public void Delete()
    {
        DeletedOnUtc = DateTime.UtcNow;
    }
}
