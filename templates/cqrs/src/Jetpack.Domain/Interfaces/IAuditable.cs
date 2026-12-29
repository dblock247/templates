using System;

namespace Jetpack.Domain.Interfaces;

public interface IAuditable : IEntity
{
    public string CreatedBy { get; }
    public DateTime CreatedOnUtc { get; }
    public string? UpdateBy { get; }
    public DateTime? UpdatedOnUtc { get; }

    void Audit(bool isInsert, string userName);
}
