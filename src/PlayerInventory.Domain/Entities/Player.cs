using PlayerInventory.Domain.Enums;

namespace PlayerInventory.Domain.Entities;

public class Player : BaseEntity
{
    public required string Username { get; set; }
    public required string PasswordHash { get; set; }
    public PlayerRole Role { get; set; }
}