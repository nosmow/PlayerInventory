using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.Infrastructure.Persistence.Configurations;

public class PlayerConfiguration : IEntityTypeConfiguration<Player>
{
    public void Configure(EntityTypeBuilder<Player> builder)
    {
        builder.Property(x => x.Username).HasMaxLength(50);
        builder.Property(x => x.PasswordHash).HasMaxLength(256);
        builder.HasIndex(x => x.Username).IsUnique();
    }
}