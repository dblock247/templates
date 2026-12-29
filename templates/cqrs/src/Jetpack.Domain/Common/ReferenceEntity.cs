using System;
using Jetpack.Domain.Interfaces;

namespace Jetpack.Domain.Common;

public abstract class ReferenceEntity : DeletableEntity, IReferenceEntity
{
    public Guid ReferenceId { get; set; }
}
