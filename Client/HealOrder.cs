using System.Collections.Generic;
using System.Linq;

namespace LastShift;

/// <summary>Which heal belongs on which key. Knows nothing about the game, so that it can be tested without it.</summary>
public static class HealOrder
{
    public const string Ai2 = "5755356824597772cb798962";
    public const string CarKit = "590c661e86f7741e566b646a";
    public const string Ifak = "590c678286f77426c9660122";
    public const string Afak = "60098ad7c2240c0fe85c570a";
    public const string Grizzly = "590c657e86f77412b013051d";
    public const string Bandage = "544fb25a4bdc2dfb738b4567";
    public const string Splint = "5af0454c86f7746bf20992e8";
    public const string Surgery = "5d02778e86f774203e7dedbe";
    public const string Propital = "5c0e530286f7747fa1419862";

    // Both stop heavy bleeds: the first once, the second three times.
    public const string Tourniquet = "60098af40accd37ef2175f27";
    public const string Calok = "5e8488fa988a8701445df1e4";

    // The best one first, for each key.
    private static readonly string[][] Choices =
    {
        new[] { Grizzly, Afak, Ifak, CarKit, Ai2 },
        new[] { Calok, Tourniquet, Bandage },
        new[] { Surgery, Splint, Bandage, Propital, Tourniquet, Calok }
    };

    /// <param name="heals">What the player has: the item's id, and what it is.</param>
    /// <returns>The id of the item for each key, or nothing.</returns>
    public static string[] Pick(IReadOnlyDictionary<string, string> heals)
    {
        var picked = new string[Choices.Length];
        for (var i = 0; i < Choices.Length; i++)
        {
            // Always the same one of several, or the keys would keep changing.
            picked[i] = Choices[i]
                .SelectMany(kind => heals.Where(heal => heal.Value == kind).Select(heal => heal.Key).OrderBy(id => id, System.StringComparer.Ordinal))
                .FirstOrDefault(id => !picked.Contains(id));
        }

        return picked;
    }
}
