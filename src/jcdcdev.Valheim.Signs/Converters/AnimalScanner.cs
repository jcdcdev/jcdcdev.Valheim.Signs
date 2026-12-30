using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace jcdcdev.Valheim.Signs.Converters;

public static class AnimalScanner
{
    private static readonly Dictionary<string, string> OffspringByPrefab = new();
    private static bool _offspringLoaded;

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

    public static List<TamedAnimal> FindTamedNearby(Vector3 position, int radius, IReadOnlyCollection<string> species)
    {
        var clampedRadius = ClampRadius(radius);
        return FindTamed(position, clampedRadius, species);
    }

    public static List<TamedAnimal> FindAllTamed(IReadOnlyCollection<string> species)
    {
        return FindTamed(null, 0f, species);
    }

    public static BreedingSettings GetBreedingSettings(string speciesName)
    {
        var settings = new BreedingSettings { MaxCreatures = 4, TotalCheckRange = 10f };
        if (string.IsNullOrWhiteSpace(speciesName) || ZNetScene.instance == null)
        {
            return settings;
        }

        var prefab = ZNetScene.instance.GetPrefab(speciesName);
        if (prefab == null)
        {
            prefab = ZNetScene.instance.m_prefabs.FirstOrDefault(p =>
                p != null &&
                p.GetComponent<Procreation>() != null &&
                MatchesSpecies(p.name, p.name, p.name, new[] { speciesName }));
        }

        var procreation = prefab?.GetComponent<Procreation>();
        if (procreation != null)
        {
            settings.MaxCreatures = Math.Max(1, procreation.m_maxCreatures);
            settings.TotalCheckRange = Math.Max(1f, procreation.m_totalCheckRange);
        }

        return settings;
    }

    private static List<TamedAnimal> FindTamed(Vector3? position, float radius, IReadOnlyCollection<string> species)
    {
        EnsureOffspringLookup();
        var results = new List<TamedAnimal>();
        foreach (var character in UnityEngine.Object.FindObjectsByType<Character>(FindObjectsSortMode.InstanceID))
        {
            if (character == null || character.IsPlayer())
            {
                continue;
            }

            var tameable = character.GetComponent<Tameable>();
            var isTamed = character.IsTamed() || (tameable != null && tameable.IsTamed());
            if (!isTamed)
            {
                continue;
            }

            var distance = position.HasValue ? Vector3.Distance(position.Value, character.transform.position) : 0f;
            if (position.HasValue && distance > radius)
            {
                continue;
            }

            var prefabName = Utils.GetPrefabName(character.gameObject);
            OffspringByPrefab.TryGetValue(prefabName, out var parentSpecies);
            var isOffspring = !string.IsNullOrEmpty(parentSpecies);
            var speciesName = isOffspring ? parentSpecies! : prefabName;
            var localizedName = tameable != null ? tameable.GetName() : Localization.instance.Localize(character.m_name).Trim();
            if (!MatchesSpecies(localizedName, prefabName, speciesName, species))
            {
                continue;
            }

            results.Add(new TamedAnimal
            {
                Character = character,
                Tameable = tameable,
                PrefabName = prefabName,
                SpeciesName = speciesName,
                DisplayName = localizedName,
                IsOffspring = isOffspring,
                Distance = distance
            });
        }

        return results.OrderBy(x => x.Distance).ToList();
    }

    private static void EnsureOffspringLookup()
    {
        if (_offspringLoaded || ZNetScene.instance == null)
        {
            return;
        }

        _offspringLoaded = true;
        foreach (var prefab in ZNetScene.instance.m_prefabs)
        {
            if (prefab == null)
            {
                continue;
            }

            var procreation = prefab.GetComponent<Procreation>();
            if (procreation == null || procreation.m_offspring == null)
            {
                continue;
            }

            var parentName = Utils.GetPrefabName(prefab);
            var offspringName = Utils.GetPrefabName(procreation.m_offspring);
            if (string.IsNullOrEmpty(offspringName) || offspringName == parentName)
            {
                continue;
            }

            OffspringByPrefab[offspringName] = parentName;
        }
    }

    private static bool MatchesSpecies(Tameable tameable, IReadOnlyCollection<string> species)
    {
        if (species.Count == 0)
        {
            return true;
        }

        var name = tameable.GetName();
        var prefab = Utils.GetPrefabName(tameable.gameObject);
        return MatchesSpecies(name, prefab, prefab, species);
    }

    private static bool MatchesSpecies(string name, string prefab, string speciesName, IReadOnlyCollection<string> species)
    {
        if (species.Count == 0)
        {
            return true;
        }

        return species.Any(s =>
            !string.IsNullOrWhiteSpace(s) &&
            (name.Equals(s, StringComparison.OrdinalIgnoreCase) ||
             prefab.Equals(s, StringComparison.OrdinalIgnoreCase) ||
             speciesName.Equals(s, StringComparison.OrdinalIgnoreCase) ||
             Normalize(prefab).Equals(Normalize(s), StringComparison.OrdinalIgnoreCase) ||
             Normalize(speciesName).Equals(Normalize(s), StringComparison.OrdinalIgnoreCase)));
    }

    private static string Normalize(string value)
    {
        return value.Replace("_", string.Empty);
    }

    public sealed class TamedAnimal
    {
        public Character Character { get; set; } = null!;
        public Tameable? Tameable { get; set; }
        public string PrefabName { get; set; } = string.Empty;
        public string SpeciesName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public bool IsOffspring { get; set; }
        public float Distance { get; set; }
    }

    public sealed class BreedingSettings
    {
        public int MaxCreatures { get; set; }
        public float TotalCheckRange { get; set; }
    }
}
