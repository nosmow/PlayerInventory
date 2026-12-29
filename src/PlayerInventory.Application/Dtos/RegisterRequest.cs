using System.ComponentModel.DataAnnotations;

namespace PlayerInventory.Application.Dtos;

public record RegisterRequest(
    [Required, StringLength(50, MinimumLength = 3)] string Username,
    [Required, StringLength(128, MinimumLength = 8)] string Password);