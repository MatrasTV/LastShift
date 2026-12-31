using System.Collections.Generic;
using System.Linq;

namespace LastShift;

public enum Cause
{
    Shot,
    Blast,
    Melee,
    Bleeding,
    Camping,
    Fall,
    Unknown
}

/// <summary>What the end screen says about the killer. Knows nothing about the game, so that it can be tested without it.</summary>
public static class KillerText
{
    /// <param name="who">Nobody if the game does not know.</param>
    /// <param name="health">What the killer has left, from 0 to 1, or less than 0 if that is not known.</param>
    public static string Describe(Cause cause, string who, bool self, string gun, string ammo, string part, float metres, float health)
    {
        if (cause == Cause.Camping)
        {
            return Text("CAMPING", "You stayed around the same spot for too long");
        }

        if (cause == Cause.Fall)
        {
            return Text("A FALL");
        }

        if (self)
        {
            return Text("YOURSELF", cause == Cause.Blast ? "Your own explosion" : cause == Cause.Bleeding ? "You bled out" : "");
        }

        if (string.IsNullOrEmpty(who))
        {
            return Text(cause switch { Cause.Bleeding => "BLOOD LOSS", Cause.Blast => "AN EXPLOSION", _ => "SOMETHING UNKNOWN" });
        }

        var how = cause switch
        {
            Cause.Blast => "Explosion",
            Cause.Bleeding => "You bled out after their hit",
            _ => string.Join(", ", new[] { gun, cause == Cause.Shot ? ammo : null }.Where(name => !string.IsNullOrEmpty(name)))
        };
        var hit = cause is Cause.Shot or Cause.Melee && !string.IsNullOrEmpty(part) ? $"Hit in the {part}" : "";
        return Text(who, Row(how), Row(hit, $"{metres:0} m away", health < 0 ? "" : health == 0 ? "died too" : $"had {health * 100:0}% health left"));
    }

    private static string Row(params string[] parts)
    {
        return string.Join("  -  ", parts.Where(part => part.Length > 0));
    }

    private static string Text(string title, params string[] rows)
    {
        var lines = new List<string> { "<size=17>KILLED BY</size>", $"<size=30><color=#FF5050><b>{title}</b></color></size>" };
        lines.AddRange(rows.Where(row => row.Length > 0));
        return string.Join("\n", lines);
    }
}
