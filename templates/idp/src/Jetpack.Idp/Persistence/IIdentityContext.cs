using Jetpack.Idp.Persistence.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Jetpack.Idp.Persistence;

public interface IIdentityContext
{
    DbSet<User> Users { get; }
    DbSet<UserClaim> UserClaims { get; }
    DbSet<UserSecret> UserSecrets { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken());
}
