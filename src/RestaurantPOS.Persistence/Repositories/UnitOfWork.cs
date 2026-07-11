using Microsoft.EntityFrameworkCore.Storage;
using RestaurantPOS.Application.Interfaces.Repositories;
using RestaurantPOS.Domain.Entities;
using RestaurantPOS.Persistence.Context;

namespace RestaurantPOS.Persistence.Repositories;

/// <summary>
/// Unit of Work implementation.
/// Owns all repository instances and wraps the EF Core DbContext transaction.
/// 
/// WHY lazy initialization (field ?? new)?
/// Repositories are created on first access — no cost if a module never uses them.
/// All share the same DbContext instance so changes track together in one transaction.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly RestaurantDbContext _context;
    private IDbContextTransaction? _transaction;

    // ── Repository backing fields ──────────────────────────────────────────
    private IRepository<User>?              _users;
    private IRepository<Category>?          _categories;
    private IRepository<MenuItem>?          _menuItems;
    private IRepository<RestaurantTable>?   _tables;
    private IRepository<Order>?             _orders;
    private IRepository<OrderItem>?         _orderItems;
    private IRepository<OrderItemModifier>? _orderItemModifiers;
    private IRepository<Payment>?           _payments;
    private IRepository<Customer>?          _customers;
    private IRepository<Ingredient>?        _ingredients;
    private IRepository<RecipeIngredient>?  _recipeIngredients;
    private IRepository<StockMovement>?     _stockMovements;
    private IRepository<Supplier>?          _suppliers;
    private IRepository<AttendanceRecord>?  _attendanceRecords;
    private IRepository<AppSettings>?       _settings;

    public UnitOfWork(RestaurantDbContext context) => _context = context;

    // ── Repository Properties ──────────────────────────────────────────────
    public IRepository<User>              Users              => _users              ??= new GenericRepository<User>(_context);
    public IRepository<Category>          Categories         => _categories         ??= new GenericRepository<Category>(_context);
    public IRepository<MenuItem>          MenuItems          => _menuItems          ??= new GenericRepository<MenuItem>(_context);
    public IRepository<RestaurantTable>   Tables             => _tables             ??= new GenericRepository<RestaurantTable>(_context);
    public IRepository<Order>             Orders             => _orders             ??= new GenericRepository<Order>(_context);
    public IRepository<OrderItem>         OrderItems         => _orderItems         ??= new GenericRepository<OrderItem>(_context);
    public IRepository<OrderItemModifier> OrderItemModifiers => _orderItemModifiers ??= new GenericRepository<OrderItemModifier>(_context);
    public IRepository<Payment>           Payments           => _payments           ??= new GenericRepository<Payment>(_context);
    public IRepository<Customer>          Customers          => _customers          ??= new GenericRepository<Customer>(_context);
    public IRepository<Ingredient>        Ingredients        => _ingredients        ??= new GenericRepository<Ingredient>(_context);
    public IRepository<RecipeIngredient>  RecipeIngredients  => _recipeIngredients  ??= new GenericRepository<RecipeIngredient>(_context);
    public IRepository<StockMovement>     StockMovements     => _stockMovements     ??= new GenericRepository<StockMovement>(_context);
    public IRepository<Supplier>          Suppliers          => _suppliers          ??= new GenericRepository<Supplier>(_context);
    public IRepository<AttendanceRecord>  AttendanceRecords  => _attendanceRecords  ??= new GenericRepository<AttendanceRecord>(_context);
    public IRepository<AppSettings>       Settings           => _settings           ??= new GenericRepository<AppSettings>(_context);

    // ── Transaction Management ─────────────────────────────────────────────
    public async Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        await _context.SaveChangesAsync(ct);

    public async Task BeginTransactionAsync(CancellationToken ct = default) =>
        _transaction = await _context.Database.BeginTransactionAsync(ct);

    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is null) return;
        await _transaction.CommitAsync(ct);
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is null) return;
        await _transaction.RollbackAsync(ct);
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
