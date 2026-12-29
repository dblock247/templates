using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Jetpack.Domain.Services.Repository;
using Microsoft.EntityFrameworkCore;

namespace Jetpack.Infrastructure.Persistence.Repository.Abstractions;

internal abstract class Repository<T> : IRepository<T> where T : class
{
    protected readonly DbContext Context;
    protected readonly DbSet<T> DataSet;

    protected Repository(DbContext context)
    {
        Context = context;
        DataSet = Context.Set<T>();
    }

    public T Single(Expression<Func<T, bool>>? predicate = null)
    {
        return predicate == null
            ? DataSet.Single()
            : DataSet.Single(predicate);
    }

    public async Task<T> SingleAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
    {
        return predicate == null
            ? await DataSet.SingleAsync(ct)
            : await DataSet.SingleAsync(predicate, ct);
    }

    public T? SingleOrDefault(Expression<Func<T, bool>>? predicate = null)
    {
        return predicate == null
            ? DataSet.SingleOrDefault()
            : DataSet.SingleOrDefault(predicate);
    }

    public async Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
    {
        return predicate == null
            ? await DataSet.SingleOrDefaultAsync(ct)
            : await DataSet.SingleOrDefaultAsync(predicate, ct);
    }

    public T First(Expression<Func<T, bool>>? predicate = null)
    {
        return predicate == null
            ? DataSet.First()
            : DataSet.First(predicate);
    }

    public async Task<T> FirstAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
    {
        return predicate == null
            ? await DataSet.FirstAsync(ct)
            : await DataSet.FirstAsync(predicate, ct);
    }

    public T? FirstOrDefault(Expression<Func<T, bool>>? predicate = null)
    {
        return predicate == null
            ? DataSet.FirstOrDefault()
            : DataSet.FirstOrDefault(predicate);
    }

    public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
    {
        return predicate == null
            ? await DataSet.FirstOrDefaultAsync(ct)
            : await DataSet.FirstOrDefaultAsync(predicate, ct);
    }

    public T Last(Expression<Func<T, bool>>? predicate = null)
    {
        return predicate == null
            ? DataSet.Last()
            : DataSet.Last(predicate);
    }

    public async Task<T> LastAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
    {
        return predicate == null
            ? await DataSet.LastAsync(ct)
            : await DataSet.LastAsync(predicate, ct);
    }

    public T? LastOrDefault(Expression<Func<T, bool>>? predicate = null)
    {
        return predicate == null
            ? DataSet.LastOrDefault()
            : DataSet.LastOrDefault(predicate);
    }

    public async Task<T?> LastOrDefaultAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
    {
        return predicate == null
            ? await DataSet.LastOrDefaultAsync(ct)
            : await DataSet.LastOrDefaultAsync(predicate, ct);
    }

    // Collection methods
    public bool Any(Expression<Func<T, bool>>? predicate = null)
    {
        return predicate == null
            ? DataSet.Any()
            : DataSet.Any(predicate);
    }

    public async Task<bool> AnyAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
    {
        return predicate == null
            ? await DataSet.AnyAsync(ct)
            : await DataSet.AnyAsync(predicate, ct);
    }

    public bool All(Expression<Func<T, bool>> predicate)
    {
        return DataSet.All(predicate);
    }

    public async Task<bool> AllAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
    {
        return await DataSet.AllAsync(predicate, ct);
    }

    // Query methods
    public List<T> GetAll()
    {
        return DataSet.ToList();
    }

    public async Task<List<T>> GetAllAsync(CancellationToken ct = default)
    {
        return await DataSet.ToListAsync(ct);
    }

    public List<T> Query(Expression<Func<T, bool>> predicate)
    {
        return DataSet.Where(predicate).ToList();
    }

    public async Task<List<T>> QueryAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
    {
        return await DataSet.Where(predicate).ToListAsync(ct);
    }

    public async Task<List<T>> Where(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
    {
        return await DataSet.Where(predicate).ToListAsync(ct);
    }

    // CRUD methods
    public void Add(T entity)
    {
        DataSet.Add(entity);
    }

    public async Task AddAsync(T entity, CancellationToken ct = default)
    {
        await DataSet.AddAsync(entity, ct);
    }

    public void AddRange(IEnumerable<T> entities)
    {
        DataSet.AddRange(entities);
    }

    public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken ct = default)
    {
        await DataSet.AddRangeAsync(entities, ct);
    }

    public void Remove(T entity)
    {
        DataSet.Remove(entity);
    }

    public void RemoveRange(IEnumerable<T> entities)
    {
        DataSet.RemoveRange(entities);
    }
}
