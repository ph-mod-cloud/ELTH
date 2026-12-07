using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using Elth.Persistence;
using Npgsql;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var tokens = new TokenService(builder.Configuration["Auth:SigningKey"]
    ?? throw new InvalidOperationException("Auth:SigningKey is not configured"));
builder.Services.AddSingleton(tokens);
// PostgreSQL accounts when ConnectionStrings:Elth is set; otherwise in-memory accounts, lost on restart.
if (builder.Configuration.GetConnectionString("Elth") is { Length: > 0 } elthDb)
{
    builder.Services.AddSingleton(NpgsqlDataSource.Create(elthDb));
    builder.Services.AddSingleton<AccountRepository>();
    builder.Services.AddSingleton<IAccountStore, PostgresAccountStore>();
}
else
{
    builder.Services.AddSingleton<IAccountStore, InMemoryAccountStore>();
}
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("auth", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();
app.UseRateLimiter();

app.MapPost("/register", async (Credentials c, IAccountStore store) =>
{
    if (c.Validate() is { } why) return Results.BadRequest(new { error = why });
    return await store.TryCreate(Passwords.EmailHash(c.Email), Passwords.Hash(c.Password))
        ? Results.Created()
        : Results.Conflict(new { error = "account already exists" });
}).RequireRateLimiting("auth");

app.MapPost("/login", async (Credentials c, IAccountStore store, TokenService t) =>
{
    var account = await store.Find(Passwords.EmailHash(c.Email ?? ""));
    // Same answer for unknown email and wrong password, so logins cannot probe which emails exist.
    if (account is null || c.Password is null || !Passwords.Verify(c.Password, account.Value.PasswordHash))
        return Results.Unauthorized();
    var (token, expires) = t.Issue(account.Value.Id);
    return Results.Ok(new { token, expiresAt = expires });
}).RequireRateLimiting("auth");

app.Run();

public partial class Program;

public sealed record Credentials(string? Email, string? Password)
{
    public string? Validate() =>
        string.IsNullOrWhiteSpace(Email) || !Email.Contains('@') || Email.Length > 254 ? "invalid email"
        : Password is null || Password.Length < 10 ? "password must be at least 10 characters"
        : Password.Length > 128 ? "password must be at most 128 characters"
        : null;
}

public interface IAccountStore
{
    Task<bool> TryCreate(string emailHash, string passwordHash);
    Task<(long Id, string PasswordHash)?> Find(string emailHash);
}

public sealed class InMemoryAccountStore : IAccountStore
{
    readonly ConcurrentDictionary<string, (long Id, string PasswordHash)> accounts = new();
    long nextId;

    public Task<bool> TryCreate(string emailHash, string passwordHash) =>
        Task.FromResult(accounts.TryAdd(emailHash, (Interlocked.Increment(ref nextId), passwordHash)));

    public Task<(long Id, string PasswordHash)?> Find(string emailHash) =>
        Task.FromResult(accounts.TryGetValue(emailHash, out var a) ? a : ((long, string)?)null);
}

public sealed class PostgresAccountStore(AccountRepository accounts) : IAccountStore
{
    public Task<bool> TryCreate(string emailHash, string passwordHash) => accounts.TryCreateAsync(emailHash, passwordHash);
    public Task<(long Id, string PasswordHash)?> Find(string emailHash) => accounts.FindAsync(emailHash);
}

public static class Passwords
{
    const int Iterations = 600_000; // OWASP PBKDF2-SHA256 recommendation

    public static string EmailHash(string email) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(email.Trim().ToLowerInvariant())));

    /// <summary>Format: pbkdf2-sha256$iterations$saltB64$hashB64.</summary>
    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2-sha256${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string password, string stored)
    {
        var parts = stored.Split('$');
        if (parts is not ["pbkdf2-sha256", var iter, var salt, var hash]) return false;
        var expected = Convert.FromBase64String(hash);
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromBase64String(salt), int.Parse(iter),
            HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}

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
