using Microsoft.EntityFrameworkCore;
using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Interfaces;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.Infrastructure.Persistence.Repositories;

public class InventoryRepository(AppDbContext db) : IInventoryRepository
{
    public Task<List<InventoryItemResponse>> GetItemsAsync(Guid playerId, CancellationToken ct = default)
    {
        return (from row in db.InventoryItems
                where row.PlayerId == playerId
                join item in db.ItemDefinitions on row.ItemDefinitionId equals item.Id
                orderby item.Code
                select new InventoryItemResponse(item.Id, item.Code, item.Name, row.Quantity))
            .ToListAsync(ct);
    }

    public Task<InventoryItem?> GetItemAsync(Guid playerId, Guid itemId, CancellationToken ct = default)
        => db.InventoryItems.FirstOrDefaultAsync(x => x.PlayerId == playerId && x.ItemDefinitionId == itemId, ct);

    public Task<List<CurrencyBalanceResponse>> GetBalancesAsync(Guid playerId, CancellationToken ct = default)
    {
        return (from row in db.CurrencyBalances
                where row.PlayerId == playerId
                join currency in db.Currencies on row.CurrencyId equals currency.Id
                orderby currency.Code
                select new CurrencyBalanceResponse(currency.Id, currency.Code, row.Amount))
            .ToListAsync(ct);
    }

    public Task<CurrencyBalance?> GetBalanceAsync(Guid playerId, Guid currencyId, CancellationToken ct = default)
        => db.CurrencyBalances.FirstOrDefaultAsync(x => x.PlayerId == playerId && x.CurrencyId == currencyId, ct);

    public void AddItem(InventoryItem item)
        => db.InventoryItems.Add(item);

    public void RemoveItem(InventoryItem item)
        => db.InventoryItems.Remove(item);

    public void AddBalance(CurrencyBalance balance)
        => db.CurrencyBalances.Add(balance);
}