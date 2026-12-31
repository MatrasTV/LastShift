namespace LastShift;

public enum HandOverStep { Wait, Drop, Remove, Force }

/// <summary>
/// When to take what the player wears to make room for something new. The game refuses while a gun is being reloaded,
/// and taking it anyway leaves the hands stuck in that reload, so the reload may finish first.
/// </summary>
public sealed class HandOver
{
    public const float SecondsBetween = 2;
    public const float MostSecondsReloading = 15;

    private HandOverStep _last;
    private float _since;
    private float _started;

    public void Start(float now)
    {
        _last = HandOverStep.Wait;
        _since = now;
        _started = now;
    }

    /// <summary>Whether it is still too early to count this as the game not answering.</summary>
    public bool IsPatient(float now, bool reloading)
    {
        return reloading && now - _started < MostSecondsReloading;
    }

    /// <returns>What to do right now. Force comes again and again until it works.</returns>
    public HandOverStep Next(float now, bool reloading)
    {
        if (IsPatient(now, reloading))
        {
            _last = HandOverStep.Wait;
            _since = now;
            return HandOverStep.Wait;
        }

        if (_last != HandOverStep.Wait && now - _since <= SecondsBetween)
        {
            return HandOverStep.Wait;
        }

        _last = _last == HandOverStep.Force ? HandOverStep.Force : _last + 1;
        _since = now;
        return _last;
    }
}
