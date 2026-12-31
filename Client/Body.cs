using EFT;
using UnityEngine;

namespace LastShift;

/// <summary>No hunger or thirst during a run.</summary>
internal static class Body
{
    private const float SecondsBetweenMeals = 1;

    private static float _nextMeal;

    /// <summary>Whatever drains them, a destroyed stomach too, they are full again a moment later.</summary>
    public static void Tick(Player me)
    {
        if (Time.time < _nextMeal)
        {
            return;
        }

        _nextMeal = Time.time + SecondsBetweenMeals;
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
