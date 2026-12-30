using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace jcdcdev.Valheim.Signs.Converters;

public static class AnimalScanner
{
    public static int ClampRadius(int radius)
    {
        return Math.Max(1, Math.Min(SignsPlugin.Instance.AnimalsMaxRadius.Value, radius));
    }

    public static List<Tameable> FindNearby(Vector3 position, int radius, IReadOnlyCollection<string> species)
    {
        var clampedRadius = ClampRadius(radius);
        return UnityEngine.Object.FindObjectsByType<Tameable>(FindObjectsSortMode.InstanceID)
            .Where(x => x != null && Vector3.Distance(position, x.transform.position) <= clampedRadius && MatchesSpecies(x, species))
            .OrderBy(x => Vector3.Distance(position, x.transform.position))
            .ToList();
    }

    private static bool MatchesSpecies(Tameable tameable, IReadOnlyCollection<string> species)
    {
        if (species.Count == 0)
        {
            return true;
        }

        var name = tameable.GetName();
        var prefab = Utils.GetPrefabName(tameable.gameObject);
        return species.Any(s =>
            !string.IsNullOrWhiteSpace(s) &&
            (name.Equals(s, StringComparison.OrdinalIgnoreCase) ||
             prefab.Equals(s, StringComparison.OrdinalIgnoreCase) ||
             prefab.Replace("_", "").Equals(s.Replace("_", ""), StringComparison.OrdinalIgnoreCase)));
    }
}
