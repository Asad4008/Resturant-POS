using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RestaurantPOS.Application.Interfaces.Repositories;
using RestaurantPOS.Persistence.Context;
using RestaurantPOS.Persistence.Repositories;

namespace RestaurantPOS.Persistence;

/// <summary>
/// Extension method that registers all Persistence-layer services into the DI container.
/// 
/// WHY extension methods for DI registration?
/// Each layer owns its own registration. The UI's App.xaml.cs calls:
///   services.AddPersistence(configuration)
///   services.AddApplication()
///   services.AddInfrastructure()
/// 
/// This follows the "composition root" principle — the outermost layer
/// (UI) wires everything, but each layer declares its own needs.
/// </summary>
public static class PersistenceServiceExtensions
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        string connectionString)
    {
        // Register DbContext with SQL Server provider
        // Scoped lifetime: one instance per request/operation scope
        services.AddDbContext<RestaurantDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                // Retry on transient failures (network blip, SQL Server restart)
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null);

                // Warn if a query takes > 10 seconds (performance monitoring)
                sqlOptions.CommandTimeout(30);
            });

#if DEBUG
            // Log EF Core SQL queries in development only
            options.EnableSensitiveDataLogging();
            options.EnableDetailedErrors();
#endif
        });

        // Register UnitOfWork as Scoped — one per DI scope (same as DbContext)
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
