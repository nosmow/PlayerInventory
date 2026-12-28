using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.Infrastructure.Persistence.Configurations;

public class CurrencyBalanceConfiguration : IEntityTypeConfiguration<CurrencyBalance>
{
    public void Configure(EntityTypeBuilder<CurrencyBalance> builder)
    {
        builder.HasKey(x => new { x.PlayerId, x.CurrencyId });
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasOne<Player>().WithMany().HasForeignKey(x => x.PlayerId);
        builder.HasOne<Currency>().WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}