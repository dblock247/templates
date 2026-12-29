using System.Security.Cryptography;
using Jetpack.Idp.Persistence.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Jetpack.Idp.Persistence.Services;

public class LocalUserService : ILocalUserService
{
    private readonly IIdentityContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;

    public LocalUserService(IIdentityContext context, IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }
    public async Task<bool> IsUserActiveAsync(string? subject, CancellationToken ct = default)
    {
        var user = await GetUserBySubjectAsync(subject, ct);
        return user?.Active ?? false;
    }

    public async Task<bool> ValidateCredentialAsync(string? userName, string? password, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
        {
            return false;
        }

        var user = await GetUserByUserNameAsync(userName, ct);
        if (user is null || !user.Active)
        {
            return false;
        }

        var verificationResult = _passwordHasher
            .VerifyHashedPassword(user, user.Password, password);

        return verificationResult == PasswordVerificationResult.Success;
    }

    public async Task<User?> GetUserByUserNameAsync(string? userName, CancellationToken ct = default)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.UserName == userName, ct);

        return user;
    }

    public async Task<IEnumerable<UserClaim>> GetUserClaimsBySubjectAsync(string? subject, CancellationToken ct = default)
    {
        var users = await _context.Users
            .Include(x => x.Claims)
            .Where(x => x.Subject == subject)
            .SelectMany(x => x.Claims)
            .ToListAsync(ct);

        return users;
    }

    public async Task<User?> GetUserBySubjectAsync(string? subject, CancellationToken ct = default)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.Subject == subject, ct);

        return user;
    }

    public void AddUser(User? user, string password)
    {
        if (user is null)
        {
            throw new ArgumentNullException(nameof(user));
        }

        if (_context.Users.Any(x => x.UserName == user.UserName))
        {
            throw new Exception("Username must be unique");
        }

        if (_context.Users.Any(x => x.Email == user.Email))
        {
            throw new Exception("Email must be unique");
        }

        user.SecurityCode = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(128));

        user.SecurityCoeExpirationDate = DateTime.UtcNow.AddHours(1);

        user.Password = _passwordHasher
            .HashPassword(user, password);

        _context.Users.Add(user);
    }

    public async Task<bool> ActivateUserAsync(string securityCode, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(securityCode))
        {
            throw new ArgumentNullException(nameof(securityCode));
        }

        var user = await _context.Users.FirstOrDefaultAsync(x =>
            x.SecurityCode == securityCode &&
            x.SecurityCoeExpirationDate >= DateTime.UtcNow, ct);

        if (user is null)
        {
            return false;
        }

        user.Active = true;
        user.SecurityCode = null;
        return true;
    }

    public async Task<bool> AddUserSecret(string subject
        , string name
        , string secret
        , CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(nameof(subject)))
        {
            throw new ArgumentNullException(nameof(subject));
        }

        if (string.IsNullOrWhiteSpace(nameof(name)))
        {
            throw new ArgumentNullException(nameof(name));
        }

        if (string.IsNullOrWhiteSpace(nameof(secret)))
        {
            throw new ArgumentNullException(nameof(secret));
        }

        var user = await GetUserBySubjectAsync(subject, ct);
        if (user is null)
        {
            return false;
        }

        user.Secrets.Add(new UserSecret
        {
            Name = name,
            Secret = secret
        });

        return true;
    }

    public async Task<UserSecret?> GetUserSecretAsync(string subject, string name, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(nameof(subject)))
        {
            throw new ArgumentNullException(nameof(subject));
        }

        if (string.IsNullOrWhiteSpace(nameof(name)))
        {
            throw new ArgumentNullException(nameof(name));
        }

        return await _context.UserSecrets
            .FirstOrDefaultAsync(x => x.User.Subject == subject
                && x.Name == name, ct);
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return await _context.SaveChangesAsync(ct);
    }
}
