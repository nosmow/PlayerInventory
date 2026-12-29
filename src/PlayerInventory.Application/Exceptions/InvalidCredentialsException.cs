namespace PlayerInventory.Application.Exceptions;

public sealed class InvalidCredentialsException() : AppException("AUTH_INVALID_CREDENTIALS", "Invalid username or password.");