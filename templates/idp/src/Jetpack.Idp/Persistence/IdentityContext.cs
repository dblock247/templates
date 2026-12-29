using System.Reflection;
using Jetpack.Idp.Persistence.Domain.Abstractions;
using Jetpack.Idp.Persistence.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Jetpack.Idp.Persistence;

public class IdentityContext : DbContext, IIdentityContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<UserClaim> UserClaims { get; set; }
    public DbSet<UserSecret> UserSecrets { get; set; }

    public IdentityContext(DbContextOptions<IdentityContext> options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Setup all datetime fields to be of kind UTC
        var dateTimeConverter = new ValueConverter<DateTime, DateTime>
            (v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        // modelBuilder.UseValueConverterForType<DateTime>(dateTimeConverter);
        // modelBuilder.UseValueConverterForType<DateTime?>(dateTimeConverter);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            // Overriding the default table name set by the DbSet name
            if (((IConventionEntityType)entityType).GetTableNameConfigurationSource() != ConfigurationSource.Explicit)
            {
                entityType.SetTableName(entityType.ClrType.Name);
            }

            // AddQueryFilters(modelBuilder, entityType);
        }

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Subject)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.UserName)
            .IsUnique();

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba5"),
                Subject = "1",
                UserName = "John",
                Password = "password",
                Email = "john.doe@provider.com",
                Active = true,
                ConcurrencyStamp = $"{new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba5")}"
            },
            new User
            {
                Id = new Guid("83d17945-9f75-441e-a529-0fd3a14bf688"),
                Subject = "2",
                UserName = "Jane",
                Password = "password",
                Email = "jane.doe@provider.com",
                Active = true,
                ConcurrencyStamp = $"{new Guid("83d17945-9f75-441e-a529-0fd3a14bf688")}"
            });

        modelBuilder.Entity<UserClaim>().HasData(
            new UserClaim
            {
                Id = new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba6"),
                UserId = new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba5"),
                Type = "given_name",
                Value = "David",
                ConcurrencyStamp = $"{new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba5")}"
            },
            new UserClaim
            {
                Id = new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba7"),
                UserId = new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba5"),
                Type = "family_name",
                Value = "Doe",
                ConcurrencyStamp = $"{new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba5")}"
            },
            new UserClaim
            {
                Id = new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba8"),
                UserId = new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba5"),
                Type = "country",
                Value = "us",
                ConcurrencyStamp = $"{new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba5")}"
            },
            new UserClaim
            {
                Id = new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba9"),
                UserId = new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba5"),
                Type = "role",
                Value = "PayingUser",
                ConcurrencyStamp = $"{new Guid("b4f05721-48a3-4f1c-8949-f5078ba05ba5")}"
            },

            new UserClaim
            {
                Id = new Guid("83d17945-9f75-441e-a529-0fd3a14bf687"),
                UserId = new Guid("83d17945-9f75-441e-a529-0fd3a14bf688"),
                Type = "given_name",
                Value = "Jane",
                ConcurrencyStamp = $"{new Guid("83d17945-9f75-441e-a529-0fd3a14bf688")}"
            },
            new UserClaim
            {
                Id = new Guid("83d17945-9f75-441e-a529-0fd3a14bf686"),
                UserId = new Guid("83d17945-9f75-441e-a529-0fd3a14bf688"),
                Type = "family_name",
                Value = "Doe",
                ConcurrencyStamp = $"{new Guid("83d17945-9f75-441e-a529-0fd3a14bf688")}"
            },
            new UserClaim
            {
                Id = new Guid("83d17945-9f75-441e-a529-0fd3a14bf685"),
                UserId = new Guid("83d17945-9f75-441e-a529-0fd3a14bf688"),
                Type = "country",
                Value = "be",
                ConcurrencyStamp = $"{new Guid("83d17945-9f75-441e-a529-0fd3a14bf688")}"
            },
            new UserClaim
            {
                Id = new Guid("83d17945-9f75-441e-a529-0fd3a14bf684"),
                UserId = new Guid("83d17945-9f75-441e-a529-0fd3a14bf688"),
                Type = "role",
                Value = "FreeUser",
                ConcurrencyStamp = $"{new Guid("83d17945-9f75-441e-a529-0fd3a14bf688")}"
            });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        var entries = ChangeTracker.Entries()
            .Where(x => x.State == EntityState.Modified)
            .OfType<IConcurrencyAware>();

        foreach (var entry in entries)
        {
            entry.ConcurrencyStamp = $"{Guid.NewGuid()}";
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
