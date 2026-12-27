using PlayerInventory.Domain.Enums;

namespace PlayerInventory.Domain.Exceptions;

public sealed class DomainException(ErrorType type, string code, string message) : Exception(message)
{
    public ErrorType ErrorType { get; } = type;
    public string Code { get; } = code;
}
