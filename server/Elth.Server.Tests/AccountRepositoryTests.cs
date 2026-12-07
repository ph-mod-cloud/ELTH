using System.Net;
using System.Net.Http.Json;
using Elth.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Npgsql;

namespace Elth.Server.Tests;

/// <summary>Account storage against the local Docker database; skipped when it is not running.</summary>
public sealed class AccountRepositoryTests(WebApplicationFactory<TokenService> factory)
    : IClassFixture<WebApplicationFactory<TokenService>>, IAsyncLifetime
{
    private readonly NpgsqlDataSource _db = NpgsqlDataSource.Create(DbFactAttribute.ConnectionString);
    private readonly string _tag = Guid.NewGuid().ToString("N");

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        try
        {
            await using var cmd = _db.CreateCommand("DELETE FROM account WHERE email_hash LIKE $1 || '%'");
            cmd.Parameters.Add(new() { Value = "test_" + _tag });
            await cmd.ExecuteNonQueryAsync();
        }
        catch (NpgsqlException)
        {
            // Database not running: nothing to clean up.
        }
        await _db.DisposeAsync();
    }

    [DbFact]
    public async Task CreateFindAndRejectDuplicate()
    {
        var repo = new AccountRepository(_db);
        var email = "test_" + _tag;

        Assert.True(await repo.TryCreateAsync(email, "hash-1"));
        Assert.False(await repo.TryCreateAsync(email, "hash-2"));

        var found = await repo.FindAsync(email);
        Assert.NotNull(found);
        Assert.Equal("hash-1", found.Value.PasswordHash);
        Assert.Null(await repo.FindAsync("test_" + _tag + "_missing"));
    }

    [DbFact]
    public async Task SuspendedAccountIsNotFound()
    {
        var repo = new AccountRepository(_db);
        var email = "test_" + _tag + "_s";
        Assert.True(await repo.TryCreateAsync(email, "hash"));

        await using var cmd = _db.CreateCommand("UPDATE account SET status = 'suspended' WHERE email_hash = $1");
        cmd.Parameters.Add(new() { Value = email });
        await cmd.ExecuteNonQueryAsync();

        Assert.Null(await repo.FindAsync(email));
    }

    [DbFact]
    public async Task AuthServiceUsesPostgresWhenConnectionStringIsSet()
    {
        var http = factory.WithWebHostBuilder(b => b
            .UseSetting("Auth:SigningKey", "test-signing-key-at-least-32-bytes-long!!")
            .UseSetting("ConnectionStrings:Elth", DbFactAttribute.ConnectionString)).CreateClient();
        var email = $"pg_{_tag}@example.test";
        var creds = new { email, password = "correct horse battery" };

        Assert.Equal(HttpStatusCode.Created, (await http.PostAsJsonAsync("/register", creds)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await http.PostAsJsonAsync("/login", creds)).StatusCode);

        // The account is in the database, not in memory.
        var stored = await new AccountRepository(_db).FindAsync(Passwords.EmailHash(email));
        Assert.NotNull(stored);
        Assert.StartsWith("pbkdf2-sha256$", stored.Value.PasswordHash);

        await using var cmd = _db.CreateCommand("DELETE FROM account WHERE id = $1");
        cmd.Parameters.Add(new() { Value = stored.Value.Id });
        await cmd.ExecuteNonQueryAsync();
    }
}
