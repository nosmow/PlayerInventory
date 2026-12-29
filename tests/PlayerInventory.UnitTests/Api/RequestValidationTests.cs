using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.DependencyInjection;
using PlayerInventory.Application.Dtos;
using PlayerInventory.Domain.Enums;

namespace PlayerInventory.UnitTests.Api;

// Uses the MVC validator because Validator.TryValidateObject ignores attributes on record parameters.
public class RequestValidationTests
{
    public static TheoryData<object> ValidRequests => new()
    {
        new QuantityRequest(1),
        new AmountRequest(1),
        new RegisterRequest("ana", "12345678"),
        new LoginRequest("ana", "x"),
        new CreateCurrencyRequest("gold", "Gold"),
        new CreateItemRequest("potion", "Potion", null, ItemRarity.Common, 1),
        new UpdateItemRequest("Potion", null, ItemRarity.Common, 1)
    };

    public static TheoryData<object, string> InvalidRequests => new()
    {
        { new QuantityRequest(0), "Quantity" },
        { new QuantityRequest(-1), "Quantity" },
        { new AmountRequest(0), "Amount" },
        { new AmountRequest(-1), "Amount" },
        { new RegisterRequest("ab", "12345678"), "Username" },
        { new RegisterRequest(new string('a', 51), "12345678"), "Username" },
        { new RegisterRequest("ana", "1234567"), "Password" },
        { new RegisterRequest("ana", new string('a', 129)), "Password" },
        { new LoginRequest("", "x"), "Username" },
        { new LoginRequest("ana", ""), "Password" },
        { new CreateCurrencyRequest(" ", "Gold"), "Code" },
        { new CreateCurrencyRequest("gold", new string('a', 101)), "Name" },
        { new CreateItemRequest(new string('a', 51), "Potion", null, ItemRarity.Common, 1), "Code" },
        { new CreateItemRequest("potion", "Potion", new string('a', 501), ItemRarity.Common, 1), "Description" },
        { new CreateItemRequest("potion", "Potion", null, ItemRarity.Common, 0), "MaxQuantity" },
        { new UpdateItemRequest("", null, ItemRarity.Common, 1), "Name" },
        { new UpdateItemRequest("Potion", null, ItemRarity.Common, 0), "MaxQuantity" }
    };

    [Theory]
    [MemberData(nameof(ValidRequests), DisableDiscoveryEnumeration = true)]
    public void ValidRequest_HasNoErrors(object request)
        => Assert.Empty(GetInvalidFields(request));

    [Theory]
    [MemberData(nameof(InvalidRequests), DisableDiscoveryEnumeration = true)]
    public void InvalidRequest_ReportsOnlyTheInvalidField(object request, string field)
        => Assert.Equal(field, Assert.Single(GetInvalidFields(request)));

    private static List<string> GetInvalidFields(object request)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddControllers();
        using var provider = services.BuildServiceProvider();

        var context = new ActionContext();
        provider.GetRequiredService<IObjectModelValidator>().Validate(context, null, string.Empty, request);

        return context.ModelState.Where(x => x.Value!.Errors.Count > 0).Select(x => x.Key).ToList();
    }
}
