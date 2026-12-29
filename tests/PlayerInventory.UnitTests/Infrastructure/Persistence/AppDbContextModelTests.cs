using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using PlayerInventory.Domain.Entities;
using PlayerInventory.Infrastructure.Persistence;

namespace PlayerInventory.UnitTests.Infrastructure.Persistence;

public class AppDbContextModelTests
{
    // Never opened: building the model does not need a database.
    private static AppDbContext CreateContext()
        => new(new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=unused;Database=unused")
            .Options);

    private static IEntityType GetEntity(Type type)
    {
        using var db = CreateContext();
        return db.Model.FindEntityType(type)!;
    }

    [Fact]
    public void Model_ContainsOnlyTheFiveEntities()
    {
        using var db = CreateContext();

        Assert.Equal(
            [
                nameof(Currency), nameof(CurrencyBalance), nameof(InventoryItem),
                nameof(ItemDefinition), nameof(Player)
            ],
            db.Model.GetEntityTypes().Select(x => x.ClrType.Name).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Migrations_AreUpToDateWithModel()
    {
        using var db = CreateContext();

        Assert.False(db.Database.HasPendingModelChanges());
    }

    [Theory]
    [InlineData(typeof(Player), nameof(Player.Username))]
    [InlineData(typeof(ItemDefinition), nameof(ItemDefinition.Code))]
    [InlineData(typeof(Currency), nameof(Currency.Code))]
    public void NaturalKey_HasUniqueIndex(Type type, string property)
    {
        var index = Assert.Single(GetEntity(type).GetIndexes());

        Assert.Equal([property], index.Properties.Select(x => x.Name));
        Assert.True(index.IsUnique);
    }

    [Theory]
    [InlineData(typeof(Player), nameof(Player.Username), 50)]
    [InlineData(typeof(Player), nameof(Player.PasswordHash), 256)]
    [InlineData(typeof(ItemDefinition), nameof(ItemDefinition.Code), 50)]
    [InlineData(typeof(ItemDefinition), nameof(ItemDefinition.Name), 100)]
    [InlineData(typeof(ItemDefinition), nameof(ItemDefinition.Description), 500)]
    [InlineData(typeof(Currency), nameof(Currency.Code), 50)]
    [InlineData(typeof(Currency), nameof(Currency.Name), 100)]
    public void StringProperty_HasMaxLength(Type type, string property, int expected)
        => Assert.Equal(expected, GetEntity(type).FindProperty(property)!.GetMaxLength());

    [Theory]
    [InlineData(typeof(InventoryItem), nameof(InventoryItem.PlayerId), nameof(InventoryItem.ItemDefinitionId))]
    [InlineData(typeof(CurrencyBalance), nameof(CurrencyBalance.PlayerId), nameof(CurrencyBalance.CurrencyId))]
    public void PlayerOwnedEntity_HasCompositePrimaryKey(Type type, string first, string second)
        => Assert.Equal([first, second], GetEntity(type).FindPrimaryKey()!.Properties.Select(x => x.Name));

    [Theory]
    [InlineData(typeof(InventoryItem), nameof(InventoryItem.PlayerId), typeof(Player), DeleteBehavior.Cascade)]
    [InlineData(typeof(InventoryItem), nameof(InventoryItem.ItemDefinitionId), typeof(ItemDefinition), DeleteBehavior.Restrict)]
    [InlineData(typeof(CurrencyBalance), nameof(CurrencyBalance.PlayerId), typeof(Player), DeleteBehavior.Cascade)]
    [InlineData(typeof(CurrencyBalance), nameof(CurrencyBalance.CurrencyId), typeof(Currency), DeleteBehavior.Restrict)]
    public void PlayerOwnedEntity_HasForeignKey(Type type, string property, Type principal, DeleteBehavior onDelete)
    {
        var foreignKey = Assert.Single(GetEntity(type).GetForeignKeys(),
            x => x.PrincipalEntityType.ClrType == principal);

        Assert.Equal([property], foreignKey.Properties.Select(x => x.Name));
        Assert.Equal(onDelete, foreignKey.DeleteBehavior);
    }

    [Theory]
    [InlineData(typeof(InventoryItem))]
    [InlineData(typeof(CurrencyBalance))]
    public void PlayerOwnedEntity_RowVersionDetectsConcurrency(Type type)
    {
        var rowVersion = GetEntity(type).FindProperty("RowVersion")!;

        Assert.True(rowVersion.IsConcurrencyToken);
        Assert.Equal(ValueGenerated.OnAddOrUpdate, rowVersion.ValueGenerated);
    }
}
