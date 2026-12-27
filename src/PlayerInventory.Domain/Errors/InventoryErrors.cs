using PlayerInventory.Domain.Exceptions;

namespace PlayerInventory.Domain.Errors;

public static class InventoryErrors
{
    public static DomainException InvalidAmount(int amount) =>
        new(ErrorType.Validation, "INVENTORY_INVALID_AMOUNT", $"Amount must be greater than zero, but was {amount}.");
    public static DomainException MaxQuantityExceeded(int max) =>
        new(ErrorType.Conflict, "INVENTORY_MAX_QUANTITY_EXCEEDED", $"Quantity cannot exceed {max}.");

    public static DomainException InsufficientQuantity(int available, int requested) =>
        new(ErrorType.Conflict, "INVENTORY>_INSUFFICIENT_QUANTITY",
            $"Requested {requested}, but only {available} available.");
}