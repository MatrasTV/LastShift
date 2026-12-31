using System;
using System.Collections.Generic;

namespace LastShift;

public enum Perk
{
    // More damage in some situation.
    Berserker,
    Untouched,
    LastRounds,
    FirstStrike,
    Adrenaline,
    LowProfile,
    Rooted,
    RunAndGun,
    LuckyShot,
    Precision,
    HotStart,
    ClosingTime,
    CloseQuarters,
    Marksman,
    Snowball,

    // Staying alive.
    Regeneration,
    IronBlood,
    Guardian,
    Hardened,
    Armorer,
    Vampire,

    // Kills.
    Scavenger,
    Headhunter,
    Shockwave,
    Executioner,

    // The rest.
    SecondWind,
    GrowingMagazine,
    Explosive,
    AutoSear,
    Bandolier,
    Scrounger,
    Grenadier,
    Overtime,
    SecondLife,
    LuckyCharm,
    Reaper,
    Hunted
}

/// <param name="Health">From 0 to 1.</param>
/// <param name="Rounds">Left in the gun, before this shot.</param>
/// <param name="Nearest">Metres to the nearest enemy.</param>
/// <param name="Roll">A random number from 0 to 1.</param>
public readonly record struct Moment(float Health, int Rounds, float SinceLastShot, float SinceKill, int Streak, bool Crouched, float Speed, bool SemiAuto, float WaveAge, int EnemiesLeft, float Nearest, int WavesCleared, float Roll);

/// <summary>What the perks do to a shot. Knows nothing about the game, so that it can be tested without it.</summary>
public static class PerkRules
{
    public const float AdrenalineSeconds = 8;
    private const int MostAdrenaline = 5;

    public static float ShotFactor(IReadOnlySet<Perk> owned, Moment now)
    {
        var factor = 1f;
        void When(Perk perk, bool holds, float times)
        {
            if (holds && owned.Contains(perk))
            {
                factor *= times;
            }
        }

        When(Perk.Berserker, true, 2 - Math.Clamp(now.Health, 0, 1));
        When(Perk.Untouched, now.Health >= 0.9f, 1.4f);
        When(Perk.LastRounds, now.Rounds <= 3, 2);
        When(Perk.FirstStrike, now.SinceLastShot >= 3, 2.5f);
        When(Perk.Adrenaline, now.SinceKill <= AdrenalineSeconds, 1 + 0.15f * Math.Min(now.Streak, MostAdrenaline));
        When(Perk.LowProfile, now.Crouched, 1.35f);
        When(Perk.Rooted, now.Speed < 0.2f, 1.3f);
        When(Perk.RunAndGun, now.Speed > 1.5f, 1.45f);
        When(Perk.LuckyShot, now.Roll < 0.12f, 4);
        When(Perk.Precision, now.SemiAuto, 1.5f);
        When(Perk.HotStart, now.WaveAge < 20, 2);
        When(Perk.ClosingTime, now.EnemiesLeft <= 2, 2);
        When(Perk.CloseQuarters, now.Nearest <= 8, 1.6f);
        When(Perk.Marksman, now.Nearest >= 30, 1.7f);
        When(Perk.Snowball, true, 1 + 0.08f * now.WavesCleared);
        return factor;
    }
}
