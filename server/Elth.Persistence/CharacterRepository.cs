using Npgsql;

namespace Elth.Persistence;

/// <summary>Row of the <c>character</c> table. Progression values are separate fields, never derived from each other.</summary>
public sealed record CharacterRecord(
    long Id,
    long AccountId,
    string Name,
    string RaceId,
    string ClassId,
    int CharacterLevel,
    long CharacterXp,
    int Jp,
    int UnspentSkillPoints,
    string ZoneId,
    float PosX,
    float PosY,
    float PosZ,
    long Gold,
    DateTimeOffset CreatedAt,
    int HighestLevel = 1);

/// <summary>Row of the <c>character_skill</c> table.</summary>
public sealed record CharacterSkillRecord(string SkillId, int SkillLevel);

/// <summary>A character with its skills, loaded and saved together.</summary>
public sealed record CharacterState(CharacterRecord Character, IReadOnlyList<CharacterSkillRecord> Skills);

public sealed record NewCharacter(long AccountId, string Name, string RaceId, string ClassId, string ZoneId);

/// <summary>Task 20: repository for <c>character</c> and <c>character_skill</c>.</summary>
public sealed class CharacterRepository(NpgsqlDataSource db)
{
    private const string Columns =
        "id, account_id, name, race_id, class_id, character_level, character_xp, jp, unspent_skill_points, " +
        "zone_id, pos_x, pos_y, pos_z, gold, created_at, highest_level";

    public async Task<long> CreateAsync(NewCharacter c, CancellationToken ct = default)
    {
        await using var cmd = db.CreateCommand(
            "INSERT INTO \"character\" (account_id, name, race_id, class_id, zone_id) " +
            "VALUES ($1, $2, $3, $4, $5) RETURNING id");
        cmd.Parameters.Add(new() { Value = c.AccountId });
        cmd.Parameters.Add(new() { Value = c.Name });
        cmd.Parameters.Add(new() { Value = c.RaceId });
        cmd.Parameters.Add(new() { Value = c.ClassId });
        cmd.Parameters.Add(new() { Value = c.ZoneId });
        return (long)(await cmd.ExecuteScalarAsync(ct))!;
    }

    /// <summary>The account's character in this zone (lowest id if several), without skills; null if none.</summary>
    public async Task<CharacterRecord?> FindInZoneAsync(long accountId, string zoneId, CancellationToken ct = default)
    {
        await using var cmd = db.CreateCommand(
            $"SELECT {Columns} FROM \"character\" WHERE account_id = $1 AND zone_id = $2 ORDER BY id LIMIT 1");
        cmd.Parameters.Add(new() { Value = accountId });
        cmd.Parameters.Add(new() { Value = zoneId });
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? Read(r) : null;
    }

    private static CharacterRecord Read(NpgsqlDataReader r) => new(
        r.GetInt64(0), r.GetInt64(1), r.GetString(2), r.GetString(3), r.GetString(4),
        r.GetInt32(5), r.GetInt64(6), r.GetInt32(7), r.GetInt32(8),
        r.GetString(9), r.GetFloat(10), r.GetFloat(11), r.GetFloat(12),
        r.GetInt64(13), r.GetFieldValue<DateTimeOffset>(14), r.GetInt32(15));

    public async Task<CharacterState?> GetAsync(long id, CancellationToken ct = default)
    {
        await using var conn = await db.OpenConnectionAsync(ct);

        CharacterRecord character;
        await using (var cmd = new NpgsqlCommand($"SELECT {Columns} FROM \"character\" WHERE id = $1", conn))
        {
            cmd.Parameters.Add(new() { Value = id });
            await using var r = await cmd.ExecuteReaderAsync(ct);
            if (!await r.ReadAsync(ct)) return null;
            character = Read(r);
        }

        var skills = new List<CharacterSkillRecord>();
        await using (var cmd = new NpgsqlCommand(
            "SELECT skill_id, skill_level FROM character_skill WHERE character_id = $1 ORDER BY skill_id", conn))
        {
            cmd.Parameters.Add(new() { Value = id });
            await using var r = await cmd.ExecuteReaderAsync(ct);
            while (await r.ReadAsync(ct))
                skills.Add(new CharacterSkillRecord(r.GetString(0), r.GetInt32(1)));
        }

        return new CharacterState(character, skills);
    }

    /// <summary>
    /// Saves progression, position and skill levels in one transaction: all of it or none of it.
    /// Gold is not written here: every gold change goes through the currency ledger.
    /// Skills are upserted; a character never loses a learned skill.
    /// </summary>
    public async Task SaveAsync(CharacterState state, CancellationToken ct = default)
    {
        var c = state.Character;
        await using var conn = await db.OpenConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);

        await using (var cmd = new NpgsqlCommand(
            "UPDATE \"character\" SET class_id = $2, character_level = $3, character_xp = $4, jp = $5, " +
            "unspent_skill_points = $6, zone_id = $7, pos_x = $8, pos_y = $9, pos_z = $10, highest_level = $11 WHERE id = $1", conn, tx))
        {
            cmd.Parameters.Add(new() { Value = c.Id });
            cmd.Parameters.Add(new() { Value = c.ClassId });
            cmd.Parameters.Add(new() { Value = c.CharacterLevel });
            cmd.Parameters.Add(new() { Value = c.CharacterXp });
            cmd.Parameters.Add(new() { Value = c.Jp });
            cmd.Parameters.Add(new() { Value = c.UnspentSkillPoints });
            cmd.Parameters.Add(new() { Value = c.ZoneId });
            cmd.Parameters.Add(new() { Value = c.PosX });
            cmd.Parameters.Add(new() { Value = c.PosY });
            cmd.Parameters.Add(new() { Value = c.PosZ });
            cmd.Parameters.Add(new() { Value = c.HighestLevel });
            if (await cmd.ExecuteNonQueryAsync(ct) != 1)
                throw new InvalidOperationException($"Character {c.Id} does not exist.");
        }

        foreach (var s in state.Skills)
        {
            await using var cmd = new NpgsqlCommand(
                "INSERT INTO character_skill (character_id, skill_id, skill_level) VALUES ($1, $2, $3) " +
                "ON CONFLICT (character_id, skill_id) DO UPDATE SET skill_level = EXCLUDED.skill_level", conn, tx);
            cmd.Parameters.Add(new() { Value = c.Id });
            cmd.Parameters.Add(new() { Value = s.SkillId });
            cmd.Parameters.Add(new() { Value = s.SkillLevel });
            await cmd.ExecuteNonQueryAsync(ct);
        }

        await tx.CommitAsync(ct);
    }
}
