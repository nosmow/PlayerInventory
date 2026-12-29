namespace PlayerInventory.Application.Exceptions;

public class NotFoundException(string code, string message) : AppException(code, message)
{
    
}