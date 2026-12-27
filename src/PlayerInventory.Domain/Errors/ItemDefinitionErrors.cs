using PlayerInventory.Domain.Exceptions;

namespace PlayerInventory.Domain.Errors;

public static class ItemDefinitionErrors
{
    public static DomainException CodeRequired() =>
        new(ErrorType.Validation, "ITEM_DEFINITION_CODE_REQUIRED", "Code is required.");

    public static DomainException NameRequired() =>
        new(ErrorType.Validation, "ITEM_DEFINITION_NAME_REQUIRED", "Name is required.");

    public static DomainException InvalidMaxQuantity(int maxQuantity) =>
        new(ErrorType.Validation, "ITEM_DEFINITION_INVALID_MAX_QUANTITY",
            $"Max quantity must be greater than zero, but was {maxQuantity}.");
}
