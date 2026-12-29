using System.ComponentModel.DataAnnotations;

namespace PlayerInventory.Application.Dtos;

public record AmountRequest([Range(1, int.MaxValue)] int Amount);