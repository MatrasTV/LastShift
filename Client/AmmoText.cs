namespace LastShift;

/// <summary>How a card tells about ammo. Knows nothing about the game, so that it can be tested without it.</summary>
public static class AmmoText
{
    private const int PenetrationPerClass = 10;
    private const int BestClass = 6;

    public static string Describe(string name, int damage, int penetration, int pellets)
    {
        var armor = System.Math.Min(penetration / PenetrationPerClass, BestClass);
        return $"<color=#E0C060>{name}</color>\n<b>{(pellets > 1 ? $"{pellets} x " : "")}{damage}</b> damage, <b>{penetration}</b> penetration\n"
            + (armor > 0 ? $"Good up to armor class {armor}" : "Weak against armor");
    }
}
