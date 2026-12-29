using PlayerInventory.Domain.Entities;

namespace PlayerInventory.Application.Interfaces;

public interface ICurrencyRepository
{
    Task<List<Currency>> GetAllAsync(CancellationToken ct = default);
    Task<Currency?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default);
    void Add(Currency currency);
}