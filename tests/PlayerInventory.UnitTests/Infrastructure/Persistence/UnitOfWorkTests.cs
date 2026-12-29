using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PlayerInventory.Application.Exceptions;
using PlayerInventory.Domain.Entities;
using PlayerInventory.Infrastructure.Persistence;

namespace PlayerInventory.UnitTests.Infrastructure.Persistence;

public class UnitOfWorkTests
{
    private sealed class FailingDbContext(Exception exception)
        : AppDbContext(new DbContextOptions<AppDbContext>())
    {
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => Task.FromException<int>(exception);
    }

    private static Task SaveWithFailureAsync(Exception exception)
        => new UnitOfWork(new FailingDbContext(exception)).SaveChangesAsync();

    // SqlException has no public constructor, so it is built through reflection.
    private static SqlException CreateSqlException(int number)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;

        var error = (SqlError)RuntimeHelpers.GetUninitializedObject(typeof(SqlError));
        typeof(SqlError).GetField("_number", flags)!.SetValue(error, number);

        var errors = (SqlErrorCollection)Activator.CreateInstance(typeof(SqlErrorCollection), nonPublic: true)!;
        typeof(SqlErrorCollection).GetMethod("Add", flags)!.Invoke(errors, [error]);

        var exception = (SqlException)Activator.CreateInstance(
            typeof(SqlException), flags, binder: null,
            args: ["SQL error.", errors, null, Guid.Empty], culture: null)!;

        Assert.Equal(number, exception.Number);
        return exception;
    }

    [Fact]
    public async Task SaveChanges_NoErrors_PersistsData()
    {
        var databaseName = Guid.NewGuid().ToString();
        await using var db = TestDbContextFactory.Create(databaseName);
        db.Players.Add(new Player { Username = "dainer", PasswordHash = "hash" });

        await new UnitOfWork(db).SaveChangesAsync();

        await using var otherDb = TestDbContextFactory.Create(databaseName);
        Assert.Equal(1, await otherDb.Players.CountAsync());
    }

    [Fact]
    public async Task SaveChanges_ConcurrencyError_ThrowsConflict()
    {
        var original = new DbUpdateConcurrencyException("Concurrency.");

        var ex = await Assert.ThrowsAsync<ConflictException>(() => SaveWithFailureAsync(original));

        Assert.Equal("CONCURRENCY_CONFLICT", ex.Code);
        Assert.Same(original, ex.InnerException);
    }

    [Theory]
    [InlineData(2601)]
    [InlineData(2627)]
    public async Task SaveChanges_UniqueViolation_ThrowsConflict(int sqlErrorNumber)
    {
        var original = new DbUpdateException("Duplicate.", CreateSqlException(sqlErrorNumber));

        var ex = await Assert.ThrowsAsync<ConflictException>(() => SaveWithFailureAsync(original));

        Assert.Equal("DUPLICATE_KEY", ex.Code);
        Assert.Same(original, ex.InnerException);
    }

    [Fact]
    public async Task SaveChanges_OtherSqlError_IsNotTranslated()
    {
        // 547: foreign key violation.
        var original = new DbUpdateException("Foreign key.", CreateSqlException(547));

        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => SaveWithFailureAsync(original));

        Assert.Same(original, ex);
    }
}
