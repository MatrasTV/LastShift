using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

namespace LastShift;

/// <summary>Finds out who or what brought the player down.</summary>
internal static class Killer
{
    private static readonly Dictionary<string, (Item Gun, Item Ammo)> LastShots = new();

    /// <summary>For the end screen.</summary>
    public static string Text { get; private set; } = "";

    public static void Reset()
    {
        LastShots.Clear();
        Text = "";
    }

    public static void Fired(Player shooter, Item gun, Item ammo)
    {
        LastShots[shooter.ProfileId] = (gun, ammo);
    }

    /// <summary>Right at the blow, while the killer is still there.</summary>
    public static void Remember(Player me, EDamageType type)
    {
        try
        {
            var cause = CauseOf(type);
            var killer = me.LastAggressor?.TryCast<Player>();
            if (killer == null)
            {
                Text = KillerText.Describe(cause, null, false, null, null, null, 0, -1);
            }
            else
            {
                var (gun, ammo) = LastShots.GetValueOrDefault(killer.ProfileId);
                if (cause == Cause.Melee || gun == null)
                {
                    gun = killer.HandsController?.Item;
                    ammo = null;
                }

                var health = killer.HealthController?.GetBodyPartHealth(EBodyPart.Common);
                var left = killer.HealthController?.IsAlive == true && health != null ? Mathf.Max(0.01f, health.Value.Current / health.Value.Maximum) : 0;
                Text = KillerText.Describe(cause, NameOf(killer), killer.IsYourPlayer, NameOf(gun), NameOf(ammo), PartName(me.LastBodyPart), Vector3.Distance(killer.Position, me.Position), left);
            }

            LastShiftPlugin.Detail($"Killed: {type}. {System.Text.RegularExpressions.Regex.Replace(Text, "<[^>]+>", "").Replace("\n", " | ")}");
        }
        catch (Exception exception)
        {
            Text = "";
            LastShiftPlugin.LogSource.LogWarning($"Could not tell who the killer was. {exception}");
        }
    }

    private static Cause CauseOf(EDamageType type)
    {
        return type switch
        {
            // Hunger and thirst do this too, but not during a run.
            EDamageType.Existence => Cause.Camping,
            EDamageType.Fall => Cause.Fall,
            EDamageType.Melee => Cause.Melee,
            EDamageType.LightBleeding or EDamageType.HeavyBleeding => Cause.Bleeding,
            EDamageType.Explosion or EDamageType.GrenadeFragment or EDamageType.Landmine or EDamageType.Artillery or EDamageType.HotGases or EDamageType.ThermobaricExplosion => Cause.Blast,
            EDamageType.Bullet or EDamageType.Sniper or EDamageType.Blunt or EDamageType.MachineGunner => Cause.Shot,
            _ => Cause.Unknown
        };
    }

    private static string NameOf(Player player)
    {
        var role = player.Profile.Info.Settings.Role;
        var name = player.Profile.Nickname;
        return role switch
        {
            WildSpawnType.bossTagilla => "Tagilla",
            WildSpawnType.bossKilla => "Killa",
            WildSpawnType.pmcBEAR => $"{name} (BEAR)",
            WildSpawnType.pmcUSEC => $"{name} (USEC)",
            WildSpawnType.pmcBot => $"{name} (Raider)",
            _ => $"{name} (Scav)"
        };
    }

    private static string NameOf(Item item)
    {
        return item?.ShortName.Localized();
    }

    private static string PartName(EBodyPart part)
    {
        return part switch
        {
            EBodyPart.Head => "head",
            EBodyPart.Chest => "chest",
            EBodyPart.Stomach => "stomach",
            EBodyPart.LeftArm => "left arm",
            EBodyPart.RightArm => "right arm",
            EBodyPart.LeftLeg => "left leg",
            EBodyPart.RightLeg => "right leg",
            _ => ""
        };
    }
}
