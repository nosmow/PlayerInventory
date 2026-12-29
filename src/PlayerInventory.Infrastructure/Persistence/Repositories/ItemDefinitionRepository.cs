using Microsoft.EntityFrameworkCore;
using PlayerInventory.Application.Interfaces;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.Infrastructure.Persistence.Repositories;

public class ItemDefinitionRepository(AppDbContext db) : IItemDefinitionRepository
{
    public Task<List<ItemDefinition>> GetAllActiveAsync(CancellationToken ct = default)
        => db.ItemDefinitions
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Code)
            .ToListAsync(ct);

    public Task<ItemDefinition?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => db.ItemDefinitions.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default)
        => db.ItemDefinitions.AnyAsync(x => x.Code == code, ct);

    public void Add(ItemDefinition definition)
        => db.ItemDefinitions.Add(definition);
}