using System;
using System.Collections.Generic;
using System.Linq;
using EFT;
using EFT.InventoryLogic;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;

namespace LastShift;

/// <summary>Keeps the heals of a run on the quick keys: 4 for health, 5 for heavy bleeds, 6 for the rest.</summary>
internal static class HealKeys
{
    private const float SecondsBetween = 0.5f;

    private static readonly EBoundItem[] Keys = { EBoundItem.Item4, EBoundItem.Item5, EBoundItem.Item6 };
    private static readonly HashSet<string> Placed = new();
    private static float _next;
    private static float _quietUntil;

    public static void Reset()
    {
        Placed.Clear();
        _next = 0;
    }

    public static void Tick(Player me)
    {
        if (Time.time < _next)
        {
            return;
        }

        _next = Time.time + SecondsBetween;
        try
        {
            Update(me);
        }
        catch (Exception exception)
        {
            // The heals can still be used from the bags.
            if (Time.time >= _quietUntil)
            {
                _quietUntil = Time.time + 10;
                LastShiftPlugin.LogSource.LogError($"Could not put the heals on the keys. {exception}");
            }
        }
    }

    private static void Update(Player me)
    {
        var carried = me.Equipment.GetAllItems().ToManagedList();
        var heals = carried.Where(Heals.IsOurs).ToDictionary(item => item.Id, item => item.StringTemplateId);
        var wanted = HealOrder.Pick(heals);
        for (var i = 0; i < Keys.Length; i++)
        {
            var bound = me.InventoryController.Inventory.FastAccess.GetBoundItem(Keys[i]);
            if (wanted[i] == null || bound?.Id == wanted[i])
            {
                continue;
            }

            // Something the player put there stays, as long as they have it.
            if (bound != null && !Placed.Contains(bound.Id) && carried.Exists(item => item.Id == bound.Id))
            {
                continue;
            }

            var heal = carried.Find(item => item.Id == wanted[i]);
            var bind = BindResult.Run(me.InventoryController, heal, Keys[i], true);
            if (bind.Failed || bind.Value == null)
            {
                throw new InvalidOperationException($"The game refused {heal.StringTemplateId} on {Keys[i]}: {bind.Error}");
            }

            // Busy hands, such as during a reload. The next look tries again.
            var operation = bind.Value.Cast<IOperationResult>();
            if (!me.InventoryController.CanExecute(operation))
            {
                return;
            }

            Placed.Add(heal.Id);
            me.InventoryController.RunNetworkTransaction(operation);
            LastShiftPlugin.LogSource.LogInfo($"{heal.ShortName.Localized()} is on {Keys[i]}.");

            // One at a time, because the game may not be done with this one yet.
            _next = 0;
            return;
        }
    }
}
