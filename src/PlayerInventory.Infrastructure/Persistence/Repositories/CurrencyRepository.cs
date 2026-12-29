using Microsoft.EntityFrameworkCore;
using PlayerInventory.Application.Interfaces;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.Infrastructure.Persistence.Repositories;

public class CurrencyRepository(AppDbContext db) : ICurrencyRepository
{
    public Task<List<Currency>> GetAllAsync(CancellationToken ct = default)
    {
        return db.Currencies
            .AsNoTracking()
            .OrderBy(x => x.Code)
            .ToListAsync(ct);
    }

    public Task<Currency?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => db.Currencies.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default)
        => db.Currencies.AnyAsync(x => x.Code == code, ct);

    public void Add(Currency currency)
        => db.Currencies.Add(currency);
}