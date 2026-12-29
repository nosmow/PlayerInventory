namespace PlayerInventory.Application.Dtos;

public record CurrencyBalanceResponse(Guid CurrencyId, string Code, int Amount);