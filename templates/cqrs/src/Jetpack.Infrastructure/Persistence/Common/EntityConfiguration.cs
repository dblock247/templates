using Jetpack.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jetpack.Infrastructure.Persistence.Common;

internal class EntityConfiguration<T> : IEntityTypeConfiguration<T> where T : class, IAuditable
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.CreatedBy)
            .IsUnicode()
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(e => e.UpdateBy)
            .IsUnicode()
            .HasMaxLength(255);
    }
}
