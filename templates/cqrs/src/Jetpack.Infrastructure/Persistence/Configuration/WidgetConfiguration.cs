using Jetpack.Domain.Entities;
using Jetpack.Infrastructure.Persistence.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jetpack.Infrastructure.Persistence.Configuration;

internal class WidgetConfiguration : EntityConfiguration<Widget>
{
    public override void Configure(EntityTypeBuilder<Widget> builder)
    {
        builder.ToTable("Widget");
    }
}
