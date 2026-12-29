using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PlayerInventory.Application.Interfaces;
using PlayerInventory.Infrastructure.Persistence;
using PlayerInventory.Infrastructure.Persistence.Repositories;
using PlayerInventory.Infrastructure.Security;

namespace PlayerInventory.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(o =>
            o.UseSqlServer(config.GetConnectionString("Default")));

        services.AddScoped<IPlayerRepository, PlayerRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<DevelopmentSeeder>();
        services.AddScoped<IItemDefinitionRepository, ItemDefinitionRepository>();
        services.AddScoped<ICurrencyRepository, CurrencyRepository>();
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        
        services.AddOptions<JwtOptions>()
            .Bind(config.GetSection(JwtOptions.SectionName))
            .Validate(o => o.IsValid(),
                "Invalid Jwt settings: Issuer, Audience and a Key of at least 32 bytes are required.")
            .ValidateOnStart();
        
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();
        
        return services;
    }
}