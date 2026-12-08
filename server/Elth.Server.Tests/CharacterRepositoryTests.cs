using Elth.Persistence;
using Npgsql;

namespace Elth.Server.Tests;

/// <summary>
/// Runs only when the local Docker database is reachable
/// (docker compose -f infra/docker-compose.yml up -d); otherwise the test is skipped.
/// Override the connection with the ELTH_TEST_DB environment variable.
/// </summary>
public sealed class DbFactAttribute : FactAttribute
{
    public static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("ELTH_TEST_DB")
        ?? "Host=127.0.0.1;Port=5432;Username=elth;Password=elth_dev;Database=elth;Timeout=3";

    private static readonly Lazy<bool> Available = new(() =>
    {
        try
        {
            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            return true;
        }
        catch
        {
            return false;
        }
    });

    public DbFactAttribute()
    {
        if (!Available.Value) Skip = "Local database not running (docker compose -f infra/docker-compose.yml up -d).";
    }
}

public sealed class CharacterRepositoryTests : IAsyncLifetime
{
    private readonly NpgsqlDataSource _db = NpgsqlDataSource.Create(DbFactAttribute.ConnectionString);
    private readonly string _tag = Guid.NewGuid().ToString("N");
    private long _accountId;

    public async Task InitializeAsync()
    {
        try
        {
            await using var cmd = _db.CreateCommand(
                "INSERT INTO account (email_hash, password_hash) VALUES ($1, 'test') RETURNING id");
            cmd.Parameters.Add(new() { Value = "test_" + _tag });
            _accountId = (long)(await cmd.ExecuteScalarAsync())!;
        }
        catch (NpgsqlException)
        {
            // Database not running: every test in this class is skipped by DbFact.
        }
    }

    public async Task DisposeAsync()
    {
        if (_accountId != 0)
        {
            await using var batch = _db.CreateBatch();
            foreach (var sql in new[] { "DELETE FROM \"character\" WHERE account_id = $1", "DELETE FROM account WHERE id = $1" })
            {
                var c = new NpgsqlBatchCommand(sql);
                c.Parameters.Add(new() { Value = _accountId });
                batch.BatchCommands.Add(c);
            }
            await batch.ExecuteNonQueryAsync();
        }
        await _db.DisposeAsync();
    }

    private CharacterRepository Repo => new(_db);

    private Task<long> CreateAsync() =>
        Repo.CreateAsync(new NewCharacter(_accountId, "t_" + _tag[..20], "race_a", "trainee_a", "zone_01"));

    [DbFact]
    public async Task NewCharacterStartsAtLevelOneWithNoSkills()
    {
        var id = await CreateAsync();
        var state = await Repo.GetAsync(id);

        Assert.NotNull(state);
        Assert.Equal(1, state.Character.CharacterLevel);
        Assert.Equal(0, state.Character.Jp);
        Assert.Equal(0, state.Character.UnspentSkillPoints);
        Assert.Empty(state.Skills);
    }

    [DbFact]
    public async Task SaveThenLoadRoundTripsEveryField()
    {
        var id = await CreateAsync();
        var loaded = (await Repo.GetAsync(id))!;
        var changed = loaded.Character with
        {
            ClassId = "spec_a1", CharacterLevel = 10, CharacterXp = 12345, Jp = 10, UnspentSkillPoints = 4,
            ZoneId = "zone_02", PosX = 1.5f, PosY = -2.25f, PosZ = 3f,
        };
        await Repo.SaveAsync(new CharacterState(changed, [new("skill_b", 2), new("skill_a", 3)]));

        var again = (await Repo.GetAsync(id))!;
        Assert.Equal(changed, again.Character);
        Assert.Equal([new("skill_a", 3), new("skill_b", 2)], again.Skills);

        // Raising one skill level later keeps the other skill.
        await Repo.SaveAsync(new CharacterState(again.Character, [new("skill_a", 4)]));
        Assert.Equal([new("skill_a", 4), new("skill_b", 2)], (await Repo.GetAsync(id))!.Skills);
    }

    [DbFact]
    public async Task SaveDoesNotWriteGold()
    {
        var id = await CreateAsync();
        var loaded = (await Repo.GetAsync(id))!;
        await Repo.SaveAsync(loaded with { Character = loaded.Character with { Gold = 999 } });

        Assert.Equal(0, (await Repo.GetAsync(id))!.Character.Gold);
    }

    [DbFact]
    public async Task FailedSaveChangesNothing()
    {
        var id = await CreateAsync();
        var loaded = (await Repo.GetAsync(id))!;
        var bad = new CharacterState(
            loaded.Character with { CharacterLevel = 5 },
            [new("skill_a", 2), new("skill_b", 0)]); // skill_level 0 violates the CHECK constraint

        await Assert.ThrowsAsync<PostgresException>(() => Repo.SaveAsync(bad));

        var after = (await Repo.GetAsync(id))!;
        Assert.Equal(1, after.Character.CharacterLevel);
        Assert.Empty(after.Skills);
    }

    [DbFact]
    public async Task ZoneSpawnsTheStoredCharacterAtItsSavedPosition()
    {
        var id = await CreateAsync();
        var loaded = (await Repo.GetAsync(id))!;
        await Repo.SaveAsync(loaded with { Character = loaded.Character with { PosX = 4f, PosY = 5f, PosZ = -6f } });

        var spawn = await new Elth.Zone.DbCharacterSource(Repo, "zone_01").LoadForAccount(_accountId);
        Assert.NotNull(spawn);
        Assert.Equal((id, 4f, 5f, -6f), (spawn.CharacterId, spawn.X, spawn.Y, spawn.Z));

        // No character of this account in another zone, and no character for an unknown account.
        Assert.Null(await new Elth.Zone.DbCharacterSource(Repo, "zone_02").LoadForAccount(_accountId));
        Assert.Null(await new Elth.Zone.DbCharacterSource(Repo, "zone_01").LoadForAccount(long.MaxValue));
    }

    [DbFact]
    public async Task ZoneSavesProgressionAndSkillRanksAndLoadsThemBack()
    {
        var id = await CreateAsync();
        var source = new Elth.Zone.DbCharacterSource(Repo, "zone_01");
        await source.SaveProgress(id, new Elth.Shared.Formulas.CharacterProgress(3, 40, 7, 2),
            new Dictionary<string, int> { ["race_a_trainee_strike"] = 3 });

        var spawn = (await source.LoadForAccount(_accountId))!;
        Assert.Equal((3, 40L, 7, 2), (spawn.Level, spawn.Xp, spawn.Jp, spawn.UnspentSkillPoints));
        Assert.Equal(3, spawn.SkillLevels!["race_a_trainee_strike"]);
    }

    [DbFact]
    public async Task MissingCharacterReturnsNull() =>
        Assert.Null(await Repo.GetAsync(long.MaxValue));

    [DbFact]
    public async Task HighestLevelSurvivesALevelLostOnDeath()
    {
        var id = await CreateAsync();
        var source = new Elth.Zone.DbCharacterSource(Repo, "zone_01");
        await source.SaveProgress(id, new Elth.Shared.Formulas.CharacterProgress(4, 0, 0, 6).ApplyDeathPenalty(), new Dictionary<string, int>());

        var spawn = (await source.LoadForAccount(_accountId))!;
        Assert.Equal((3, 4), (spawn.Level, spawn.HighestLevel));
    }
}
