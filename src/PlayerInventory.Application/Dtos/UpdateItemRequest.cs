using System.ComponentModel.DataAnnotations;
using PlayerInventory.Domain.Enums;

namespace PlayerInventory.Application.Dtos;

public record UpdateItemRequest(
    [Required, StringLength(100)] string Name,
    [StringLength(500)] string? Description,
    ItemRarity Rarity,
    [Range(1, int.MaxValue)] int MaxQuantity);