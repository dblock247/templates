using System;

namespace Jetpack.Domain.Interfaces;

public interface ISoftDeletable
{
    public DateTime? DeletedOnUtc { get; set; }

    void Delete();
}
