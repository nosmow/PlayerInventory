using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Services;
using PlayerInventory.Domain.Enums;

namespace PlayerInventory.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = nameof(PlayerRole.Admin))]
    [Route("api/v1/players/{playerId:guid}")]
    public class PlayerInventoriesController(InventoryService inventoryService) : ControllerBase
    {
        [HttpGet("inventory")]
        [ProducesResponseType<InventoryResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(Guid playerId, CancellationToken ct)
            => Ok(await inventoryService.GetAsync(playerId, ct));

        [HttpPost("inventory/items/{itemId:guid}/grant")]
        [ProducesResponseType<InventoryItemResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> Grant(Guid playerId, Guid itemId, QuantityRequest request,
            CancellationToken ct)
            => Ok(await inventoryService.GrantItemAsync(playerId, itemId, request.Quantity, ct));
        
        [HttpPost("currencies/{currencyId:guid}/credit")]
        [ProducesResponseType<CurrencyBalanceResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> Credit(Guid playerId, Guid currencyId, AmountRequest request, CancellationToken ct)
            => Ok(await inventoryService.CreditAsync(playerId, currencyId, request.Amount, ct));

        [HttpPost("currencies/{currencyId:guid}/debit")]
        [ProducesResponseType<CurrencyBalanceResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> Debit(Guid playerId, Guid currencyId, AmountRequest request,
            CancellationToken ct)
            => Ok(await inventoryService.DebitAsync(playerId, currencyId, request.Amount, ct));
    }
}
