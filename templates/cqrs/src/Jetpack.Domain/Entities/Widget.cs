using Jetpack.Domain.Common;

namespace Jetpack.Domain.Entities;

public class Widget : DeletableEntity
{
    public required string Name { get; set; }
}
