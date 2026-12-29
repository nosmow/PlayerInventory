using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Exceptions;
using PlayerInventory.Application.Interfaces;
using PlayerInventory.Domain.Entities;
using PlayerInventory.Domain.Enums;

namespace PlayerInventory.Application.Services;

public class AuthService(
    IPlayerRepository players,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IUnitOfWork unitOfWork)
{
    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var username = request.Username.Trim();

        if (await players.GetByUsernameAsync(username, ct) is not null)
            throw new ConflictException("AUTH_USERNAME_TAKEN", $"Username '{username}' is already taken.");

        var player = new Player
        {
            Username = username,
            PasswordHash = passwordHasher.Hash(request.Password),
            Role = PlayerRole.Player
        };
        
        players.Add(player);
        await unitOfWork.SaveChangesAsync(ct);
        
        return new RegisterResponse(player.Id, player.Username);
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var username = request.Username.Trim();

        var player = await players.GetByUsernameAsync(username, ct);

        if (player is null)
            throw new InvalidCredentialsException();
        
        var isValidPassword = passwordHasher.Verify(player.PasswordHash, request.Password);

        if (!isValidPassword)
            throw new InvalidCredentialsException();
        
        return tokenService.CreateToken(player);
    }
}