using System.Linq.Expressions;

namespace RestaurantPOS.Application.Interfaces.Repositories;

/// <summary>
/// Generic repository interface — defines the contract for data access.
/// 
/// WHY generic repository?
/// - All modules follow the same pattern: no repeated CRUD boilerplate
/// - Unit tests can mock IRepository&lt;T&gt; without touching the database
/// - Swapping EF Core for Dapper or another ORM only changes Persistence
/// 
/// WHY async/await everywhere?
/// - UI remains responsive during DB operations (critical for touch-screen POS)
/// - SQL queries can be 50–200ms; blocking the UI thread is unacceptable
/// </summary>
public interface IRepository<T> where T : class
{
    // ── Reads ──────────────────────────────────────────────────────────────
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<T>> FindAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken ct = default);

    Task<T?> FirstOrDefaultAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken ct = default);

    Task<bool> ExistsAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken ct = default);

    Task<int> CountAsync(
        Expression<Func<T, bool>>? predicate = null,
        CancellationToken ct = default);

    // ── Writes ─────────────────────────────────────────────────────────────
    Task AddAsync(T entity, CancellationToken ct = default);

    Task AddRangeAsync(IEnumerable<T> entities, CancellationToken ct = default);

    void Update(T entity);

    void UpdateRange(IEnumerable<T> entities);

    void Remove(T entity);

    void RemoveRange(IEnumerable<T> entities);

    // ── Paging ─────────────────────────────────────────────────────────────
    Task<(IReadOnlyList<T> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        Expression<Func<T, bool>>? predicate = null,
        Expression<Func<T, object>>? orderBy = null,
        bool ascending = true,
        CancellationToken ct = default);
}
