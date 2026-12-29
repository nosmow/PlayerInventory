using Microsoft.AspNetCore.Http;
using PlayerInventory.Api.Middleware;
using PlayerInventory.Application.Exceptions;
using PlayerInventory.Domain.Errors;
using PlayerInventory.Domain.Exceptions;

namespace PlayerInventory.UnitTests.Api;

public class GlobalExceptionHandlerTests
{
    private readonly FakeProblemDetailsService _problemDetails = new();
    private readonly DefaultHttpContext _httpContext = new();

    public static TheoryData<Exception, int, string> KnownExceptions => new()
    {
        { new InvalidCredentialsException(), 401, "AUTH_INVALID_CREDENTIALS" },
        { new NotFoundException("ITEM_NOT_FOUND", "Not found."), 404, "ITEM_NOT_FOUND" },
        { new ConflictException("ITEM_CODE_TAKEN", "Taken."), 409, "ITEM_CODE_TAKEN" },
        { InventoryErrors.InvalidAmount(0), 400, "INVENTORY_INVALID_AMOUNT" },
        { InventoryErrors.InsufficientQuantity(3, 10), 409, "INVENTORY_INSUFFICIENT_QUANTITY" },
        { new DomainException(ErrorType.NotFound, "TEST_NOT_FOUND", "Not found."), 404, "TEST_NOT_FOUND" }
    };

    [Theory]
    [MemberData(nameof(KnownExceptions), DisableDiscoveryEnumeration = true)]
    public async Task KnownException_WritesProblemDetails(Exception exception, int status, string code)
    {
        var handled = await new GlobalExceptionHandler(_problemDetails)
            .TryHandleAsync(_httpContext, exception, CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(status, _httpContext.Response.StatusCode);

        var problem = _problemDetails.Written!.ProblemDetails;
        Assert.Equal(status, problem.Status);
        Assert.Equal(exception.Message, problem.Detail);
        Assert.Equal(code, problem.Extensions["code"]);
    }

    [Fact]
    public async Task UnknownException_IsLeftToTheMiddleware()
    {
        var handled = await new GlobalExceptionHandler(_problemDetails)
            .TryHandleAsync(_httpContext, new InvalidOperationException("secret"), CancellationToken.None);

        Assert.False(handled);
        Assert.Null(_problemDetails.Written);
    }

    private sealed class FakeProblemDetailsService : IProblemDetailsService
    {
        public ProblemDetailsContext? Written { get; private set; }

        public ValueTask WriteAsync(ProblemDetailsContext context)
        {
            Written = context;
            return ValueTask.CompletedTask;
        }

        public async ValueTask<bool> TryWriteAsync(ProblemDetailsContext context)
        {
            await WriteAsync(context);
            return true;
        }
    }
}
