using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Exceptions;
using PlayerInventory.Application.Interfaces;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.Application.Services;

public class InventoryService(
    IInventoryRepository inventory,
    IPlayerRepository players,
    IItemDefinitionRepository items,
    ICurrencyRepository currencies,
    IUnitOfWork unitOfWork)
{
    public async Task<InventoryResponse> GetAsync(Guid playerId, CancellationToken ct = default)
    {
        await EnsurePlayerExistsAsync(playerId, ct);

        return new InventoryResponse(
            await inventory.GetItemsAsync(playerId, ct),
            await inventory.GetBalancesAsync(playerId, ct));
    }

    public async Task<InventoryItemResponse> GrantItemAsync(Guid playerId, Guid itemId, int quantity,
        CancellationToken ct = default)
    {
        await EnsurePlayerExistsAsync(playerId, ct);
        var item = await FindItemAsync(itemId, ct);
        
        if (!item.IsActive)
            throw new ConflictException("ITEM_INACTIVE", $"Item '{item.Code}' is inactive and cannot be granted.");
        
        var existing = await inventory.GetItemAsync(playerId, itemId, ct);
        var row = existing ?? new InventoryItem { PlayerId = playerId, ItemDefinitionId = itemId };
        
        row.Add(quantity, item.MaxQuantity);
        
        if (existing is null)
            inventory.AddItem(row);

        await unitOfWork.SaveChangesAsync(ct);

        return ToResponse(item, row);
    }

    public async Task<InventoryItemResponse> ConsumeItemAsync(Guid playerId, Guid itemId, int quantity,
        CancellationToken ct = default)
    {
        await EnsurePlayerExistsAsync(playerId, ct);
        
        // Inactive items can still be consumed.
        var item = await FindItemAsync(itemId, ct);
        
        // A missing row behaves like quantity 0, so Remove always throws for it.
        var row = await inventory.GetItemAsync(playerId, itemId, ct) 
                  ?? new InventoryItem { PlayerId = playerId, ItemDefinitionId = itemId };
        
        row.Remove(quantity);
        
        if (row.Quantity == 0)
            inventory.RemoveItem(row);
        
        await unitOfWork.SaveChangesAsync(ct);
        
        return ToResponse(item, row);
    }

    public async Task<CurrencyBalanceResponse> CreditAsync(Guid playerId, Guid currencyId, int amount,
        CancellationToken ct = default)
    {
        await EnsurePlayerExistsAsync(playerId, ct);
        var currency = await FindCurrencyAsync(currencyId, ct);
        
        var existing = await inventory.GetBalanceAsync(playerId, currencyId, ct);
        var balance = existing ?? new CurrencyBalance { PlayerId = playerId, CurrencyId = currencyId };
        
        balance.Credit(amount);
        
        if (existing is null)
            inventory.AddBalance(balance);
        
        await unitOfWork.SaveChangesAsync(ct);
        
        return ToResponse(currency, balance);
    }

    public async Task<CurrencyBalanceResponse> DebitAsync(Guid playerId, Guid currencyId, int amount,
        CancellationToken ct = default)
    {
        await EnsurePlayerExistsAsync(playerId, ct);
        var currency = await FindCurrencyAsync(currencyId, ct);
        
        // A missing balance behaves like amount 0, so Debit always throws for it.
        var balance = await inventory.GetBalanceAsync(playerId, currencyId, ct)
                      ?? new CurrencyBalance { PlayerId = playerId, CurrencyId = currencyId };
        
        balance.Debit(amount);
        await unitOfWork.SaveChangesAsync(ct);

        return ToResponse(currency, balance);
    }
    
    private async Task EnsurePlayerExistsAsync(Guid id, CancellationToken ct)
    {
        if (await players.GetByIdAsync(id, ct) is null)
            throw new NotFoundException("PLAYER_NOT_FOUND", $"Player '{id}' was not found.");
    }
    
    private async Task<ItemDefinition> FindItemAsync(Guid id, CancellationToken ct)
        => await items.GetByIdAsync(id, ct)
           ?? throw new NotFoundException("ITEM_NOT_FOUND", $"Item '{id}' was not found.");

    private async Task<Currency> FindCurrencyAsync(Guid id, CancellationToken ct)
        => await currencies.GetByIdAsync(id, ct)
           ?? throw new NotFoundException("CURRENCY_NOT_FOUND", $"Currency '{id}' was not found.");

    private static InventoryItemResponse ToResponse(ItemDefinition item, InventoryItem row)
        => new(item.Id, item.Code, item.Name, row.Quantity);
    
    private static CurrencyBalanceResponse ToResponse(Currency currency, CurrencyBalance balance)
        => new(currency.Id, currency.Code, balance.Amount);
}