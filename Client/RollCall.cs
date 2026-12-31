using System;
using System.Collections.Generic;
using System.Linq;

namespace LastShift;

/// <summary>Who of a wave should be there and who came. Knows nothing about the game, so that it can be tested without it.</summary>
public sealed class RollCall
{
    private readonly Dictionary<string, int> _wanted = new();
    private readonly Dictionary<string, string> _seen = new();

    public int Expected => _wanted.Values.Sum();
    public int Seen => _seen.Count;

    public void Clear()
    {
        _wanted.Clear();
        _seen.Clear();
    }

    public void Want(string role)
    {
        _wanted[role] = _wanted.GetValueOrDefault(role) + 1;
    }

    public void See(string id, string role)
    {
        _seen.TryAdd(id, role);
    }

    /// <returns>The role of everyone who did not come.</returns>
    public List<string> Missing()
    {
        return _wanted.SelectMany(want => Enumerable.Repeat(want.Key, Math.Max(0, want.Value - _seen.Values.Count(role => role == want.Key)))).ToList();
    }

    public void StopWaiting()
    {
        foreach (var role in Missing())
        {
            _wanted[role]--;
        }
    }
}
