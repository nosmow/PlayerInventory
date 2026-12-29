using Microsoft.EntityFrameworkCore;
using PlayerInventory.Application.Interfaces;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.Infrastructure.Persistence.Repositories;

public class PlayerRepository(AppDbContext db) : IPlayerRepository
{
    public Task<Player?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => db.Players.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<Player?> GetByUsernameAsync(string username, CancellationToken ct = default)
        => db.Players.FirstOrDefaultAsync(x => x.Username == username, ct);

    public void Add(Player player)
        => db.Players.Add(player);
}