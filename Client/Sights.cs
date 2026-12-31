using System.Collections.Generic;
using EFT.InventoryLogic;
using SPTushonka.Reflection.Il2Cpp;

namespace LastShift;

/// <summary>Sights for the builds that have none at all, not even iron ones.</summary>
internal static class Sights
{
    // EOTech XPS3-0, and a SpecterDR that switches between 1x and 4x.
    private const string RedDot = "58491f3324597764bc48fa02";
    private const string Scope = "57ac965c24597706be5f975c";
    private const string M700Rail = "5cde7b43d7f00c000d36b93e";

    // The build, and what goes on it, in this order.
    private static readonly Dictionary<string, string[]> Missing = new()
    {
        // STM-9
        ["60479c3f420fac5ebc199f86"] = new[] { RedDot },
        // ADAR 2-15
        ["5c10fcb186f774533e5529ab"] = new[] { RedDot },
        // VPO-215
        ["5e0359bd86f7746b243db876"] = new[] { RedDot },
        // MDR 5.56
        ["5c98bd7386f7740cfb15654e"] = new[] { RedDot },
        // M4A1 LVOA
        ["5bbf1c5a88a45017bb03d7aa"] = new[] { RedDot },
        // M700
        ["5c0c1d6586f7743e5335d264"] = new[] { M700Rail, Scope },
        // AXMC .338
        ["62973e474bb5ab23071c2a70"] = new[] { Scope }
    };

    public static void AddTo(Item weapon, Gun gun)
    {
        if (!Missing.TryGetValue(gun.Preset, out var parts))
        {
            return;
        }

        foreach (var id in parts)
        {
            var part = Gear.Create(id);
            var slot = FreeSlot(weapon, part);
            if (slot == null)
            {
                LastShiftPlugin.LogSource.LogWarning($"No place for the sight {id} on {gun.Name}.");
                return;
            }

            slot.AddWithoutRestrictions(part);
        }

        LastShiftPlugin.LogSource.LogInfo($"Put a sight on {gun.Name}.");
    }

    private static Slot FreeSlot(Item weapon, Item part)
    {
        foreach (var item in weapon.GetAllItems().ToManagedList())
        {
            var holder = item.TryCast<CompoundItem>();
            if (holder == null)
            {
                continue;
            }

            foreach (var slot in holder.Slots)
            {
                if (slot.ContainedItem == null && slot.CheckCompatibility(part))
                {
                    return slot;
                }
            }
        }

        return null;
    }
}
