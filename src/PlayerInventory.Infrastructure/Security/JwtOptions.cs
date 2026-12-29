using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace PlayerInventory.Infrastructure.Security;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 60;
    
    //HS256 requires a key of at least 32 bytes.
    public bool IsValid()
        => !string.IsNullOrWhiteSpace(Issuer) 
           && !string.IsNullOrWhiteSpace(Audience)
           && Encoding.UTF8.GetByteCount(Key) >= 32
           && ExpirationMinutes > 0;
    
    public SymmetricSecurityKey GetSigningKey()
        => new(Encoding.UTF8.GetBytes(Key));
}