using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Services;
using PlayerInventory.Domain.Enums;

namespace PlayerInventory.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/currencies")]
    public class CurrenciesController(CurrencyService currencyService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType<List<CurrencyResponse>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken ct)
            => Ok(await currencyService.GetAllAsync(ct));

        [HttpPost]
        [Authorize(Roles = nameof(PlayerRole.Admin))]
        [ProducesResponseType<CurrencyResponse>(StatusCodes.Status201Created)]
        public async Task<IActionResult> Create(CreateCurrencyRequest request, CancellationToken ct)
        {
            var response = await currencyService.CreateAsync(request, ct);
            return StatusCode(StatusCodes.Status201Created, response);
        }
    }
}
