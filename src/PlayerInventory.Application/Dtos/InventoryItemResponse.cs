namespace PlayerInventory.Application.Dtos;

public record InventoryItemResponse(Guid ItemId, string Code, string Name, int Quantity);