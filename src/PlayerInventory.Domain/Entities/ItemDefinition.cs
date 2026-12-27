using PlayerInventory.Domain.Enums;
using PlayerInventory.Domain.Errors;

namespace PlayerInventory.Domain.Entities;

public class ItemDefinition : BaseEntity
{
    public required string Code { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public ItemRarity Rarity { get; set; } =  ItemRarity.None;
    public int MaxQuantity { get; set; } = 1;
    public bool IsActive { get; private set; } = true;
    
    public void Update(string name, string? description, ItemRarity rarity, int maxQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw ItemDefinitionErrors.NameRequired();

        if (maxQuantity <= 0)
            throw ItemDefinitionErrors.InvalidMaxQuantity(maxQuantity);
        
        Name = name;
        Description = description;
        Rarity = rarity;
        MaxQuantity = maxQuantity;
    }

    public void Deactivate()
        => IsActive = false;
}