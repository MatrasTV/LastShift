using System;
using System.Collections.Generic;
using System.Linq;
using CommonAssets.Scripts.Game;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using SPTushonka.Common.Http;
using UnityEngine;

namespace LastShift;

/// <summary>The course of a run: pick a card, fight a wave, and again.</summary>
internal static class Run
{
    private const int BossEvery = 5;
    private const int LastPlannedWave = 10;
    private const float SecondsToChoose = 45;
    private const float SecondsBeforeWave = 10;
    private const float HoldSeconds = 0.5f;
    // On 0, because 4 is for healing.
    private const int LeaveOption = 3;
    private const int RestartOption = 0;
    private const float SecondsBeforeRestart = 1;

    private static readonly List<Card> AfterDeath = new()
    {
        new("AGAIN", "7CC47C", "Restart", "A new run right here, without loading the map again.", new()),
        new("ENOUGH", "E06060", "Give up", "End the raid. Your own gear is safe.", new())
    };

    private enum Phase
    {
        Off,
        Waiting,
        Choosing,
        Breather,
        Fighting,
        Down,
        Over
    }

    private static Phase _phase;
    private static int _wave;
    private static float _until;
    private static float _held;
    private static int _heldOption = -1;
    private static List<Card> _cards = new();
    private static bool _downHandled;
    private static bool _mustRelease;
    private static (string Title, string Text)? _downScore;

    public static bool IsOn => _phase is Phase.Choosing or Phase.Breather or Phase.Fighting;

    /// <summary>From before the player is there until the raid is gone.</summary>
    public static bool OwnsRaid => _phase != Phase.Off;

    /// <summary>Empties the character's gear for this raid, but only if the server promised to throw the raid's result away.</summary>
    public static void Prepare(Profile profile, string location)
    {
        End();
        if (location == null || !location.StartsWith("factory4", StringComparison.OrdinalIgnoreCase)
            || !RequestHandler.GetJson("/lastshift/active").Contains("yes"))
        {
            return;
        }

        Menu.Used();
        Gear.Strip(profile);
        _phase = Phase.Waiting;
        LastShiftPlugin.LogSource.LogInfo("A run is about to start.");
    }

    public static void Tick()
    {
        if (_phase == Phase.Off)
        {
            return;
        }

        var game = Singleton<AbstractGame>.Instance;
        var me = Singleton<GameWorld>.Instance?.MainPlayer;
        if (_phase == Phase.Waiting)
        {
            if (me != null && game != null && game.Status == GameStatus.Started)
            {
                Begin();
            }

            return;
        }

        if (me == null || game == null)
        {
            End();
            return;
        }

        if (_phase == Phase.Over)
        {
            return;
        }

        if (_phase == Phase.Down)
        {
            TickDown(me);
            return;
        }

        if (_wave == 0)
        {
            // Some may still have been on their way when the last run ended.
            Enemies.Purge();
        }

        if (me.HealthController?.IsAlive != true)
        {
            _phase = Phase.Over;
            Camping.Reset();
            Hud.HideCards();
            var score = FinishScore(false);
            Hud.ShowTitle(score?.Title ?? Strings.Get("YOUR SHIFT IS OVER"), Strings.Format("You died in wave {0}. Your own gear is safe.\n{1}", _wave, score?.Text));
            LastShiftPlugin.LogSource.LogInfo($"Died in wave {_wave}.");
            return;
        }

        Yards.Tick(me);
        Gear.Tick(me);
        HealKeys.Tick(me);
        Body.Tick(me);
        Perks.Tick(me);
        Loot.Tick(me);
        ShowMarks(me);
        Scoring.Show();
        switch (_phase)
        {
            case Phase.Choosing:
                TickChoice();
                break;
            case Phase.Breather:
                Hud.ShowTitle(Strings.Format("WAVE {0}", _wave + 1) + (IsBossWave(_wave + 1) ? Strings.Get("  -  BOSS") : ""), Strings.Format("in {0:0}", Math.Ceiling(_until - Time.time)));
                if (Time.time >= _until)
                {
                    StartWave();
                }

                break;
            case Phase.Fighting:
                var over = Enemies.Tick();
                Perks.Killed(me, Enemies.NewDeaths);
                Loot.DropFrom(Enemies.NewDeaths, _wave);
                Scoring.Fight(me, Enemies.NewDeaths);
                Hud.ShowTitle(Strings.Format("WAVE {0}", _wave), Strings.Format("{0} left", Enemies.Left));
                if (over)
                {
                    FinishWave();
                }
                else
                {
                    // Last, because it can be what ends the run.
                    Spotter.Tick();
                    Camping.Tick(me);
                }

                break;
        }
    }

    /// <summary>The player does not really die during a run, so that there can be another one right away.</summary>
    /// <returns>Whether the player lives on.</returns>
    public static bool CatchDeath(Player player, EDamageType type)
    {
        if (OwnsRaid)
        {
            WaveCleanup.Capture(player);
        }

        if (player?.IsYourPlayer != true || (!IsOn && _phase != Phase.Down))
        {
            return false;
        }

        if (_phase != Phase.Down)
        {
            LastShiftPlugin.LogSource.LogInfo($"Down in wave {_wave}.");
            _phase = Phase.Down;
            _downHandled = false;
            Killer.Remember(player, type);
        }

        return true;
    }

