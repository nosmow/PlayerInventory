using System.ComponentModel.DataAnnotations;

namespace PlayerInventory.Application.Dtos;

public record CreateCurrencyRequest(
    [Required, StringLength(50)] string Code,
    [Required, StringLength(100)] string Name);