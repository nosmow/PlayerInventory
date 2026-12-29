using PlayerInventory.Application.Interfaces;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.UnitTests.Fakes;

public class FakeItemDefinitionRepository : IItemDefinitionRepository
{
    public List<ItemDefinition> Items { get; } = [];

    public Task<List<ItemDefinition>> GetAllActiveAsync(CancellationToken ct = default)
        => Task.FromResult(Items.Where(x => x.IsActive).ToList());

    public Task<ItemDefinition?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Task.FromResult(Items.SingleOrDefault(x => x.Id == id));

    public Task<bool> ExistsByCodeAsync(string code, CancellationToken ct = default)
        => Task.FromResult(Items.Any(x => x.Code == code));

    public void Add(ItemDefinition item)
    {
        // EF Core generates the key when the entity is added.
        if (item.Id == Guid.Empty)
            item.Id = Guid.NewGuid();

        Items.Add(item);
    }
}
