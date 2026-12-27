using PlayerInventory.Domain.Entities;
using PlayerInventory.Domain.Exceptions;

namespace PlayerInventory.UnitTests.Domain;

public class InventoryItemTests
{
    private const int MaxQuantity = 10;

    private static InventoryItem CreateItem(int quantity = 0)
    {
        var item = new InventoryItem();
        if (quantity > 0)
            item.Add(quantity, MaxQuantity);
        return item;
    }

    [Fact]
    public void NewItem_StartsAtZero()
        => Assert.Equal(0, new InventoryItem().Quantity);

    [Theory]
    [InlineData(3, 8)]
    [InlineData(5, MaxQuantity)]
    public void Add_WithinMax_IncreasesQuantity(int amount, int expected)
    {
        var item = CreateItem(5);

        item.Add(amount, MaxQuantity);

        Assert.Equal(expected, item.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Add_NonPositiveAmount_ThrowsAndKeepsQuantity(int amount)
    {
        var item = CreateItem(5);

        var ex = Assert.Throws<DomainException>(() => item.Add(amount, MaxQuantity));

        Assert.Equal("INVENTORY_INVALID_AMOUNT", ex.Code);
        Assert.Equal(ErrorType.Validation, ex.ErrorType);
        Assert.Equal(5, item.Quantity);
    }

    [Theory]
    [InlineData(6, MaxQuantity)]
    [InlineData(int.MaxValue, MaxQuantity)] // No debe desbordar.
    [InlineData(1, 3)] // El máximo se redujo por debajo de la cantidad actual.
    public void Add_BeyondMax_ThrowsAndKeepsQuantity(int amount, int maxQuantity)
    {
        var item = CreateItem(5);

        var ex = Assert.Throws<DomainException>(() => item.Add(amount, maxQuantity));

        Assert.Equal("INVENTORY_MAX_QUANTITY_EXCEEDED", ex.Code);
        Assert.Equal(ErrorType.Conflict, ex.ErrorType);
        Assert.Equal(5, item.Quantity);
    }

    [Theory]
    [InlineData(2, 3)]
    [InlineData(5, 0)]
    public void Remove_AvailableAmount_ReducesQuantity(int amount, int expected)
    {
        var item = CreateItem(5);

        item.Remove(amount);

        Assert.Equal(expected, item.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Remove_NonPositiveAmount_ThrowsAndKeepsQuantity(int amount)
    {
        var item = CreateItem(5);

        var ex = Assert.Throws<DomainException>(() => item.Remove(amount));

        Assert.Equal("INVENTORY_INVALID_AMOUNT", ex.Code);
        Assert.Equal(ErrorType.Validation, ex.ErrorType);
        Assert.Equal(5, item.Quantity);
    }

    [Fact]
    public void Remove_MoreThanAvailable_ThrowsAndKeepsQuantity()
    {
        var item = CreateItem(5);

        var ex = Assert.Throws<DomainException>(() => item.Remove(6));

        Assert.Equal("INVENTORY_INSUFFICIENT_QUANTITY", ex.Code);
        Assert.Equal(ErrorType.Conflict, ex.ErrorType);
        Assert.Equal(5, item.Quantity);
    }
}
