using Microsoft.EntityFrameworkCore;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Player> Players => Set<Player>();
    public DbSet<ItemDefinition> ItemDefinitions => Set<ItemDefinition>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<CurrencyBalance> CurrencyBalances => Set<CurrencyBalance>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}