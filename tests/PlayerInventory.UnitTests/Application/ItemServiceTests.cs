using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Exceptions;
using PlayerInventory.Application.Services;
using PlayerInventory.Domain.Enums;
using PlayerInventory.UnitTests.Fakes;

namespace PlayerInventory.UnitTests.Application;

public class ItemServiceTests
{
    private static readonly CreateItemRequest Potion =
        new("potion_hp", "Potion", "Restores health", ItemRarity.Common, 99);

    private readonly FakeItemDefinitionRepository _items = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly ItemService _service;

    public ItemServiceTests()
        => _service = new ItemService(_items, _unitOfWork);

    [Fact]
    public async Task Create_NewCode_SavesItemAndReturnsResponse()
    {
        var response = await _service.CreateAsync(Potion with { Code = " potion_hp " });

        var item = Assert.Single(_items.Items);
        Assert.Equal(
            new ItemResponse(item.Id, "potion_hp", "Potion", "Restores health", ItemRarity.Common, 99, true),
            response);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Create_DuplicateCode_ThrowsConflict()
    {
        await _service.CreateAsync(Potion);

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _service.CreateAsync(Potion));

        Assert.Equal("ITEM_CODE_TAKEN", exception.Code);
        Assert.Single(_items.Items);
    }

    [Fact]
    public async Task Create_WithoutDescription_SavesNull()
    {
        var response = await _service.CreateAsync(Potion with { Description = null });

        Assert.Null(response.Description);
        Assert.Null(Assert.Single(_items.Items).Description);
    }

    [Fact]
    public async Task Update_ExistingItem_ChangesValues()
    {
        var id = (await _service.CreateAsync(Potion)).Id;

        await _service.UpdateAsync(id, new UpdateItemRequest(" Big potion ", " Heals more ", ItemRarity.Rare, 10));

        Assert.Equal(
            new ItemResponse(id, "potion_hp", "Big potion", "Heals more", ItemRarity.Rare, 10, true),
            await _service.GetByIdAsync(id));
        Assert.Equal(2, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Update_WithoutDescription_ClearsIt()
    {
        var id = (await _service.CreateAsync(Potion)).Id;

        await _service.UpdateAsync(id, new UpdateItemRequest("Potion", null, ItemRarity.Common, 99));

        Assert.Null((await _service.GetByIdAsync(id)).Description);
    }

    [Fact]
    public async Task Deactivate_HidesItemFromListButKeepsIt()
    {
        var id = (await _service.CreateAsync(Potion)).Id;

        await _service.DeactivateAsync(id);

        Assert.Empty(await _service.GetAllAsync());
        Assert.False((await _service.GetByIdAsync(id)).IsActive);
        Assert.Equal(2, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task UnknownId_ThrowsNotFound()
    {
        var id = Guid.NewGuid();

        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(id));
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateAsync(id, new UpdateItemRequest("Potion", null, ItemRarity.Common, 1)));
        await Assert.ThrowsAsync<NotFoundException>(() => _service.DeactivateAsync(id));
    }
}
