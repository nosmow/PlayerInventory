using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Exceptions;
using PlayerInventory.Application.Services;
using PlayerInventory.Domain.Entities;
using PlayerInventory.Domain.Exceptions;
using PlayerInventory.UnitTests.Fakes;

namespace PlayerInventory.UnitTests.Application;

public class InventoryServiceTests
{
    private readonly Player _player = new() { Id = Guid.NewGuid(), Username = "ana", PasswordHash = "hash" };
    private readonly ItemDefinition _potion =
        new() { Id = Guid.NewGuid(), Code = "potion_hp", Name = "Potion", MaxQuantity = 10 };
    private readonly Currency _gold = new() { Id = Guid.NewGuid(), Code = "gold", Name = "Gold" };

    private readonly FakeInventoryRepository _inventory;
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly InventoryService _service;

    public InventoryServiceTests()
    {
        var players = new FakePlayerRepository();
        var items = new FakeItemDefinitionRepository();
        var currencies = new FakeCurrencyRepository();
        players.Add(_player);
        items.Add(_potion);
        currencies.Add(_gold);

        _inventory = new FakeInventoryRepository(items, currencies);
        _service = new InventoryService(_inventory, players, items, currencies, _unitOfWork);
    }

    [Fact]
    public async Task Get_ReturnsItemsAndCurrencies()
    {
        await _service.GrantItemAsync(_player.Id, _potion.Id, 5);
        await _service.CreditAsync(_player.Id, _gold.Id, 100);

        var response = await _service.GetAsync(_player.Id);

        Assert.Equal(new InventoryItemResponse(_potion.Id, "potion_hp", "Potion", 5), Assert.Single(response.Items));
        Assert.Equal(new CurrencyBalanceResponse(_gold.Id, "gold", 100), Assert.Single(response.Currencies));
    }

    [Fact]
    public async Task Grant_CreatesRowOnceAndAccumulates()
    {
        await _service.GrantItemAsync(_player.Id, _potion.Id, 5);
        var response = await _service.GrantItemAsync(_player.Id, _potion.Id, 3);

        Assert.Equal(new InventoryItemResponse(_potion.Id, "potion_hp", "Potion", 8), response);
        Assert.Equal(8, Assert.Single(_inventory.Items).Quantity);
        Assert.Equal(2, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Grant_AboveMaxQuantity_ThrowsAndSavesNothing()
    {
        var exception = await Assert.ThrowsAsync<DomainException>(
            () => _service.GrantItemAsync(_player.Id, _potion.Id, 11));

        Assert.Equal("INVENTORY_MAX_QUANTITY_EXCEEDED", exception.Code);
        Assert.Empty(_inventory.Items);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Grant_InactiveItem_ThrowsConflict()
    {
        _potion.Deactivate();

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _service.GrantItemAsync(_player.Id, _potion.Id, 1));

        Assert.Equal("ITEM_INACTIVE", exception.Code);
    }

    [Fact]
    public async Task Consume_InactiveItem_ReducesQuantity()
    {
        await _service.GrantItemAsync(_player.Id, _potion.Id, 5);
        _potion.Deactivate();

        var response = await _service.ConsumeItemAsync(_player.Id, _potion.Id, 2);

        Assert.Equal(3, response.Quantity);
        Assert.Equal(3, Assert.Single(_inventory.Items).Quantity);
    }

    [Fact]
    public async Task Consume_AllUnits_RemovesRow()
    {
        await _service.GrantItemAsync(_player.Id, _potion.Id, 5);

        var response = await _service.ConsumeItemAsync(_player.Id, _potion.Id, 5);

        Assert.Equal(0, response.Quantity);
        Assert.Empty(_inventory.Items);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public async Task Consume_MoreThanOwned_ThrowsInsufficientQuantity(int owned)
    {
        if (owned > 0)
            await _service.GrantItemAsync(_player.Id, _potion.Id, owned);

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => _service.ConsumeItemAsync(_player.Id, _potion.Id, 10));

        Assert.Equal("INVENTORY_INSUFFICIENT_QUANTITY", exception.Code);
    }

    [Fact]
    public async Task CreditAndDebit_UpdateSingleBalance()
    {
        await _service.CreditAsync(_player.Id, _gold.Id, 100);
        await _service.CreditAsync(_player.Id, _gold.Id, 50);
        var response = await _service.DebitAsync(_player.Id, _gold.Id, 30);

        Assert.Equal(new CurrencyBalanceResponse(_gold.Id, "gold", 120), response);
        Assert.Equal(120, Assert.Single(_inventory.Balances).Amount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public async Task Debit_MoreThanBalance_ThrowsInsufficientFunds(int balance)
    {
        if (balance > 0)
            await _service.CreditAsync(_player.Id, _gold.Id, balance);

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => _service.DebitAsync(_player.Id, _gold.Id, 101));

        Assert.Equal("CURRENCY_INSUFFICIENT_FUNDS", exception.Code);
        Assert.Equal(balance, _inventory.Balances.Sum(x => x.Amount));
    }

    [Fact]
    public async Task UnknownIds_ThrowNotFound()
    {
        var unknown = Guid.NewGuid();

        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetAsync(unknown));
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GrantItemAsync(unknown, _potion.Id, 1));
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GrantItemAsync(_player.Id, unknown, 1));
        await Assert.ThrowsAsync<NotFoundException>(() => _service.ConsumeItemAsync(_player.Id, unknown, 1));
        await Assert.ThrowsAsync<NotFoundException>(() => _service.CreditAsync(_player.Id, unknown, 1));
        await Assert.ThrowsAsync<NotFoundException>(() => _service.DebitAsync(_player.Id, unknown, 1));
    }
}
