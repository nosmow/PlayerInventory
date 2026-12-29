using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Services;
using PlayerInventory.Domain.Enums;

namespace PlayerInventory.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/items")]
    public class ItemsController(ItemService itemService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType<List<ItemResponse>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken ct)
            => Ok(await itemService.GetAllAsync(ct));

        [HttpGet("{id:guid}")]
        [ProducesResponseType<ItemResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
            => Ok(await itemService.GetByIdAsync(id, ct));

        [HttpPost]
        [Authorize(Roles = nameof(PlayerRole.Admin))]
        [ProducesResponseType<ItemResponse>(StatusCodes.Status201Created)]
        public async Task<IActionResult> Create(CreateItemRequest request, CancellationToken ct)
        {
            var response = await itemService.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = nameof(PlayerRole.Admin))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Update(Guid id, UpdateItemRequest request, CancellationToken ct)
        {
            await itemService.UpdateAsync(id, request, ct);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = nameof(PlayerRole.Admin))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
        {
            await itemService.DeactivateAsync(id, ct);
            return NoContent();
        }
    }
}