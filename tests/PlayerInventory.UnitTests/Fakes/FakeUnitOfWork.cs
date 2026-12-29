using PlayerInventory.Application.Interfaces;

namespace PlayerInventory.UnitTests.Fakes;

public class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }
    public Exception? ExceptionToThrow { get; set; }

    public Task SaveChangesAsync(CancellationToken ct = default)
    {
        if (ExceptionToThrow is not null)
            return Task.FromException(ExceptionToThrow);

        SaveCount++;
        return Task.CompletedTask;
    }
}
