using System.Threading;
using System.Threading.Tasks;

namespace Jetpack.Domain.Services.Repository;

public interface IUnitOfWork
{
    // DocumentRepository Documents { get; init; }
    // LogRepository Logs { get; init; }
    // MappingRepository Mappings { get; init; }
    // SourceRepository Sources { get; init; }
    int Commit();
    Task<int> CommitAsync(CancellationToken ct = default);
    void Dispose();
    Task DisposeAsync();
}
