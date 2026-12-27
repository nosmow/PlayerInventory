using PlayerInventory.Domain.Exceptions;

namespace PlayerInventory.Domain.Errors;

public class CurrencyErrors
{
    public static DomainException InvalidAmount(int amount) =>
        new(ErrorType.Validation, "CURRENCY_INVALID_AMOUNT", $"Amount must be greater than zero, but was {amount}.");

    public static DomainException MaxBalanceExceeded(int max) =>
        new(ErrorType.Conflict, "CURRENCY_MAX_BALANCE_EXCEEDED", $"Balance cannot exceed {max}.");

    public static DomainException InsufficientFunds(int available, int requested) =>
        new(ErrorType.Conflict, "CURRENCY_INSUFFICIENT_FUNDS",
            $"Requested {requested}, but only {available} available.");
}