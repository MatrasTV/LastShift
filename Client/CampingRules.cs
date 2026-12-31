using System;

namespace LastShift;

/// <summary>How long someone has stayed around one spot, and what that costs. Moving about inside the circle does not help, only leaving it.</summary>
public sealed class CampingRules
{
    /// <summary>In meters. Wider than strafing around a corner or behind a crate.</summary>
    public const float Radius = 7;

    /// <summary>A floor up or down is a different spot too.</summary>
    public const float Height = 2.5f;

    public const float SecondsUntilWarning = 25;
    public const float SecondsUntilDebuff = 35;
    public const float SecondsPerStack = 5;
    public const int MostStacks = 10;
    public const float DamagePerStack = 2;

    private (float X, float Y, float Z)? _spot;
    private float _seconds;

    public bool Warns => _seconds >= SecondsUntilWarning;

    public int SecondsLeft => (int)MathF.Ceiling(MathF.Max(0, SecondsUntilDebuff - _seconds));

    public int Stacks => _seconds < SecondsUntilDebuff ? 0 : Math.Min(MostStacks, 1 + (int)((_seconds - SecondsUntilDebuff) / SecondsPerStack));

    public float DamagePerSecond => Stacks * DamagePerStack;

    /// <summary>How many meters are still missing.</summary>
    public float ToGo { get; private set; } = Radius;

    public void Reset()
    {
        _spot = null;
        _seconds = 0;
        ToGo = Radius;
    }

    public void Tick(float x, float y, float z, float seconds)
    {
        var spot = _spot ?? (x, y, z);
        var away = MathF.Sqrt((x - spot.X) * (x - spot.X) + (z - spot.Z) * (z - spot.Z));
        if (_spot == null || away >= Radius || MathF.Abs(y - spot.Y) >= Height)
        {
            _spot = (x, y, z);
            _seconds = 0;
            ToGo = Radius;
            return;
        }

        _seconds += seconds;
        ToGo = Radius - away;
    }
}
