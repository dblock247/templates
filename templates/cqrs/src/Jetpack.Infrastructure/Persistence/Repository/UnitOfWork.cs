using System;
using System.Threading;
using System.Threading.Tasks;
using Jetpack.Domain.Services.Repository;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Jetpack.Infrastructure.Persistence.Repository;

internal class UnitOfWork : IDisposable, IUnitOfWork
{
    private readonly JetpackContext _context;

    public DatabaseFacade Database => _context.Database;

    public UnitOfWork(JetpackContext context)
    {
        _context = context;
        // Documents = new DocumentRepository(_context);
    }

    // public DocumentRepository Documents { get; init; }

    public int Commit()
    {
        return _context.SaveChanges();
    }

    public async Task<int> CommitAsync(CancellationToken ct = default)
    {
        return await _context.SaveChangesAsync(ct);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    public async Task DisposeAsync()
    {
        await _context.DisposeAsync();
    }
}
