using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Interfaces;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.UnitTests.Fakes;

public class FakeInventoryRepository(FakeItemDefinitionRepository items, FakeCurrencyRepository currencies)
    : IInventoryRepository
{
    public List<InventoryItem> Items { get; } = [];
    public List<CurrencyBalance> Balances { get; } = [];

    public Task<List<InventoryItemResponse>> GetItemsAsync(Guid playerId, CancellationToken ct = default)
        => Task.FromResult(Items
            .Where(x => x.PlayerId == playerId)
            .Join(items.Items, x => x.ItemDefinitionId, i => i.Id,
                (x, i) => new InventoryItemResponse(i.Id, i.Code, i.Name, x.Quantity))
            .ToList());

    public Task<InventoryItem?> GetItemAsync(Guid playerId, Guid itemId, CancellationToken ct = default)
        => Task.FromResult(Items.SingleOrDefault(x => x.PlayerId == playerId && x.ItemDefinitionId == itemId));

    public Task<List<CurrencyBalanceResponse>> GetBalancesAsync(Guid playerId, CancellationToken ct = default)
        => Task.FromResult(Balances
            .Where(x => x.PlayerId == playerId)
            .Join(currencies.Currencies, x => x.CurrencyId, c => c.Id,
                (x, c) => new CurrencyBalanceResponse(c.Id, c.Code, x.Amount))
            .ToList());

    public Task<CurrencyBalance?> GetBalanceAsync(Guid playerId, Guid currencyId, CancellationToken ct = default)
        => Task.FromResult(Balances.SingleOrDefault(x => x.PlayerId == playerId && x.CurrencyId == currencyId));

    public void AddItem(InventoryItem item) => Items.Add(item);

    public void RemoveItem(InventoryItem item) => Items.Remove(item);

    public void AddBalance(CurrencyBalance balance) => Balances.Add(balance);
}
