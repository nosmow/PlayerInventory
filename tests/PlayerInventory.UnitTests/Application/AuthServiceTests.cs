using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Exceptions;
using PlayerInventory.Application.Services;
using PlayerInventory.Domain.Entities;
using PlayerInventory.Domain.Enums;
using PlayerInventory.UnitTests.Fakes;

namespace PlayerInventory.UnitTests.Application;

public class AuthServiceTests
{
    private const string Username = "dainer";
    private const string Password = "Secret123!";

    private readonly FakePlayerRepository _players = new();
    private readonly FakePasswordHasher _passwordHasher = new();
    private readonly FakeTokenService _tokenService = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly AuthService _service;

    public AuthServiceTests()
        => _service = new AuthService(_players, _passwordHasher, _tokenService, _unitOfWork);

    private Player AddExistingPlayer()
    {
        var player = new Player { Username = Username, PasswordHash = _passwordHasher.Hash(Password) };
        _players.Add(player);
        return player;
    }

    [Fact]
    public async Task Register_NewUsername_SavesPlayerAndReturnsResponse()
    {
        var response = await _service.RegisterAsync(new RegisterRequest(Username, Password));

        var player = Assert.Single(_players.Players);
        Assert.Equal(new RegisterResponse(player.Id, Username), response);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Register_AlwaysCreatesPlayerRole()
    {
        await _service.RegisterAsync(new RegisterRequest("admin", Password));

        Assert.Equal(PlayerRole.Player, Assert.Single(_players.Players).Role);
    }

    [Fact]
    public async Task Register_StoresHashInsteadOfPlainPassword()
    {
        await _service.RegisterAsync(new RegisterRequest(Username, Password));

        Assert.Equal(_passwordHasher.Hash(Password), Assert.Single(_players.Players).PasswordHash);
    }

    [Fact]
    public async Task Register_UsernameWithSpaces_IsTrimmed()
    {
        var response = await _service.RegisterAsync(new RegisterRequest($"  {Username} ", Password));

        Assert.Equal(Username, response.Username);
        Assert.Equal(Username, Assert.Single(_players.Players).Username);
    }

    [Theory]
    [InlineData(Username)]
    [InlineData($"  {Username} ")]
    public async Task Register_TakenUsername_ThrowsAndDoesNotSave(string username)
    {
        AddExistingPlayer();

        var ex = await Assert.ThrowsAsync<ConflictException>(
            () => _service.RegisterAsync(new RegisterRequest(username, Password)));

        Assert.Equal("AUTH_USERNAME_TAKEN", ex.Code);
        Assert.Single(_players.Players);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Register_ConflictWhileSaving_Propagates()
    {
        // Two simultaneous requests can both pass the username check.
        var conflict = new ConflictException("DUPLICATE_KEY", "Duplicate.");
        _unitOfWork.ExceptionToThrow = conflict;

        var ex = await Assert.ThrowsAsync<ConflictException>(
            () => _service.RegisterAsync(new RegisterRequest(Username, Password)));

        Assert.Same(conflict, ex);
    }

    [Theory]
    [InlineData(Username)]
    [InlineData($"  {Username} ")]
    public async Task Login_ValidCredentials_ReturnsTokenForPlayer(string username)
    {
        var player = AddExistingPlayer();

        var response = await _service.LoginAsync(new LoginRequest(username, Password));

        Assert.Same(_tokenService.Response, response);
        Assert.Same(player, _tokenService.LastPlayer);
    }

    [Theory]
    [InlineData("unknown", Password)]
    [InlineData(Username, "WrongPassword")]
    [InlineData(Username, $" {Password} ")]
    public async Task Login_InvalidCredentials_ThrowsSameErrorAndCreatesNoToken(string username, string password)
    {
        AddExistingPlayer();

        var ex = await Assert.ThrowsAsync<InvalidCredentialsException>(
            () => _service.LoginAsync(new LoginRequest(username, password)));

        // Same code and message in every case, so it does not reveal which usernames exist.
        Assert.Equal("AUTH_INVALID_CREDENTIALS", ex.Code);
        Assert.Equal("Invalid username or password.", ex.Message);
        Assert.Null(_tokenService.LastPlayer);
    }
}
