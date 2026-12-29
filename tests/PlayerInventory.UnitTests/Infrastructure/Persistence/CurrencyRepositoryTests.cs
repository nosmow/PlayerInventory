using PlayerInventory.Domain.Entities;
using PlayerInventory.Infrastructure.Persistence.Repositories;

namespace PlayerInventory.UnitTests.Infrastructure.Persistence;

public class CurrencyRepositoryTests
{
    private readonly string _databaseName = Guid.NewGuid().ToString();

    private async Task<Guid> SaveCurrencyAsync(string code)
    {
        await using var db = TestDbContextFactory.Create(_databaseName);
        var currency = new Currency { Code = code, Name = code };
        new CurrencyRepository(db).Add(currency);
        await db.SaveChangesAsync();
        return currency.Id;
    }

    [Fact]
    public async Task GetAll_ReturnsCurrenciesOrderedByCode()
    {
        await SaveCurrencyAsync("gold");
        await SaveCurrencyAsync("diamond");
        await using var db = TestDbContextFactory.Create(_databaseName);

        var currencies = await new CurrencyRepository(db).GetAllAsync();

        Assert.Equal(["diamond", "gold"], currencies.Select(x => x.Code));
    }

    [Fact]
    public async Task GetById_ReturnsMatchingCurrencyOrNull()
    {
        var id = await SaveCurrencyAsync("gold");
        await SaveCurrencyAsync("diamond");
        await using var db = TestDbContextFactory.Create(_databaseName);
        var repository = new CurrencyRepository(db);

        Assert.Equal("gold", (await repository.GetByIdAsync(id))?.Code);
        Assert.Null(await repository.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task ExistsByCode_ReturnsWhetherCodeIsUsed()
    {
        await SaveCurrencyAsync("gold");
        await using var db = TestDbContextFactory.Create(_databaseName);
        var repository = new CurrencyRepository(db);

        Assert.True(await repository.ExistsByCodeAsync("gold"));
        Assert.False(await repository.ExistsByCodeAsync("unknown"));
    }
}
