using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using RestaurantPOS.Domain.Entities;

namespace RestaurantPOS.Persistence.Context;

/// <summary>
/// The EF Core database context — the single gateway to SQL Server.
/// 
/// Design decisions:
/// 1. Configurations are in separate IEntityTypeConfiguration classes,
///    NOT in OnModelCreating inline — keeps this file readable.
/// 2. Global query filter for soft-delete is applied here once,
///    so ALL queries automatically exclude IsDeleted = true records.
/// 3. Audit fields (CreatedAt, UpdatedAt) are auto-set in SaveChangesAsync.
/// </summary>
public class RestaurantDbContext : DbContext
{
    public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options)
        : base(options) { }

    // ── DbSets ─────────────────────────────────────────────────────────────
    public DbSet<User>              Users              => Set<User>();
    public DbSet<Category>          Categories         => Set<Category>();
    public DbSet<MenuItem>          MenuItems          => Set<MenuItem>();
    public DbSet<RestaurantTable>   Tables             => Set<RestaurantTable>();
    public DbSet<Order>             Orders             => Set<Order>();
    public DbSet<OrderItem>         OrderItems         => Set<OrderItem>();
    public DbSet<OrderItemModifier> OrderItemModifiers => Set<OrderItemModifier>();
    public DbSet<Payment>           Payments           => Set<Payment>();
    public DbSet<Customer>          Customers          => Set<Customer>();
    public DbSet<Ingredient>        Ingredients        => Set<Ingredient>();
    public DbSet<RecipeIngredient>  RecipeIngredients  => Set<RecipeIngredient>();
    public DbSet<StockMovement>     StockMovements     => Set<StockMovement>();
    public DbSet<Supplier>          Suppliers          => Set<Supplier>();
    public DbSet<AttendanceRecord>  AttendanceRecords  => Set<AttendanceRecord>();
    public DbSet<AppSettings>       Settings           => Set<AppSettings>();

    // ── Model Configuration ────────────────────────────────────────────────
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Auto-discover all IEntityTypeConfiguration<T> classes in this assembly
        // WHY: Keeps OnModelCreating clean; each entity has its own config file
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RestaurantDbContext).Assembly);

        // Configure multiple relationships between Order and User (Waiter and Cashier)
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Waiter)
            .WithMany()
            .HasForeignKey(o => o.WaiterId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Cashier)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.CashierId)
            .OnDelete(DeleteBehavior.Restrict);

        // ── Global Query Filters (Soft Delete) ──────────────────────────────
        // WHY: These filters apply AUTOMATICALLY to every LINQ query.
        // Developers never need to add .Where(x => !x.IsDeleted) manually.
        modelBuilder.Entity<User>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Category>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<MenuItem>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<RestaurantTable>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Order>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<OrderItem>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Customer>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Ingredient>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Supplier>().HasQueryFilter(x => !x.IsDeleted);
    }

    // ── Audit Trail ────────────────────────────────────────────────────────
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        SetAuditFields();
        return base.SaveChanges();
    }

    /// <summary>
    /// Auto-populates CreatedAt and UpdatedAt on every save.
    /// WHY: Centralizing this here means no developer can forget to set timestamps.
    /// </summary>
    private void SetAuditFields()
    {
        var now = DateTime.UtcNow;

        foreach (EntityEntry<BaseEntity> entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    entry.Entity.UpdatedAt = now;
                    // Ensure new entities have a Guid (in case caller forgot)
                    if (entry.Entity.Id == Guid.Empty)
                        entry.Property(e => e.Id).CurrentValue = Guid.NewGuid();
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    // Protect immutable audit fields from modification
                    entry.Property(e => e.CreatedAt).IsModified = false;
                    entry.Property(e => e.CreatedByUserId).IsModified = false;
                    break;
            }
        }
    }
}
