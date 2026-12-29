using Microsoft.EntityFrameworkCore;
using PlayerInventory.Infrastructure.Persistence;

namespace PlayerInventory.UnitTests.Infrastructure.Persistence;

public static class TestDbContextFactory
{
    // Contexts created with the same name share their data.
    public static AppDbContext Create(string databaseName)
        => new(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(databaseName).Options);
}
