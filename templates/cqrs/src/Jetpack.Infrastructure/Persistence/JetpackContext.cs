using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Jetpack.Application.Services;
using Jetpack.Application.Settings;
using Jetpack.Domain.Entities;
using Jetpack.Domain.Interfaces;
using Jetpack.Infrastructure.Persistence.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Jetpack.Infrastructure.Persistence;

internal class JetpackContext : DbContext
{
    private readonly IUserSession _userSession;
    public DbSet<Widget> Widgets { get; set; }

    public JetpackContext(DbContextOptions<JetpackContext> options
        , IUserSession userSession) : base(options)
    {
        _userSession = userSession;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Setup all datetime fields to be of kind UTC
        var dateTimeConverter = new ValueConverter<DateTime, DateTime>
            (v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        modelBuilder.UseValueConverterForType<DateTime>(dateTimeConverter);
        modelBuilder.UseValueConverterForType<DateTime?>(dateTimeConverter);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            // Overriding the default table name set by the DbSet name
            entityType.SetTableName(entityType.ClrType.Name);
            AddQueryFilters(modelBuilder, entityType);
        }

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }


    public override int SaveChanges()
    {
        BeforeSave();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        BeforeSave();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void BeforeSave()
    {
        var entries = ChangeTracker.Entries()
            .Where(x => x.State != EntityState.Unchanged);

        foreach (var entry in entries)
        {
            if (entry.State is EntityState.Added or EntityState.Modified && entry.Entity is IAuditable entity)
                entity.Audit(entry.State == EntityState.Added, _userSession.UserName);

            if (entry is { State: EntityState.Deleted, Entity: ISoftDeletable deletable })
            {
                entry.State = EntityState.Unchanged;
                deletable.Delete();
            }

            if (entry is not { State: EntityState.Deleted, Entity: IExpiringEntity expired })
                continue;

            entry.State = EntityState.Unchanged;
            expired.Expire();
        }
    }

    #region QueryFilters

    private void AddQueryFilters(ModelBuilder builder, IMutableEntityType entityType)
    {
        var method = typeof(JetpackContext).GetMethods()
            .Single(m => m.IsGenericMethod && m.Name == "AddQueryFiltersGen")
            .MakeGenericMethod((entityType.ClrType));

        method.Invoke(this, new object[] { entityType, builder });
    }

    public void AddQueryFiltersGen<T>(IMutableEntityType entityType, ModelBuilder builder) where T : class
    {
        if (entityType.BaseType != null)
        {
            return;
        }

        AddSoftDeleteFilter<T>(entityType, builder);
    }

    private void AddSoftDeleteFilter<T>(IMutableEntityType entityType, ModelBuilder builder) where T : class
    {
        if (typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType))
        {
            Expression<Func<T, bool>> expression = e => ((ISoftDeletable)e).DeletedOnUtc == null;
            builder.Entity<T>().HasQueryFilter(expression);
        }
    }

    #endregion
}
