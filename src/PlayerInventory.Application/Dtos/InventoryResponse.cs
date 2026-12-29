namespace PlayerInventory.Application.Dtos;

public record InventoryResponse(
    List<InventoryItemResponse> Items,
    List<CurrencyBalanceResponse> Currencies);