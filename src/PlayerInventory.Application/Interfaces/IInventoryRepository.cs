using PlayerInventory.Application.Dtos;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.Application.Interfaces;

public interface IInventoryRepository
{
    Task<List<InventoryItemResponse>> GetItemsAsync(Guid playerId, CancellationToken ct = default);
    Task<InventoryItem?> GetItemAsync(Guid playerId, Guid itemId, CancellationToken ct = default);
    Task<List<CurrencyBalanceResponse>> GetBalancesAsync(Guid playerId, CancellationToken ct = default);
    Task<CurrencyBalance?> GetBalanceAsync(Guid playerId, Guid currencyId, CancellationToken ct = default);
    void AddItem(InventoryItem item);
    void RemoveItem(InventoryItem item);
    void AddBalance(CurrencyBalance balance);
}