    private static void Begin()
    {
        Yards.Close();
        Scoring.Start();
        Gear.Give(Cards.StartingGear());
        Heals.After(_wave);
        Choose(Cards.FirstGuns());
    }

    private static void TickDown(Player me)
    {
        Enemies.Purge();
        if (!_downHandled)
        {
            // Not at the blow itself, because the game was still in the middle of it.
            _downHandled = true;
            _downScore = FinishScore(false);
            _heldOption = -1;
            _held = 0;
            _until = Time.time + SecondsBeforeRestart;

            // Whoever goes down with a weapon key pressed has not chosen anything.
            _mustRelease = true;
            Perks.Protect();
            Camping.Reset();
            Hud.HideCards();
            Hud.ShowMarks(Array.Empty<(Vector2, string)>());
            Hud.ShowScore("");
        }

        Hud.Dim(true);
        Hud.ShowTitle(Strings.Format("YOU WENT DOWN IN WAVE {0}", _wave), _downScore == null ? "" : $"{_downScore?.Title}\n{_downScore?.Text}");
        var option = Time.time < _until ? -1 : HeldOption(AfterDeath.Count);
        Hud.ShowCards(AfterDeath, option, _held / HoldSeconds);
        Hud.ShowKiller(Killer.Text);
        if (option < 0 || _held < HoldSeconds)
        {
            return;
        }

        Hud.Dim(false);
        Hud.HideCards();
        Hud.ShowKiller("");
        if (option == RestartOption)
        {
            Restart(me);
        }
        else
        {
            LastShiftPlugin.LogSource.LogInfo("Gave up.");
            _phase = Phase.Over;
            me.ActiveHealthController.Kill(EDamageType.Bullet);
        }
    }

    private static void Restart(Player me)
    {
        LastShiftPlugin.LogSource.LogInfo("Starting over.");
        _mustRelease = true;
        _wave = 0;
        TellServer(0);
        Enemies.Reset();
        Perks.Reset();
        Perks.Unprotect();
        Loot.Clear();
        Spotter.Reset();
        Killer.Reset();
        Cards.Reset();
        Heals.Reset();
        HealKeys.Reset();
        Gear.StartOver(me);
        Begin();
    }

    /// <summary>Also counts how long it is held.</summary>
    private static int HeldOption(int count)
    {
        var option = -1;
        for (var i = 0; i < count; i++)
        {
            if (Input.GetKey(i == LeaveOption ? KeyCode.Alpha0 : KeyCode.Alpha1 + i))
            {
                option = i;
            }
        }

        // Or the key that starts a new run would also pick its first gun.
        _mustRelease &= option >= 0;
        if (_mustRelease)
        {
            option = -1;
        }

        _held = option >= 0 && option == _heldOption ? _held + Time.deltaTime : 0;
        _heldOption = option;
        return option;
    }

    private static void TellServer(int wave)
    {
        try
        {
            RequestHandler.PostJson("/lastshift/wave", $"{{\"Wave\":{wave}}}");
        }
        catch (Exception exception)
        {
            LastShiftPlugin.LogSource.LogError($"The server did not hear about wave {wave}, so the pay may be wrong. {exception.Message}");
        }
    }

    private static void ShowMarks(Player me)
    {
        var camera = Camera.main;
        var marks = new List<(Vector2, string)>();
        if (camera != null)
        {
            foreach (var (where, text) in Spotter.Marks(me).Concat(Loot.Marks()))
            {
                var place = camera.WorldToViewportPoint(where);
                if (place.z > 0)
                {
                    marks.Add((new Vector2(place.x, place.y), text));
                }
            }
        }

        Hud.ShowMarks(marks);
    }

    private static void StartWave()
    {
        _wave++;
        _phase = Phase.Fighting;
        Loot.ClearBodies();
        WaveCleanup.AfterBodies();
        Spotter.Reset();
        var wave = Wave(_wave);
        if (Perks.Has(Perk.Overtime))
        {
            wave[^1] = (wave[^1].Role, wave[^1].Count + 2);
        }

        LastShiftPlugin.LogSource.LogInfo($"Wave {_wave}: {string.Join(", ", wave)}.");
        Enemies.Send(wave);
        Perks.Heal();
        Scoring.WaveStarts(Singleton<GameWorld>.Instance.MainPlayer);
    }

    private static void FinishWave()
    {
        LastShiftPlugin.Detail($"Wave {_wave} is over.");
        Spotter.Reset();
        Camping.Reset();
        Scoring.WaveCleared(_wave);
        Loot.WaveCleared(_wave);
        TellServer(_wave);
        Perks.WaveCleared(Singleton<GameWorld>.Instance.MainPlayer);
        Gear.Restock();
        Heals.After(_wave);
        Choose(Cards.Offer(_wave));
    }

