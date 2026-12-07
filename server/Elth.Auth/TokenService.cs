using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

// Used by Elth.Zone too (project reference), so both sides share one token format.
/// <summary>Issues and validates the HS256 JWT the zone server checks in the handshake.</summary>
public sealed class TokenService
{
    public const string Issuer = "elth-auth";
    public const string Audience = "elth-zone";
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(15);

    readonly SymmetricSecurityKey key;
    readonly JsonWebTokenHandler handler = new();

    public TokenService(string signingKey)
    {
        var bytes = Encoding.UTF8.GetBytes(signingKey);
        if (bytes.Length < 32) throw new ArgumentException("signing key must be at least 32 bytes");
        key = new SymmetricSecurityKey(bytes);
    }

    public (string Token, DateTime ExpiresAt) Issue(long accountId)
    {
        var expires = DateTime.UtcNow + Lifetime;
        var token = handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = Audience,
            Expires = expires,
            Claims = new Dictionary<string, object> { ["sub"] = accountId.ToString() },
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
        });
        return (token, expires);
    }

    /// <summary>Returns the account id, or null if the token is invalid or expired.</summary>
    public async Task<long?> Validate(string token)
    {
        var result = await handler.ValidateTokenAsync(token, new TokenValidationParameters
        {
            ValidIssuer = Issuer,
            ValidAudience = Audience,
            IssuerSigningKey = key,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.FromSeconds(30),
        });
        return result.IsValid && long.TryParse(result.ClaimsIdentity.FindFirst("sub")?.Value, out var id) ? id : null;
    }
}
