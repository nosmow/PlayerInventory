namespace PlayerInventory.Application.Exceptions;

public class ConflictException(string code, string message, Exception? innerException = null)
    : AppException(code, message, innerException);