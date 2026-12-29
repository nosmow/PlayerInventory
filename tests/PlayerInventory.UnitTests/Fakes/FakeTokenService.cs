using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Interfaces;
using PlayerInventory.Domain.Entities;

namespace PlayerInventory.UnitTests.Fakes;

public class FakeTokenService : ITokenService
{
    public LoginResponse Response { get; } =
        new("fake-token", new DateTime(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc));

    public Player? LastPlayer { get; private set; }

    public LoginResponse CreateToken(Player player)
    {
        LastPlayer = player;
        return Response;
    }
}
