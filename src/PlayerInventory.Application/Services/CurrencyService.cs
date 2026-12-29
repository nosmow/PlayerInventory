using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Exceptions;
using PlayerInventory.Application.Interfaces;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.Application.Services;

public class CurrencyService(ICurrencyRepository currencies, IUnitOfWork unitOfWork)
{
    public async Task<List<CurrencyResponse>> GetAllAsync(CancellationToken ct = default)
        => (await currencies.GetAllAsync(ct)).Select(ToResponse).ToList();

    public async Task<CurrencyResponse> CreateAsync(CreateCurrencyRequest request, CancellationToken ct = default)
    {
        var code = request.Code.Trim();

        if (await currencies.ExistsByCodeAsync(code, ct))
            throw new ConflictException("CURRENCY_CODE_TAKEN", $"Currency code '{code}' is already taken.");

        var currency = new Currency { Code = code, Name = request.Name.Trim() };
        
        currencies.Add(currency);
        await unitOfWork.SaveChangesAsync(ct);
        
        return ToResponse(currency);
    }

    private static CurrencyResponse ToResponse(Currency currency)
        => new(currency.Id, currency.Code, currency.Name);
}