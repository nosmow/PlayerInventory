using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlayerInventory.Api.Controllers;
using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Services;
using PlayerInventory.Domain.Entities;
using PlayerInventory.UnitTests.Fakes;

namespace PlayerInventory.UnitTests.Api;

public class InventoryControllersTests
{
    private readonly Player _player = new() { Id = Guid.NewGuid(), Username = "ana", PasswordHash = "hash" };
    private readonly ItemDefinition _potion =
        new() { Id = Guid.NewGuid(), Code = "potion_hp", Name = "Potion", MaxQuantity = 10 };
    private readonly Currency _gold = new() { Id = Guid.NewGuid(), Code = "gold", Name = "Gold" };

    private readonly PlayerInventoriesController _admin;
    private readonly MyInventoryController _me;

    public InventoryControllersTests()
    {
        var players = new FakePlayerRepository();
        var items = new FakeItemDefinitionRepository();
        var currencies = new FakeCurrencyRepository();
        players.Add(_player);
        items.Add(_potion);
        currencies.Add(_gold);

        var service = new InventoryService(
            new FakeInventoryRepository(items, currencies), players, items, currencies, new FakeUnitOfWork());

        _admin = new PlayerInventoriesController(service);
        _me = new MyInventoryController(service)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", _player.Id.ToString())], "test"))
                }
            }
        };
    }

    private static T OkValue<T>(IActionResult result)
        => Assert.IsType<T>(Assert.IsType<OkObjectResult>(result).Value);

    [Theory]
    [InlineData(typeof(PlayerInventoriesController), "Admin")]
    [InlineData(typeof(MyInventoryController), null)]
    public void Controller_RequiresExpectedRole(Type controller, string? expectedRole)
    {
        var authorize = controller.GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(authorize);
        Assert.Equal(expectedRole, authorize.Roles);
    }

    [Fact]
    public async Task GrantThenConsume_UsesPlayerFromSubClaim()
    {
        var ct = CancellationToken.None;

        var granted = await _admin.Grant(_player.Id, _potion.Id, new QuantityRequest(5), ct);
        Assert.Equal(5, OkValue<InventoryItemResponse>(granted).Quantity);

        var consumed = await _me.Consume(_potion.Id, new QuantityRequest(2), ct);
        Assert.Equal(3, OkValue<InventoryItemResponse>(consumed).Quantity);

        var mine = OkValue<InventoryResponse>(await _me.Get(ct));
        Assert.Equal(3, Assert.Single(mine.Items).Quantity);
    }

    [Fact]
    public async Task CreditThenDebit_ReturnsNewBalance()
    {
        var ct = CancellationToken.None;

        var credited = await _admin.Credit(_player.Id, _gold.Id, new AmountRequest(100), ct);
        Assert.Equal(100, OkValue<CurrencyBalanceResponse>(credited).Amount);

        var debited = await _admin.Debit(_player.Id, _gold.Id, new AmountRequest(40), ct);
        Assert.Equal(60, OkValue<CurrencyBalanceResponse>(debited).Amount);

        var inventory = OkValue<InventoryResponse>(await _admin.Get(_player.Id, ct));
        Assert.Equal(60, Assert.Single(inventory.Currencies).Amount);
    }
}
