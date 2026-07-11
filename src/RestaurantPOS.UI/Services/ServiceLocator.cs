using Microsoft.Extensions.DependencyInjection;

namespace RestaurantPOS.UI.Services;

/// <summary>
/// DI-aware service locator for scenarios where constructor injection is impossible.
/// 
/// WHY does this exist?
/// WPF has edge cases where the framework creates instances bypassing DI:
///   - DataTemplates resolved by ItemsControl
///   - Some XAML-instantiated controls
///   - Design-time support in XAML editor
/// 
/// This is NOT a replacement for constructor injection. It's a last resort.
/// Use it only when DI cannot reach the caller.
/// 
/// Anti-pattern mitigation: It's internal and initialized once at startup.
/// It cannot be used to bypass DI in services or ViewModels.
/// </summary>
public static class ServiceLocator
{
    private static IServiceProvider? _provider;

    internal static void Initialize(IServiceProvider provider) =>
        _provider = provider;

    /// <summary>
    /// Resolves a service from the root DI container.
    /// Only for Singleton or Transient services.
    /// </summary>
    public static T GetService<T>() where T : notnull
    {
        if (_provider is null)
            throw new InvalidOperationException("ServiceLocator has not been initialized.");
        return _provider.GetRequiredService<T>();
    }

    /// <summary>Creates a new DI scope and resolves a scoped service.</summary>
    public static T GetScopedService<T>() where T : notnull
    {
        if (_provider is null)
            throw new InvalidOperationException("ServiceLocator has not been initialized.");
        using var scope = _provider.CreateScope();
        return scope.ServiceProvider.GetRequiredService<T>();
    }
}
