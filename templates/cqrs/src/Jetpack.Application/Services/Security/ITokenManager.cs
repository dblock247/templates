using System.Threading;
using System.Threading.Tasks;

namespace Jetpack.Application.Services.Security;

public interface ITokenManager
{
    Task<string?> GetTokenAsync(string scope, CancellationToken ct = default);
}
