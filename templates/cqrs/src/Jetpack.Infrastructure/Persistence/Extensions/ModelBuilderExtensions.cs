using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Jetpack.Infrastructure.Persistence.Extensions;

internal static class ModelBuilderExtensions
{
    extension(ModelBuilder builder)
    {
        public ModelBuilder UseValueConverterForType<T>(ValueConverter converter)
        {
            return builder.UseValueConverterForType(typeof(T), converter);
        }

        public ModelBuilder UseValueConverterForType(Type type, ValueConverter converter)
        {
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                var properties = entityType.ClrType.GetProperties()
                    .Where(x => x.PropertyType == type);

                foreach (var property in properties)
                    builder.Entity(entityType.Name).Property(property.Name)
                        .HasConversion(converter);
            }

            return builder;
        }
    }
}
