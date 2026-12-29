using System;
using Jetpack.Domain.Interfaces;

namespace Jetpack.Domain.Common;

public abstract class BaseEntity : IAuditable
{
    public Guid Id { get; set; }
    public required string CreatedBy { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public string? UpdateBy { get; set; }
    public DateTime? UpdatedOnUtc { get; set; }

    public void Audit(bool isInsert, string userName)
    {
        var utcNow = DateTime.UtcNow;
        if (isInsert)
        {
            CreatedBy = userName;
            CreatedOnUtc = utcNow;
        }
        else
        {
            UpdateBy = userName;
            UpdatedOnUtc = utcNow;
        }
    }
}
