using PlayerInventory.Domain.Errors;

namespace PlayerInventory.Domain.Entities;

public class InventoryItem
{
    public Guid PlayerId { get; set; }
    public Guid ItemDefinitionId { get; set; }
    public int Quantity { get; set; }
    public byte[] RowVersion { get; set; }

    public void Add(int amount, int maxQuantity)
    {
       if (amount <= 0)
           throw InventoryErrors.InvalidAmount(amount);
       
       if (amount > maxQuantity - Quantity)
           throw InventoryErrors.MaxQuantityExceeded(maxQuantity);
       
       Quantity += amount;
    }

    public void Remove(int amount)
    {
        if (amount <= 0)
            throw InventoryErrors.InvalidAmount(amount);
        
        if (amount > Quantity)
            throw InventoryErrors.InsufficientQuantity(Quantity, amount);
        
        Quantity -= amount;
    }
}