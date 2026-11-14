using System;

// Shared by spawning, ammunition, purchases and the rules screen.
public static class SurvivalBalance
{
    public const float PistolDamage = 25f, FennecDamage = 30f;
    public const float UpgradeStep = .10f, TargetAccuracy = .65f;
    public const int MaxPlayers = 4, MaxUpgrades = 2, WeaponCost = 300, AmmoCost = 180;
    public const int FirstUpgradeCost = 500, SecondUpgradeCost = 800;
    public const int FennecMagazine = 20, FennecStartingReserve = 20, FennecReserveCap = 80, AmmoPack = 30;
    public const int PistolStartingReserve = 36, PistolReserveCap = 120, EmergencyRounds = 6;
    public const int KillAmmo = 1, KillHealing = 4, BreakCredits = 100;
    public const float FireInterval = .20f, BossHealth = 1200f;

    // 0: normal, 1: Runner, 2: Brute, 3: boss. Special enemies replace normal spawns.
    public static int Kind(int wave, int remaining, int finalWave)
    {
        if (wave == finalWave && remaining == 1) return 3;
        if (wave >= 3 && remaining % 5 == 0) return 2;
        return wave >= 2 && remaining % 3 == 0 ? 1 : 0;
    }
    public static float Health(int kind, int players = 1)
    {
        players = Math.Max(1, Math.Min(MaxPlayers, players));
        float health = kind == 3 ? BossHealth : kind == 2 ? 240f : kind == 1 ? 75f : 100f;
        return health * (1f + (players - 1) * (kind == 3 ? .75f : .25f));
    }
    public static int Reward(int kind) => kind == 3 ? 400 : kind == 2 ? 90 : kind == 1 ? 50 : 40;
    public static float DamageMultiplier(int level) => 1f + Math.Max(0, Math.Min(MaxUpgrades, level)) * UpgradeStep;
    public static int UpgradePrice(int level) => level == 0 ? FirstUpgradeCost : SecondUpgradeCost;
    public static int PistolWaveTarget(int wave, int count, int finalWave, int players)
    {
        players = Math.Max(1, Math.Min(MaxPlayers, players));
        int hits = 0;
        for (int remaining = count; remaining > 0; remaining--)
            hits += (int)Math.Ceiling(Health(Kind(wave, remaining, finalWave), players) / PistolDamage);
        // Kill returns are part of the allowance, not extra ammunition on top of it.
        return Math.Max(12, (int)Math.Ceiling(hits / ((double)TargetAccuracy * players)) - count / players * KillAmmo);
    }
}
