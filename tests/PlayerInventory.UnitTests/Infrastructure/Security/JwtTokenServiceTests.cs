using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PlayerInventory.Domain.Entities;
using PlayerInventory.Domain.Enums;
using PlayerInventory.Infrastructure.Security;

namespace PlayerInventory.UnitTests.Infrastructure.Security;

public class JwtTokenServiceTests
{
    private readonly JwtOptions _options = new()
    {
        Issuer = "test-issuer",
        Audience = "test-audience",
        Key = new string('k', 32)
    };

    private static Player CreatePlayer(PlayerRole role = PlayerRole.Player) => new()
    {
        Id = Guid.NewGuid(),
        Username = "dainer",
        PasswordHash = "hash",
        Role = role
    };

    private string CreateAccessToken(Player player)
        => new JwtTokenService(Options.Create(_options)).CreateToken(player).AccessToken;

    private static void Validate(string token, JwtOptions options)
        => new JwtSecurityTokenHandler().ValidateToken(token, new TokenValidationParameters
        {
            ValidIssuer = options.Issuer,
            ValidAudience = options.Audience,
            IssuerSigningKey = options.GetSigningKey(),
            ClockSkew = TimeSpan.Zero
        }, out _);

    [Theory]
    [InlineData(PlayerRole.Player, "Player")]
    [InlineData(PlayerRole.Admin, "Admin")]
    public void CreateToken_IncludesSubAndRoleClaims(PlayerRole role, string expectedRole)
    {
        var player = CreatePlayer(role);

        var token = new JwtSecurityTokenHandler().ReadJwtToken(CreateAccessToken(player));

        Assert.Equal(player.Id.ToString(), Assert.Single(token.Claims, x => x.Type == "sub").Value);
        Assert.Equal(expectedRole, Assert.Single(token.Claims, x => x.Type == "role").Value);
    }

    [Fact]
    public void CreateToken_DefaultOptions_ExpiresIn60Minutes()
    {
        var before = DateTime.UtcNow;
        var response = new JwtTokenService(Options.Create(_options)).CreateToken(CreatePlayer());
        var after = DateTime.UtcNow;

        Assert.InRange(response.ExpiresAt, before.AddMinutes(60), after.AddMinutes(60));

        // The "exp" claim only has whole seconds.
        var token = new JwtSecurityTokenHandler().ReadJwtToken(response.AccessToken);
        Assert.Equal(response.ExpiresAt, token.ValidTo, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void CreateToken_SameOptions_PassesValidation()
        => Validate(CreateAccessToken(CreatePlayer()), _options);

    [Fact]
    public void CreateToken_OtherKey_FailsSignatureValidation()
    {
        var other = new JwtOptions
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            Key = new string('x', 32)
        };

        Assert.ThrowsAny<SecurityTokenInvalidSignatureException>(
            () => Validate(CreateAccessToken(CreatePlayer()), other));
    }
}
