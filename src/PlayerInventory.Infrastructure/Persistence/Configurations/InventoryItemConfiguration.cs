using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.Infrastructure.Persistence.Configurations;

public class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItem>
{
    public void Configure(EntityTypeBuilder<InventoryItem> builder)
    {
        builder.HasKey(x => new { x.PlayerId, x.ItemDefinitionId });
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasOne<Player>().WithMany().HasForeignKey(x => x.PlayerId);
        builder.HasOne<ItemDefinition>().WithMany()
            .HasForeignKey(x => x.ItemDefinitionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}