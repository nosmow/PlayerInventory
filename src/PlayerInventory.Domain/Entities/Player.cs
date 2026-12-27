using System.ComponentModel.DataAnnotations;
using PlayerInventory.Domain.Enums;

namespace PlayerInventory.Domain.Entities;

public class Player : BaseEntity
{
    public string? Username { get; set; }
    public string? PasswordHash { get; set; }
    public PlayerRole Role { get; set; }
}