using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlayerInventory.Api.Controllers;
using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Services;
using PlayerInventory.UnitTests.Fakes;

namespace PlayerInventory.UnitTests.Api;

public class CurrenciesControllerTests
{
    private readonly CurrenciesController _controller =
        new(new CurrencyService(new FakeCurrencyRepository(), new FakeUnitOfWork()));

    [Fact]
    public async Task Create_ReturnsCreatedAndGetAllListsIt()
    {
        var createResult = await _controller.Create(
            new CreateCurrencyRequest("gold", "Gold"), CancellationToken.None);
        var listResult = await _controller.GetAll(CancellationToken.None);

        var created = Assert.IsType<ObjectResult>(createResult);
        var currency = Assert.IsType<CurrencyResponse>(created.Value);
        Assert.Equal(StatusCodes.Status201Created, created.StatusCode);
        Assert.Equal("gold", currency.Code);

        var currencies = Assert.IsType<List<CurrencyResponse>>(Assert.IsType<OkObjectResult>(listResult).Value);
        Assert.Equal(currency, Assert.Single(currencies));
    }
}
