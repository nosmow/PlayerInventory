using PlayerInventory.Application.Dtos;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.Application.Interfaces;

public interface ITokenService
{
    LoginResponse CreateToken(Player player);
}