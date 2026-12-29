using PlayerInventory.Domain.Entities;
using PlayerInventory.Infrastructure.Persistence.Repositories;

namespace PlayerInventory.UnitTests.Infrastructure.Persistence;

public class PlayerRepositoryTests
{
    private readonly string _databaseName = Guid.NewGuid().ToString();

    private async Task<Guid> SavePlayerAsync(string username)
    {
        await using var db = TestDbContextFactory.Create(_databaseName);
        var player = new Player { Username = username, PasswordHash = "hash" };
        new PlayerRepository(db).Add(player);
        await db.SaveChangesAsync();
        return player.Id;
    }

    [Fact]
    public async Task Add_GeneratesId()
        => Assert.NotEqual(Guid.Empty, await SavePlayerAsync("dainer"));

    [Fact]
    public async Task GetById_ReturnsMatchingPlayerOrNull()
    {
        var id = await SavePlayerAsync("dainer");
        await SavePlayerAsync("other");
        await using var db = TestDbContextFactory.Create(_databaseName);
        var repository = new PlayerRepository(db);

        Assert.Equal("dainer", (await repository.GetByIdAsync(id))?.Username);
        Assert.Null(await repository.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetByUsername_ReturnsMatchingPlayerOrNull()
    {
        var id = await SavePlayerAsync("dainer");
        await SavePlayerAsync("other");
        await using var db = TestDbContextFactory.Create(_databaseName);
        var repository = new PlayerRepository(db);

        Assert.Equal(id, (await repository.GetByUsernameAsync("dainer"))?.Id);
        Assert.Null(await repository.GetByUsernameAsync("unknown"));
    }
}
