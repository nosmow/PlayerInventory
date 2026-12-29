using PlayerInventory.Domain.Entities;

namespace PlayerInventory.Application.Interfaces;

public interface IItemDefinitionRepository
{
    Task<List<ItemDefinition>> GetAllActiveAsync(CancellationToken ct = default);
    Task<ItemDefinition?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default);
    void Add(ItemDefinition definition);
}