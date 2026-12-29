using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Exceptions;
using PlayerInventory.Application.Interfaces;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.Application.Services;

public class ItemService(IItemDefinitionRepository items, IUnitOfWork unitOfWork)
{
    public async Task<List<ItemResponse>> GetAllAsync(CancellationToken ct = default)
        => (await items.GetAllActiveAsync(ct)).Select(ToResponse).ToList();

    public async Task<ItemResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
        => ToResponse(await FindAsync(id, ct));

    public async Task<ItemResponse> CreateAsync(CreateItemRequest request, CancellationToken ct = default)
    {
        var code = request.Code.Trim();

        if (await items.ExistsByCodeAsync(code, ct))
            throw new ConflictException("ITEM_CODE_TAKEN", $"Item code '{code}' is already taken.");

        var item = new ItemDefinition
        {
            Code = code,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Rarity = request.Rarity,
            MaxQuantity = request.MaxQuantity,
        };
        
        items.Add(item);
        await unitOfWork.SaveChangesAsync(ct);
        
        return ToResponse(item);
    }
    
    public async Task UpdateAsync(Guid id, UpdateItemRequest request, CancellationToken ct = default)
    {
        var item = await FindAsync(id, ct);

        item.Update(request.Name.Trim(), request.Description?.Trim(), request.Rarity, request.MaxQuantity);
        await unitOfWork.SaveChangesAsync(ct);
    }
    
    public async Task DeactivateAsync(Guid id, CancellationToken ct = default)
    {
        var item = await FindAsync(id, ct);
        
        item.Deactivate();
        await unitOfWork.SaveChangesAsync(ct);
    }
    
    private async Task<ItemDefinition> FindAsync(Guid id, CancellationToken ct)
    {
        var item = await items.GetByIdAsync(id, ct);
        return item ?? throw new NotFoundException("ITEM_NOT_FOUND", $"Item '{id}' was not found.");
    }

    private static ItemResponse ToResponse(ItemDefinition item)
        => new(item.Id, item.Code, item.Name, item.Description, item.Rarity, item.MaxQuantity, item.IsActive);
}