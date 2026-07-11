using RestaurantPOS.Domain.Entities;

namespace RestaurantPOS.Application.Interfaces.Repositories;

/// <summary>
/// Unit of Work — groups multiple repository operations into a single
/// atomic database transaction.
/// 
/// WHY UoW?
/// Example: Place Order → Deduct Inventory → Record Payment.
/// If payment recording fails, you must roll back the order AND the inventory.
/// IUnitOfWork.SaveChangesAsync() commits ALL pending changes together,
/// or nothing at all. This guarantees data consistency.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    // ── Repositories (one per aggregate root) ──────────────────────────────
    IRepository<User>             Users             { get; }
    IRepository<Category>         Categories        { get; }
    IRepository<MenuItem>         MenuItems         { get; }
    IRepository<RestaurantTable>  Tables            { get; }
    IRepository<Order>            Orders            { get; }
    IRepository<OrderItem>        OrderItems        { get; }
    IRepository<OrderItemModifier> OrderItemModifiers { get; }
    IRepository<Payment>          Payments          { get; }
    IRepository<Customer>         Customers         { get; }
    IRepository<Ingredient>       Ingredients       { get; }
    IRepository<RecipeIngredient> RecipeIngredients { get; }
    IRepository<StockMovement>    StockMovements    { get; }
    IRepository<Supplier>         Suppliers         { get; }
    IRepository<AttendanceRecord> AttendanceRecords { get; }
    IRepository<AppSettings>      Settings          { get; }

    // ── Transaction Management ─────────────────────────────────────────────
    /// <summary>
    /// Persists all pending changes to the database in a single transaction.
    /// Returns the number of rows affected.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken ct = default);

    /// <summary>
    /// Begins an explicit database transaction for operations that span
    /// multiple SaveChanges calls (e.g., complex order workflows).
    /// </summary>
    Task BeginTransactionAsync(CancellationToken ct = default);

    /// <summary>Commits the current explicit transaction.</summary>
    Task CommitTransactionAsync(CancellationToken ct = default);

    /// <summary>Rolls back the current explicit transaction.</summary>
    Task RollbackTransactionAsync(CancellationToken ct = default);
}
