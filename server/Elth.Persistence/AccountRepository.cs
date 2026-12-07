using Npgsql;

namespace Elth.Persistence;

/// <summary>Task 20: PostgreSQL storage for <c>account</c> (email hash + PBKDF2 password hash), used by Elth.Auth.</summary>
public sealed class AccountRepository(NpgsqlDataSource db)
{
    /// <summary>Returns false if an account with this email hash already exists.</summary>
    public async Task<bool> TryCreateAsync(string emailHash, string passwordHash, CancellationToken ct = default)
    {
        await using var cmd = db.CreateCommand(
            "INSERT INTO account (email_hash, password_hash) VALUES ($1, $2) ON CONFLICT (email_hash) DO NOTHING");
        cmd.Parameters.Add(new() { Value = emailHash });
        cmd.Parameters.Add(new() { Value = passwordHash });
        return await cmd.ExecuteNonQueryAsync(ct) == 1;
    }

    /// <summary>Finds an active account; suspended, banned or deleted accounts are not returned.</summary>
    public async Task<(long Id, string PasswordHash)?> FindAsync(string emailHash, CancellationToken ct = default)
    {
        await using var cmd = db.CreateCommand(
            "SELECT id, password_hash FROM account WHERE email_hash = $1 AND status = 'active'");
        cmd.Parameters.Add(new() { Value = emailHash });
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? (r.GetInt64(0), r.GetString(1)) : null;
    }
}
