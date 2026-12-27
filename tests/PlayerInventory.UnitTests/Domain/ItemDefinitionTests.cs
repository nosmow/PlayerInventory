using PlayerInventory.Domain.Entities;
using PlayerInventory.Domain.Enums;
using PlayerInventory.Domain.Exceptions;

namespace PlayerInventory.UnitTests.Domain;

public class ItemDefinitionTests
{
    private static ItemDefinition CreateDefinition() => new()
    {
        Code = "SWORD",
        Name = "Sword",
        Description = "Basic sword",
        Rarity = ItemRarity.Common,
        MaxQuantity = 5
    };

    private static void AssertUnchanged(ItemDefinition definition)
    {
        Assert.Equal("SWORD", definition.Code);
        Assert.Equal("Sword", definition.Name);
        Assert.Equal("Basic sword", definition.Description);
        Assert.Equal(ItemRarity.Common, definition.Rarity);
        Assert.Equal(5, definition.MaxQuantity);
    }

    [Fact]
    public void NewDefinition_HasExpectedDefaults()
    {
        var definition = new ItemDefinition { Code = "SWORD", Name = "Sword" };

        Assert.Null(definition.Description);
        Assert.Equal(ItemRarity.None, definition.Rarity);
        Assert.Equal(1, definition.MaxQuantity);
        Assert.True(definition.IsActive);
    }

    [Fact]
    public void Update_ValidValues_ChangesEverythingExceptCode()
    {
        var definition = CreateDefinition();

        definition.Update("Excalibur", null, ItemRarity.Legendary, 1);

        Assert.Equal("SWORD", definition.Code);
        Assert.Equal("Excalibur", definition.Name);
        Assert.Null(definition.Description);
        Assert.Equal(ItemRarity.Legendary, definition.Rarity);
        Assert.Equal(1, definition.MaxQuantity);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Update_MissingName_ThrowsAndKeepsState(string? name)
    {
        var definition = CreateDefinition();

        var ex = Assert.Throws<DomainException>(
            () => definition.Update(name!, "New", ItemRarity.Epic, 20));

        Assert.Equal("ITEM_DEFINITION_NAME_REQUIRED", ex.Code);
        Assert.Equal(ErrorType.Validation, ex.ErrorType);
        AssertUnchanged(definition);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Update_NonPositiveMaxQuantity_ThrowsAndKeepsState(int maxQuantity)
    {
        var definition = CreateDefinition();

        var ex = Assert.Throws<DomainException>(
            () => definition.Update("New", "New", ItemRarity.Epic, maxQuantity));

        Assert.Equal("ITEM_DEFINITION_INVALID_MAX_QUANTITY", ex.Code);
        Assert.Equal(ErrorType.Validation, ex.ErrorType);
        AssertUnchanged(definition);
    }

    [Fact]
    public void Deactivate_IsIdempotent()
    {
        var definition = CreateDefinition();

        definition.Deactivate();
        definition.Deactivate();

        Assert.False(definition.IsActive);
    }
}
