using Elth.Persistence;
using Elth.Shared.Formulas;

namespace Elth.Zone;

/// <summary>
/// Task 22: spawns the account's character stored in PostgreSQL for this zone, at its saved position.
/// shortcut: picks the account's lowest-id character in the zone until character select exists;
/// HP is a placeholder 100/100 until combat stats are derived from race/class data.
/// </summary>
public sealed class DbCharacterSource(CharacterRepository characters, string zoneId) : ICharacterSource
{
    public const int PlaceholderMaxHp = 100;

    public async Task<SpawnInfo?> LoadForAccount(long accountId)
    {
        if (await characters.FindInZoneAsync(accountId, zoneId) is not { } found) return null;
        if (await characters.GetAsync(found.Id) is not { } state) return null;
        var c = state.Character;
        return new SpawnInfo(c.Id, c.PosX, c.PosY, c.PosZ, PlaceholderMaxHp, PlaceholderMaxHp, c.CharacterLevel, c.RaceId,
            c.CharacterXp, c.Jp, c.UnspentSkillPoints, state.Skills.ToDictionary(k => k.SkillId, k => k.SkillLevel), c.HighestLevel);
    }

    /// <summary>Task 28: writes progression and skill ranks; position and class are kept as stored.</summary>
    public async Task SaveProgress(long characterId, CharacterProgress progress, IReadOnlyDictionary<string, int> skillLevels)
    {
        var state = await characters.GetAsync(characterId) ?? throw new InvalidOperationException($"character {characterId} not found");
        var c = state.Character with
        {
            CharacterLevel = progress.Level, CharacterXp = progress.Xp, Jp = progress.Jp, UnspentSkillPoints = progress.UnspentSkillPoints,
            HighestLevel = Math.Max(progress.HighestLevel, progress.Level),
        };
        await characters.SaveAsync(new CharacterState(c, [.. skillLevels.Select(k => new CharacterSkillRecord(k.Key, k.Value))]));
    }
}
