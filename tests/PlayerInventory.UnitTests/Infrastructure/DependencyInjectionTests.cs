using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PlayerInventory.Application;
using PlayerInventory.Application.Services;
using PlayerInventory.Infrastructure;
using PlayerInventory.Infrastructure.Persistence;
using PlayerInventory.Infrastructure.Security;

namespace PlayerInventory.UnitTests.Infrastructure;

public class DependencyInjectionTests
{
    private static ServiceProvider CreateProvider(string jwtKey)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                // Never opened: these tests only resolve services.
                ["ConnectionStrings:Default"] = "Server=unused;Database=unused",
                ["Jwt:Issuer"] = "test-issuer",
                ["Jwt:Audience"] = "test-audience",
                ["Jwt:Key"] = jwtKey
            })
            .Build();

        return new ServiceCollection()
            .AddSingleton<IConfiguration>(config)
            .AddApplication()
            .AddInfrastructure(config)
            .BuildServiceProvider(validateScopes: true);
    }

    [Fact]
    public async Task ValidConfiguration_ResolvesApplicationServices()
    {
        await using var provider = CreateProvider(new string('k', 32));
        await using var scope = provider.CreateAsyncScope();

        // Resolving them also resolves every repository and security dependency.
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<AuthService>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<ItemService>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<CurrencyService>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<InventoryService>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<DevelopmentSeeder>());
    }

    [Fact]
    public async Task ShortJwtKey_FailsOptionsValidation()
    {
        await using var provider = CreateProvider("short");

        Assert.Throws<OptionsValidationException>(
            () => provider.GetRequiredService<IOptions<JwtOptions>>().Value);
    }
}
