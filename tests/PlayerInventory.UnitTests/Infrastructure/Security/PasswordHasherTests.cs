using PlayerInventory.Infrastructure.Security;

namespace PlayerInventory.UnitTests.Infrastructure.Security;

public class PasswordHasherTests
{
    private const string Password = "Secret123!";

    private readonly PasswordHasher _hasher = new();

    [Fact]
    public void Hash_DoesNotContainPlainPassword()
        => Assert.DoesNotContain(Password, _hasher.Hash(Password));

    [Fact]
    public void Hash_SamePasswordTwice_ReturnsDifferentHashes()
        => Assert.NotEqual(_hasher.Hash(Password), _hasher.Hash(Password));

    [Fact]
    public void Verify_CorrectPassword_ReturnsTrue()
        => Assert.True(_hasher.Verify(_hasher.Hash(Password), Password));

    [Theory]
    [InlineData("Other123!")]
    [InlineData("secret123!")]
    [InlineData("")]
    public void Verify_WrongPassword_ReturnsFalse(string password)
        => Assert.False(_hasher.Verify(_hasher.Hash(Password), password));
}
