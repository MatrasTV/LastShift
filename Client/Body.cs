using System;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

namespace LastShift;

/// <summary>What a run leaves out, because there is no time for it: hunger, thirst, and long operations.</summary>
internal static class Body
{
    private const float SecondsBetweenMeals = 1;

    // The game's CMS costs a limb this much of its health.
    private const float SmallestLoss = 0.25f;
    private const float LargestLoss = 0.45f;

    private static readonly EBodyPart[] Parts = { EBodyPart.LeftLeg, EBodyPart.RightLeg, EBodyPart.Stomach, EBodyPart.LeftArm, EBodyPart.RightArm };
    private static float _nextMeal;
    private static IntPtr _putAway;

    public static void Tick(Player me)
    {
        if (Time.time >= _nextMeal)
        {
            _nextMeal = Time.time + SecondsBetweenMeals;
            Feed(me);
        }

        // Someone used the kit from the bags or the health screen, so it is in the hands already.
        var hands = me.HandsController?.TryCast<Player.MedsController>();
        if (hands != null && hands.Pointer != _putAway && IsKit(hands.Item))
        {
            _putAway = hands.Pointer;
            if (Operate(me, hands.Item))
            {
                me.ActiveHealthController.CancelApplyingItem();
            }
        }
    }

    /// <returns>Whether that was an operation, and the hands have nothing left to do.</returns>
    public static bool UseKey(Player me, EBoundItem key)
    {
        var item = me.InventoryController.Inventory.FastAccess.GetBoundItem(key);
        return IsKit(item) && Operate(me, item);
    }

    private static bool IsKit(Item item)
    {
        return item?.StringTemplateId == HealOrder.Surgery;
    }

    private static bool Operate(Player me, Item item)
    {
        var kit = item.TryCast<Meds>()?.MedKitComponent;
        var health = me.ActiveHealthController;
        if (kit == null || kit.HpResource < 1)
        {
            return false;
        }

        foreach (var part in Parts)
        {
            if (health.IsBodyPartDestroyed(part))
            {
                if (!health.RestoreBodyPart(part, 1 - UnityEngine.Random.Range(SmallestLoss, LargestLoss)))
                {
                    return false;
                }

                kit.HpResource -= 1;
                item.RaiseRefreshEvent();
                LastShiftPlugin.Detail($"Operated on {part}, {kit.HpResource:0} left.");
                if (kit.HpResource < 1)
                {
                    Gear.Discard(item);
                }

                return true;
            }
        }

        return false;
    }

    /// <summary>Whatever drains them, a destroyed stomach too, they are full again a moment later.</summary>
    private static void Feed(Player me)
    {
        var health = me.ActiveHealthController;
        var energy = health.Energy;
        if (energy.Current < energy.Maximum)
        {
            health.ChangeEnergy(energy.Maximum - energy.Current);
        }

        var water = health.Hydration;
        if (water.Current < water.Maximum)
        {
            health.ChangeHydration(water.Maximum - water.Current);
        }
    }
}
