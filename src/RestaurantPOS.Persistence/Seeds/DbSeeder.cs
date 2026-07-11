using Microsoft.EntityFrameworkCore;
using RestaurantPOS.Domain.Entities;
using RestaurantPOS.Domain.Enums;
using RestaurantPOS.Persistence.Context;
using RestaurantPOS.Shared.Helpers;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantPOS.Persistence.Seeds;

/// <summary>
/// Seeds the SQL Server database with initial users, tables, categories, menu items, and settings.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(RestaurantDbContext context)
    {
        // 1. Ensure the database schema is created
        await context.Database.EnsureCreatedAsync();

        // 2. Seed Users
        if (!await context.Users.AnyAsync())
        {
            var users = new[]
            {
                new User
                {
                    FullName = "System Admin",
                    Username = "admin",
                    PasswordHash = PasswordHasher.HashPassword("admin123"),
                    Pin = "1234",
                    Role = UserRole.Admin,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    FullName = "Jane Cashier",
                    Username = "cashier",
                    PasswordHash = PasswordHasher.HashPassword("cashier123"),
                    Pin = "5555",
                    Role = UserRole.Cashier,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    FullName = "John Waiter",
                    Username = "waiter",
                    PasswordHash = PasswordHasher.HashPassword("waiter123"),
                    Pin = "7777",
                    Role = UserRole.Waiter,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };
            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();
        }

        // 3. Seed Tables
        if (!await context.Tables.AnyAsync())
        {
            var tables = new[]
            {
                new RestaurantTable { TableNumber = "T01", Capacity = 4, Status = TableStatus.Available, Section = "Main Hall", CreatedAt = DateTime.UtcNow },
                new RestaurantTable { TableNumber = "T02", Capacity = 2, Status = TableStatus.Available, Section = "Main Hall", CreatedAt = DateTime.UtcNow },
                new RestaurantTable { TableNumber = "T03", Capacity = 6, Status = TableStatus.Available, Section = "Window Side", CreatedAt = DateTime.UtcNow },
                new RestaurantTable { TableNumber = "T04", Capacity = 4, Status = TableStatus.Available, Section = "Outdoor Patio", CreatedAt = DateTime.UtcNow },
                new RestaurantTable { TableNumber = "VIP-1", Capacity = 8, Status = TableStatus.Available, Section = "VIP Cabin", CreatedAt = DateTime.UtcNow }
            };
            await context.Tables.AddRangeAsync(tables);
            await context.SaveChangesAsync();
        }

        // 4. Seed Categories
        if (!await context.Categories.AnyAsync())
        {
            var categories = new[]
            {
                new Category { Name = "Burgers", IconPath = "🍔", ColorHex = "#FF5722", DisplayOrder = 1, IsActive = true, CreatedAt = DateTime.UtcNow },
                new Category { Name = "Pizza", IconPath = "🍕", ColorHex = "#E91E63", DisplayOrder = 2, IsActive = true, CreatedAt = DateTime.UtcNow },
                new Category { Name = "Sides", IconPath = "🍟", ColorHex = "#FFC107", DisplayOrder = 3, IsActive = true, CreatedAt = DateTime.UtcNow },
                new Category { Name = "Drinks", IconPath = "🥤", ColorHex = "#00BCD4", DisplayOrder = 4, IsActive = true, CreatedAt = DateTime.UtcNow }
            };
            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            // 5. Seed Menu Items
            var burgerCat = categories[0].Id;
            var pizzaCat = categories[1].Id;
            var sideCat = categories[2].Id;
            var drinkCat = categories[3].Id;

            var menuItems = new[]
            {
                new MenuItem { Code = "BRG01", Name = "Classic Beef Burger", Description = "Juicy beef patty, cheddar, lettuce, tomato", CategoryId = burgerCat, PurchasePrice = 250, SalePrice = 450, IsActive = true, DisplayOrder = 1, CreatedAt = DateTime.UtcNow },
                new MenuItem { Code = "BRG02", Name = "Cheese Chicken Burger", Description = "Crispy chicken breast, cheese sauce, mayo", CategoryId = burgerCat, PurchasePrice = 220, SalePrice = 420, IsActive = true, DisplayOrder = 2, CreatedAt = DateTime.UtcNow },
                new MenuItem { Code = "PZ01", Name = "Margherita Pizza (Personal)", Description = "Mozzarella, fresh tomato sauce, basil", CategoryId = pizzaCat, PurchasePrice = 300, SalePrice = 590, IsActive = true, DisplayOrder = 1, CreatedAt = DateTime.UtcNow },
                new MenuItem { Code = "PZ02", Name = "Chicken Fajita Pizza (Medium)", Description = "Fajita chicken, onions, bell peppers, cheese", CategoryId = pizzaCat, PurchasePrice = 450, SalePrice = 890, IsActive = true, DisplayOrder = 2, CreatedAt = DateTime.UtcNow },
                new MenuItem { Code = "SD01", Name = "French Fries (Large)", Description = "Golden salted potato fries", CategoryId = sideCat, PurchasePrice = 80, SalePrice = 180, IsActive = true, DisplayOrder = 1, CreatedAt = DateTime.UtcNow },
                new MenuItem { Code = "SD02", Name = "Garlic Bread (4 Pcs)", Description = "Toasted garlic baguette slices with parsley", CategoryId = sideCat, PurchasePrice = 90, SalePrice = 200, IsActive = true, DisplayOrder = 2, CreatedAt = DateTime.UtcNow },
                new MenuItem { Code = "DK01", Name = "Coca Cola (Can)", Description = "Chilled 250ml soda can", CategoryId = drinkCat, PurchasePrice = 40, SalePrice = 90, IsActive = true, DisplayOrder = 1, CreatedAt = DateTime.UtcNow },
                new MenuItem { Code = "DK02", Name = "Mineral Water (Half Litre)", Description = "Chilled pure drinking water", CategoryId = drinkCat, PurchasePrice = 25, SalePrice = 50, IsActive = true, DisplayOrder = 2, CreatedAt = DateTime.UtcNow }
            };
            await context.MenuItems.AddRangeAsync(menuItems);
            await context.SaveChangesAsync();
        }

        // 6. Seed AppSettings
        if (!await context.Settings.AnyAsync())
        {
            var settings = new AppSettings
            {
                RestaurantName = "Bistro POS",
                Address = "123 Main Street, Food Sector",
                Phone = "+92 300 1234567",
                Email = "info@bistropos.com",
                DefaultGstPercent = 16,
                DefaultServiceChargePercent = 5,
                IsTaxInclusive = false,
                ReceiptFooterMessage = "Thank you for dining with us! Come back soon.",
                ThemeMode = "Dark",
                Currency = "PKR",
                CurrencySymbol = "Rs.",
                CreatedAt = DateTime.UtcNow
            };
            await context.Settings.AddAsync(settings);
            await context.SaveChangesAsync();
        }
    }
}
