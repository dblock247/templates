using System.ComponentModel.DataAnnotations;
using Jetpack.Idp.Persistence.Domain.Abstractions;

namespace Jetpack.Idp.Persistence.Domain.Entities;

public class Entity : IConcurrencyAware
{
    public Guid Id { get; set; }

    [ConcurrencyCheck]
    public string ConcurrencyStamp { get; set; } = Guid.NewGuid().ToString();
}
