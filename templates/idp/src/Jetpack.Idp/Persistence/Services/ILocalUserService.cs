using Jetpack.Idp.Persistence.Domain.Entities;

namespace Jetpack.Idp.Persistence.Services;

public interface ILocalUserService
{
    Task<bool> IsUserActiveAsync(string? subject, CancellationToken ct = default);
    Task<bool> ValidateCredentialAsync(string? userName, string? password, CancellationToken ct = default);
    Task<User?> GetUserByUserNameAsync(string? userName, CancellationToken ct = default);
    Task<IEnumerable<UserClaim>> GetUserClaimsBySubjectAsync(string? subject, CancellationToken ct = default);
    Task<User?> GetUserBySubjectAsync(string? subject, CancellationToken ct = default);
    void AddUser(User? user, string password);
    Task<bool> ActivateUserAsync(string securityCode, CancellationToken ct = default);

    Task<bool> AddUserSecret(string subject
        , string name
        , string secret
        , CancellationToken ct = default);

    Task<UserSecret?> GetUserSecretAsync(string subject, string name, CancellationToken ct = default);

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
