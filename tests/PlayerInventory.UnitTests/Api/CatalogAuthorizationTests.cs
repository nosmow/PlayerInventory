using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using PlayerInventory.Api.Controllers;

namespace PlayerInventory.UnitTests.Api;

public class CatalogAuthorizationTests
{
    [Theory]
    [InlineData(typeof(ItemsController))]
    [InlineData(typeof(CurrenciesController))]
    public void Controller_RequiresAuthentication(Type controller)
        => Assert.NotNull(controller.GetCustomAttribute<AuthorizeAttribute>());

    [Theory]
    [InlineData(typeof(ItemsController), nameof(ItemsController.GetAll), null)]
    [InlineData(typeof(ItemsController), nameof(ItemsController.GetById), null)]
    [InlineData(typeof(ItemsController), nameof(ItemsController.Create), "Admin")]
    [InlineData(typeof(ItemsController), nameof(ItemsController.Update), "Admin")]
    [InlineData(typeof(ItemsController), nameof(ItemsController.Deactivate), "Admin")]
    [InlineData(typeof(CurrenciesController), nameof(CurrenciesController.GetAll), null)]
    [InlineData(typeof(CurrenciesController), nameof(CurrenciesController.Create), "Admin")]
    public void Action_RequiresExpectedRole(Type controller, string action, string? expectedRole)
    {
        var method = controller.GetMethod(action)!;

        Assert.Equal(expectedRole, method.GetCustomAttribute<AuthorizeAttribute>()?.Roles);
        Assert.Null(method.GetCustomAttribute<AllowAnonymousAttribute>());
    }
}
