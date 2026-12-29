using PlayerInventory.Application.Dtos;
using PlayerInventory.Domain.Entities;
using PlayerInventory.Infrastructure.Persistence.Repositories;

namespace PlayerInventory.UnitTests.Infrastructure.Persistence;

public class InventoryRepositoryTests
{
    private readonly string _databaseName = Guid.NewGuid().ToString();
    private readonly Guid _playerId = Guid.NewGuid();
    private readonly ItemDefinition _sword = new() { Id = Guid.NewGuid(), Code = "sword", Name = "Sword" };
    private readonly ItemDefinition _potion =
        new() { Id = Guid.NewGuid(), Code = "potion_hp", Name = "Potion", MaxQuantity = 10 };
    private readonly Currency _gold = new() { Id = Guid.NewGuid(), Code = "gold", Name = "Gold" };

    private async Task SeedAsync()
    {
        await using var db = TestDbContextFactory.Create(_databaseName);
        db.AddRange(_sword, _potion, _gold);

        var repository = new InventoryRepository(db);
        repository.AddItem(CreateItem(_playerId, _sword, 1));
        repository.AddItem(CreateItem(_playerId, _potion, 5));
        repository.AddItem(CreateItem(Guid.NewGuid(), _potion, 9));

        var balance = new CurrencyBalance { PlayerId = _playerId, CurrencyId = _gold.Id };
        balance.Credit(100);
        repository.AddBalance(balance);

        await db.SaveChangesAsync();
    }

    private static InventoryItem CreateItem(Guid playerId, ItemDefinition definition, int quantity)
    {
        var item = new InventoryItem { PlayerId = playerId, ItemDefinitionId = definition.Id };
        item.Add(quantity, definition.MaxQuantity);
        return item;
    }

    [Fact]
    public async Task GetItems_ReturnsOnlyPlayerItemsOrderedByCode()
    {
        await SeedAsync();
        await using var db = TestDbContextFactory.Create(_databaseName);

        var items = await new InventoryRepository(db).GetItemsAsync(_playerId);

        Assert.Equal([("potion_hp", 5), ("sword", 1)], items.Select(x => (x.Code, x.Quantity)));
    }

    [Fact]
    public async Task GetBalances_ReturnsPlayerBalances()
    {
        await SeedAsync();
        await using var db = TestDbContextFactory.Create(_databaseName);
        var repository = new InventoryRepository(db);

        var balance = Assert.Single(await repository.GetBalancesAsync(_playerId));

        Assert.Equal(new CurrencyBalanceResponse(_gold.Id, "gold", 100), balance);
        Assert.Equal(100, (await repository.GetBalanceAsync(_playerId, _gold.Id))?.Amount);
        Assert.Null(await repository.GetBalanceAsync(Guid.NewGuid(), _gold.Id));
    }

    [Fact]
    public async Task RemoveItem_DeletesRow()
    {
        await SeedAsync();
        await using (var db = TestDbContextFactory.Create(_databaseName))
        {
            var repository = new InventoryRepository(db);
            repository.RemoveItem((await repository.GetItemAsync(_playerId, _potion.Id))!);
            await db.SaveChangesAsync();
        }

        await using var verifyDb = TestDbContextFactory.Create(_databaseName);
        Assert.Null(await new InventoryRepository(verifyDb).GetItemAsync(_playerId, _potion.Id));
    }
}
