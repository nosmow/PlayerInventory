using PlayerInventory.Application.Interfaces;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.UnitTests.Fakes;

public class FakeCurrencyRepository : ICurrencyRepository
{
    public List<Currency> Currencies { get; } = [];

    public Task<List<Currency>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult(Currencies.ToList());

    public Task<Currency?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Task.FromResult(Currencies.SingleOrDefault(x => x.Id == id));

    public Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default)
        => Task.FromResult(Currencies.Any(x => x.Code == code));

    public void Add(Currency currency)
    {
        // EF Core generates the key when the entity is added.
        if (currency.Id == Guid.Empty)
            currency.Id = Guid.NewGuid();

        Currencies.Add(currency);
    }
}
