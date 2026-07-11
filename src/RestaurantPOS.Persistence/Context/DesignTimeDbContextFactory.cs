using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RestaurantPOS.Persistence.Context;

/// <summary>
/// Design-time DbContext factory required by EF Core Tools (dotnet-ef).
/// This allows migrations to be generated without running the host/UI application.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<RestaurantDbContext>
{
    public RestaurantDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<RestaurantDbContext>();
        
        // Use the default LocalDB connection string for migrations generation
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=RestaurantPOS;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;");

        return new RestaurantDbContext(optionsBuilder.Options);
    }
}
