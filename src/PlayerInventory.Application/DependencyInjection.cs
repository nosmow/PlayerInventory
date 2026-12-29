using Microsoft.Extensions.DependencyInjection;
using PlayerInventory.Application.Services;

namespace PlayerInventory.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<ItemService>();
        services.AddScoped<CurrencyService>();
        services.AddScoped<InventoryService>();
        
        return services;
    }
}