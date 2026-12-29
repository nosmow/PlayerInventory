using PlayerInventory.Domain.Enums;

namespace PlayerInventory.Application.Dtos;

public record ItemResponse(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    ItemRarity Rarity,
    int MaxQuantity,
    bool IsActive);