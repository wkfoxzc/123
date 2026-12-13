using System.Collections.Generic;
using UnityEngine;

/// <summary>Nạp sprite từ Resources/Art/... và cache lại.</summary>
public static class Art
{
    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    public static Sprite Get(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;
        if (cache.TryGetValue(name, out var s)) return s;
        s = Resources.Load<Sprite>("Art/" + name);
        cache[name] = s;
        return s;
    }
}
