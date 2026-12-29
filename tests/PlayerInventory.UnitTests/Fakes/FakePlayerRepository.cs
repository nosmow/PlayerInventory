using PlayerInventory.Application.Interfaces;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.UnitTests.Fakes;

public class FakePlayerRepository : IPlayerRepository
{
    public List<Player> Players { get; } = [];

    public Task<Player?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Task.FromResult(Players.SingleOrDefault(x => x.Id == id));

    public Task<Player?> GetByUsernameAsync(string username, CancellationToken ct = default)
        => Task.FromResult(Players.SingleOrDefault(x => x.Username == username));

    public void Add(Player player)
    {
        // EF Core generates the key when the entity is added.
        if (player.Id == Guid.Empty)
            player.Id = Guid.NewGuid();

        Players.Add(player);
    }
}
