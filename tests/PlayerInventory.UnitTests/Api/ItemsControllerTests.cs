using Microsoft.AspNetCore.Mvc;
using PlayerInventory.Api.Controllers;
using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Services;
using PlayerInventory.Domain.Enums;
using PlayerInventory.UnitTests.Fakes;

namespace PlayerInventory.UnitTests.Api;

public class ItemsControllerTests
{
    private readonly ItemsController _controller =
        new(new ItemService(new FakeItemDefinitionRepository(), new FakeUnitOfWork()));

    private async Task<ItemResponse> CreateItemAsync()
    {
        var result = await _controller.Create(
            new CreateItemRequest("potion_hp", "Potion", "Restores health", ItemRarity.Common, 99),
            CancellationToken.None);

        return Assert.IsType<ItemResponse>(Assert.IsType<CreatedAtActionResult>(result).Value);
    }

    private async Task<ItemResponse> GetItemAsync(Guid id)
        => Assert.IsType<ItemResponse>(
            Assert.IsType<OkObjectResult>(await _controller.GetById(id, CancellationToken.None)).Value);

    [Fact]
    public async Task Create_ReturnsCreatedPointingToGetById()
    {
        var result = await _controller.Create(
            new CreateItemRequest("potion_hp", "Potion", "Restores health", ItemRarity.Common, 99),
            CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var item = Assert.IsType<ItemResponse>(created.Value);
        Assert.Equal(nameof(ItemsController.GetById), created.ActionName);
        Assert.Equal(item.Id, created.RouteValues?["id"]);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithItems()
    {
        var item = await CreateItemAsync();

        var result = await _controller.GetAll(CancellationToken.None);

        var items = Assert.IsType<List<ItemResponse>>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.Equal(item, Assert.Single(items));
    }

    [Fact]
    public async Task GetById_ReturnsOkWithItem()
    {
        var item = await CreateItemAsync();

        Assert.Equal(item, await GetItemAsync(item.Id));
    }

    [Fact]
    public async Task Update_ReturnsNoContentAndChangesItem()
    {
        var item = await CreateItemAsync();

        var result = await _controller.Update(
            item.Id, new UpdateItemRequest("Big potion", "Heals more", ItemRarity.Rare, 10), CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        Assert.Equal("Big potion", (await GetItemAsync(item.Id)).Name);
    }

    [Fact]
    public async Task Deactivate_ReturnsNoContentAndDeactivatesItem()
    {
        var item = await CreateItemAsync();

        var result = await _controller.Deactivate(item.Id, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        Assert.False((await GetItemAsync(item.Id)).IsActive);
    }
}
