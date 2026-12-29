using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Services;

namespace PlayerInventory.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/me/inventory")]
    public class MyInventoryController(InventoryService inventoryService) : ControllerBase
    {
        // The player always comes from the token, never from the route or body.
        private Guid PlayerId => Guid.Parse(User.FindFirstValue("sub")!);

        [HttpGet]
        [ProducesResponseType<InventoryResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(CancellationToken ct)
            => Ok(await inventoryService.GetAsync(PlayerId, ct));

        [HttpPost("items/{itemId:guid}/consume")]
        [ProducesResponseType<InventoryItemResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> Consume(Guid itemId, QuantityRequest request, CancellationToken ct)
            => Ok(await inventoryService.ConsumeItemAsync(PlayerId, itemId, request.Quantity, ct));
    }
}