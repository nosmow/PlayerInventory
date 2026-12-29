using System.ComponentModel.DataAnnotations;

namespace PlayerInventory.Application.Dtos;

public record LoginRequest(
    [Required] string Username,
    [Required] string Password);