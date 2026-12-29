using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlayerInventory.Api.Controllers;
using PlayerInventory.Application.Dtos;
using PlayerInventory.Application.Services;
using PlayerInventory.UnitTests.Fakes;

namespace PlayerInventory.UnitTests.Api;

public class AuthControllerTests
{
    private readonly FakeTokenService _tokenService = new();
    private readonly AuthController _controller;

    public AuthControllerTests()
        => _controller = new AuthController(new AuthService(
            new FakePlayerRepository(), new FakePasswordHasher(), _tokenService, new FakeUnitOfWork()));

    [Fact]
    public async Task Register_ReturnsCreatedWithPlayer()
    {
        var result = await _controller.Register(
            new RegisterRequest("dainer", "Secret123!"), CancellationToken.None);

        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status201Created, objectResult.StatusCode);
        Assert.Equal("dainer", Assert.IsType<RegisterResponse>(objectResult.Value).Username);
    }

    [Fact]
    public async Task Login_AfterRegister_ReturnsOkWithToken()
    {
        await _controller.Register(new RegisterRequest("dainer", "Secret123!"), CancellationToken.None);

        var result = await _controller.Login(
            new LoginRequest("dainer", "Secret123!"), CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        Assert.Same(_tokenService.Response, okResult.Value);
    }
}
