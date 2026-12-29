using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Exceptions;
using PlayerInventory.Application.Services;
using PlayerInventory.UnitTests.Fakes;

namespace PlayerInventory.UnitTests.Application;

public class CurrencyServiceTests
{
    private readonly FakeCurrencyRepository _currencies = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly CurrencyService _service;

    public CurrencyServiceTests()
        => _service = new CurrencyService(_currencies, _unitOfWork);

    [Fact]
    public async Task Create_NewCode_SavesCurrencyAndListsIt()
    {
        var response = await _service.CreateAsync(new CreateCurrencyRequest(" gold ", "Gold"));

        var currency = Assert.Single(_currencies.Currencies);
        Assert.Equal(new CurrencyResponse(currency.Id, "gold", "Gold"), response);
        Assert.Equal(response, Assert.Single(await _service.GetAllAsync()));
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Create_DuplicateCode_ThrowsConflict()
    {
        await _service.CreateAsync(new CreateCurrencyRequest("gold", "Gold"));

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => _service.CreateAsync(new CreateCurrencyRequest("gold", "Other")));

        Assert.Equal("CURRENCY_CODE_TAKEN", exception.Code);
        Assert.Single(_currencies.Currencies);
    }
}
