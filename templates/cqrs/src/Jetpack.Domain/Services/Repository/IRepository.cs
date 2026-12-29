using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Jetpack.Domain.Services.Repository;

public interface IRepository<T> where T : class
{
    T Single(Expression<Func<T, bool>>? predicate = null);
    Task<T> SingleAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);
    T? SingleOrDefault(Expression<Func<T, bool>>? predicate = null);
    Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);
    T First(Expression<Func<T, bool>>? predicate = null);
    Task<T> FirstAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);
    T? FirstOrDefault(Expression<Func<T, bool>>? predicate = null);
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);
    T Last(Expression<Func<T, bool>>? predicate = null);
    Task<T> LastAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);
    T? LastOrDefault(Expression<Func<T, bool>>? predicate = null);
    Task<T?> LastOrDefaultAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);
    bool Any(Expression<Func<T, bool>>? predicate = null);
    Task<bool> AnyAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);
    bool All(Expression<Func<T, bool>> predicate);
    Task<bool> AllAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    List<T> GetAll();
    Task<List<T>> GetAllAsync(CancellationToken ct = default);
    List<T> Query(Expression<Func<T, bool>> predicate);
    Task<List<T>> QueryAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<List<T>> Where(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    void Add(T entity);
    Task AddAsync(T entity, CancellationToken ct = default);
    void AddRange(IEnumerable<T> entities);
    Task AddRangeAsync(IEnumerable<T> entities, CancellationToken ct = default);
    void Remove(T entity);
    void RemoveRange(IEnumerable<T> entities);
}
