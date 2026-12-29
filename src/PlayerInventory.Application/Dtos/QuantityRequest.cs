using System.ComponentModel.DataAnnotations;

namespace PlayerInventory.Application.Dtos;

public record QuantityRequest([Range(1, int.MaxValue)] int Quantity);