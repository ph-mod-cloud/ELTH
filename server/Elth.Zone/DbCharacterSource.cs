using Elth.Persistence;

namespace Elth.Zone;

/// <summary>
/// Task 22: spawns the account's character stored in PostgreSQL for this zone, at its saved position.
/// shortcut: picks the account's lowest-id character in the zone until character select exists;
/// HP is a placeholder 100/100 until combat stats are derived from race/class data.
/// </summary>
public sealed class DbCharacterSource(CharacterRepository characters, string zoneId) : ICharacterSource
{
    public const int PlaceholderMaxHp = 100;

    public async Task<SpawnInfo?> LoadForAccount(long accountId) =>
        await characters.FindInZoneAsync(accountId, zoneId) is { } c
            ? new SpawnInfo(c.Id, c.PosX, c.PosY, c.PosZ, PlaceholderMaxHp, PlaceholderMaxHp)
            : null;
}