    private static void Choose(List<Card> cards)
    {
        _cards = cards;
        _phase = Phase.Choosing;
        _until = Time.time + SecondsToChoose;
        _heldOption = -1;
        _held = 0;
        foreach (var card in cards)
        {
            Gear.Load(card.Items);
        }

        LastShiftPlugin.Detail($"Offered: {string.Join(", ", cards.ConvertAll(card => card.Name))}.");
    }

    private static void TickChoice()
    {
        var mayLeave = _wave > 0 && IsBossWave(_wave);
        var title = _wave == 0 ? Strings.Get("PICK YOUR FIRST GUN") : _wave == LastPlannedWave ? Strings.Get("YOU SURVIVED THE SHIFT") : Strings.Format("WAVE {0} CLEARED", _wave);
        var hint = mayLeave ? Strings.Get("Pick a card and go on, or hold 0 to leave with double pay") : Strings.Format("Pick a card  -  {0:0}", Math.Ceiling(_until - Time.time));
        Hud.ShowTitle(title, Strings.Format("{0}  -  Heals on 4, 5, 6: {1}", hint, Heals.Text));

        // Someone who may leave can think about it for as long as they want.
        if (mayLeave)
        {
            _until = Time.time + SecondsToChoose;
        }

        var option = HeldOption(mayLeave ? LeaveOption + 1 : _cards.Count);
        Hud.ShowCards(_cards, option, _held / HoldSeconds);
        Hud.ShowPerks(Cards.Collection);
        if (_held >= HoldSeconds)
        {
            if (option == LeaveOption)
            {
                Leave();
                return;
            }

            if (option < _cards.Count)
            {
                Take(_cards[option]);
            }
        }
        else if (Time.time >= _until)
        {
            Take(_cards[UnityEngine.Random.Range(0, _cards.Count)]);
        }
    }

    private static void Take(Card card)
    {
        LastShiftPlugin.Detail($"Picked: {card.Name}.");
        Hud.HideCards();
        _phase = Phase.Breather;
        _until = Time.time + SecondsBeforeWave;
        Gear.Give(card.Items);
        card.Taken?.Invoke();
        Cards.Remember(card);
    }

    private static bool IsBossWave(int wave)
    {
        return wave % BossEvery == 0;
    }

    private static List<(string Role, int Count)> Wave(int number)
    {
        // cursedAssault is the scav of the game's own "tagged and cursed" mode, who hunts instead of patrolling. The PMCs are the other side's, who are always hostile.
        var pmc = Singleton<GameWorld>.Instance.MainPlayer.Side == EPlayerSide.Usec ? "pmcBEAR" : "pmcUSEC";
        return number switch
        {
            1 => new() { ("cursedAssault", 3) },
            2 => new() { ("cursedAssault", 5) },
            3 => new() { ("cursedAssault", 7) },
            4 => new() { (pmc, 3) },
            5 => new() { ("bossTagilla", 1), ("cursedAssault", 3) },
            6 => new() { (pmc, 6) },
            7 => new() { ("pmcBot", 5) },
            8 => new() { (pmc, 8) },
            9 => new() { ("pmcBot", 7) },
            10 => new() { ("bossKilla", 1), ("bossTagilla", 1), ("cursedAssault", 4) },
            _ when IsBossWave(number) => new() { ("bossKilla", 1), ("bossTagilla", 1), ("cursedAssault", Math.Min(number - 6, 10)) },
            _ => new() { (number % 2 == 0 ? pmc : "pmcBot", Math.Min(number - 2, 14)) }
        };
    }

    private static void Leave()
    {
        var me = Singleton<GameWorld>.Instance.MainPlayer;
        var game = Singleton<AbstractGame>.Instance.TryCast<LocalGame>();
        string exit = null;
        foreach (var point in ExfiltrationController.Instance.EligiblePoints(me.Profile))
        {
            exit = point.Settings.Name;
            break;
        }

        _phase = Phase.Over;
        Hud.HideCards();
        var score = FinishScore(true);
        Hud.ShowTitle(score?.Title ?? Strings.Get("SHIFT DONE"), Strings.Format("You survived {0} waves.\n{1}", _wave, score?.Text));
        LastShiftPlugin.LogSource.LogInfo($"Leaving after wave {_wave} through {exit}.");
        game.Stop(me.ProfileId, ExitStatus.Survived, exit, 0);
    }

    /// <summary>Shown again in the menu, where there is time to read it.</summary>
    private static (string Title, string Text)? FinishScore(bool survived)
    {
        var score = Scoring.Finish(survived);
        if (score != null)
        {
            Menu.ShowScore(score.Value.Title, score.Value.Text);
        }

        return score;
    }

    private static void End()
    {
        if (_phase != Phase.Off)
        {
            Camping.Reset();
            Hud.HideAll();
            FinishScore(false);
        }

        Yards.Open();
        _phase = Phase.Off;
        _wave = 0;
        _cards = new();
        WaveCleanup.EndRaid();
        Enemies.Reset();
        Perks.Reset();
        Gear.Reset();
        Cards.Reset();
        Loot.Reset();
        Spotter.Reset();
        Killer.Reset();
        Heals.Reset();
        HealKeys.Reset();
    }
}
