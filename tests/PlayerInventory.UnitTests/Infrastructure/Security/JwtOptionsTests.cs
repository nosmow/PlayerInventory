using PlayerInventory.Infrastructure.Security;

namespace PlayerInventory.UnitTests.Infrastructure.Security;

public class JwtOptionsTests
{
    private static JwtOptions CreateOptions() => new()
    {
        Issuer = "test-issuer",
        Audience = "test-audience",
        Key = new string('k', 32)
    };

    [Fact]
    public void ExpirationMinutes_DefaultsTo60()
        => Assert.Equal(60, new JwtOptions().ExpirationMinutes);

    [Fact]
    public void IsValid_CompleteOptions_ReturnsTrue()
        => Assert.True(CreateOptions().IsValid());

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void IsValid_BlankIssuer_ReturnsFalse(string issuer)
    {
        var options = CreateOptions();
        options.Issuer = issuer;

        Assert.False(options.IsValid());
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void IsValid_BlankAudience_ReturnsFalse(string audience)
    {
        var options = CreateOptions();
        options.Audience = audience;

        Assert.False(options.IsValid());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(31)]
    public void IsValid_KeyShorterThan32Bytes_ReturnsFalse(int length)
    {
        var options = CreateOptions();
        options.Key = new string('k', length);

        Assert.False(options.IsValid());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void IsValid_NonPositiveExpiration_ReturnsFalse(int minutes)
    {
        var options = CreateOptions();
        options.ExpirationMinutes = minutes;

        Assert.False(options.IsValid());
    }
}
