using PlayerInventory.Domain.Entities;
using PlayerInventory.Infrastructure.Persistence.Repositories;

namespace PlayerInventory.UnitTests.Infrastructure.Persistence;

public class ItemDefinitionRepositoryTests
{
    private readonly string _databaseName = Guid.NewGuid().ToString();

    private async Task<Guid> SaveItemAsync(string code, bool isActive = true)
    {
        await using var db = TestDbContextFactory.Create(_databaseName);
        var item = new ItemDefinition { Code = code, Name = code };

        if (!isActive)
            item.Deactivate();

        new ItemDefinitionRepository(db).Add(item);
        await db.SaveChangesAsync();
        return item.Id;
    }

    [Fact]
    public async Task GetAllActive_ReturnsOnlyActiveItemsOrderedByCode()
    {
        await SaveItemAsync("sword");
        await SaveItemAsync("bow", isActive: false);
        await SaveItemAsync("potion");
        await using var db = TestDbContextFactory.Create(_databaseName);

        var items = await new ItemDefinitionRepository(db).GetAllActiveAsync();

        Assert.Equal(["potion", "sword"], items.Select(x => x.Code));
    }

    [Fact]
    public async Task GetById_ReturnsMatchingItemOrNull()
    {
        var id = await SaveItemAsync("potion", isActive: false);
        await SaveItemAsync("sword");
        await using var db = TestDbContextFactory.Create(_databaseName);
        var repository = new ItemDefinitionRepository(db);

        Assert.Equal("potion", (await repository.GetByIdAsync(id))?.Code);
        Assert.Null(await repository.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetById_TracksItemSoChangesAreSaved()
    {
        var id = await SaveItemAsync("potion");

        await using (var db = TestDbContextFactory.Create(_databaseName))
        {
            var item = await new ItemDefinitionRepository(db).GetByIdAsync(id);
            item!.Deactivate();
            await db.SaveChangesAsync();
        }

        await using var otherDb = TestDbContextFactory.Create(_databaseName);
        Assert.Empty(await new ItemDefinitionRepository(otherDb).GetAllActiveAsync());
    }

    [Fact]
    public async Task ExistsByCode_IncludesInactiveItems()
    {
        await SaveItemAsync("potion", isActive: false);
        await using var db = TestDbContextFactory.Create(_databaseName);
        var repository = new ItemDefinitionRepository(db);

        Assert.True(await repository.ExistsByCodeAsync("potion"));
        Assert.False(await repository.ExistsByCodeAsync("unknown"));
    }
}
