using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PlayerInventory.Domain.Entities;
using PlayerInventory.Domain.Enums;
using PlayerInventory.Infrastructure.Persistence;
using PlayerInventory.UnitTests.Fakes;

namespace PlayerInventory.UnitTests.Infrastructure.Persistence;

public class DevelopmentSeederTests
{
    private const string Password = "Admin123!";

    private readonly string _databaseName = Guid.NewGuid().ToString();
    private readonly FakePasswordHasher _passwordHasher = new();

    // Each call uses a new context, like an application restart.
    private async Task SeedAsync(string? password = Password)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Seed:AdminPassword"] = password })
            .Build();

        await using var db = TestDbContextFactory.Create(_databaseName);
        await new DevelopmentSeeder(db, _passwordHasher, config).SeedAsync();
    }

    private async Task<List<Player>> GetPlayersAsync()
    {
        await using var db = TestDbContextFactory.Create(_databaseName);
        return await db.Players.ToListAsync();
    }

    [Fact]
    public async Task Seed_NoAdmin_CreatesAdminWithHashedPassword()
    {
        await SeedAsync();

        var admin = Assert.Single(await GetPlayersAsync());
        Assert.Equal("admin", admin.Username);
        Assert.Equal(PlayerRole.Admin, admin.Role);
        Assert.Equal(_passwordHasher.Hash(Password), admin.PasswordHash);
    }

    [Fact]
    public async Task Seed_Twice_DoesNotDuplicateAdmin()
    {
        await SeedAsync();
        await SeedAsync();

        Assert.Single(await GetPlayersAsync());
    }

    [Fact]
    public async Task Seed_OnlyRegularPlayers_CreatesAdmin()
    {
        await using (var db = TestDbContextFactory.Create(_databaseName))
        {
            db.Players.Add(new Player { Username = "dainer", PasswordHash = "hash" });
            await db.SaveChangesAsync();
        }

        await SeedAsync();

        Assert.Single(await GetPlayersAsync(), x => x.Role == PlayerRole.Admin);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task Seed_MissingPassword_ThrowsAndCreatesNothing(string? password)
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => SeedAsync(password));

        Assert.Empty(await GetPlayersAsync());
    }

    [Fact]
    public async Task Seed_AdminExists_DoesNotRequirePassword()
    {
        await SeedAsync();

        await SeedAsync(password: null);

        Assert.Single(await GetPlayersAsync());
    }
}
