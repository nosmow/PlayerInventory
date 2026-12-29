using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PlayerInventory.Application.Exceptions;
using PlayerInventory.Application.Interfaces;

namespace PlayerInventory.Infrastructure.Persistence;

public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    private const int UniqueIndexViolation = 2601;
    private const int UniqueConstraintViolation = 2627;

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConflictException("CONCURRENCY_CONFLICT",
                "The resource was modified by another request. Try again.", ex);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException
                                           {
                                               Number: UniqueIndexViolation or UniqueConstraintViolation
                                           })

        {
            throw new ConflictException("DUPLICATE_KEY",
                "A resource with the same unique value already exists.", ex);
        }
    }
}