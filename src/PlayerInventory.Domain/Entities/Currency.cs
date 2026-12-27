namespace PlayerInventory.Domain.Entities;

public class Currency : BaseEntity
{
    public required string Code { get; set; }
    public required string Name { get; set; }
}