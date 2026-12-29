using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PlayerInventory.Application.Interfaces;
using PlayerInventory.Domain.Entities;
using PlayerInventory.Domain.Enums;

namespace PlayerInventory.Infrastructure.Persistence;

public class DevelopmentSeeder(AppDbContext db, IPasswordHasher passwordHasher, IConfiguration config)
{
    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await db.Players.AnyAsync(x => x.Role == PlayerRole.Admin, ct))
            return;
        
        string? password = config["Seed:AdminPassword"];
        
        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Seed:AdminPassword is missing. Set it with dotnet user-secrets.");

        db.Players.Add(new Player
        {
            Username = "admin",
            PasswordHash = passwordHasher.Hash(password),
            Role = PlayerRole.Admin
        });
        
        await db.SaveChangesAsync(ct);
    }
}