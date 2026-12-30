using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace jcdcdev.Valheim.Signs.Converters;

public class AnimalLimitSign : SimpleSign, ISignHoverArea
{
    private const int DefaultRadius = 10;
    private const int DefaultLimit = 4;

    protected override string Tag => "animalLimit";

    public bool TryGetHoverArea(Sign sign, string input, out Vector3 center, out float radius)
    {
        var evaluation = Evaluate(sign, input);
        center = evaluation.Center;
        radius = evaluation.Radius;
        return radius >= 1f;
    }

    protected override bool GetText(Sign sign, string input, out string? output)
    {
        var evaluation = Evaluate(sign, input);
        output = evaluation.ShowSpecies
            ? $"{evaluation.SpeciesLabel} {evaluation.Count} / {evaluation.Limit}"
            : $"{evaluation.Count} / {evaluation.Limit}";
        if (evaluation.Count > evaluation.Limit)
        {
            output += "\n<color=\"red\">OVERCROWDED</color>";
        }

        return true;
    }

    protected override bool GetHoverText(Sign sign, string input, out string? output)
    {
        output = "Animal Overcrowding";
        return true;
    }

    private Evaluation Evaluate(Sign sign, string input)
    {
        var radiusOption = ParseOptions(input, out var explicitLimit, out var speciesFilter, out var edge, out var hasExplicitRadius);
        var allTamed = AnimalScanner.FindAllTamed(speciesFilter);
        var groups = new List<GroupResult>();
        foreach (var group in allTamed.GroupBy(x => x.SpeciesName, StringComparer.OrdinalIgnoreCase))
        {
            var settings = AnimalScanner.GetBreedingSettings(group.Key);
            var range = hasExplicitRadius ? radiusOption : Mathf.Max(1f, settings.TotalCheckRange);
            var center = GetSearchCenter(sign, edge, range);
            var count = group.Count(x => Vector3.Distance(center, x.Character.transform.position) <= range);
            if (count == 0)
            {
                continue;
            }

            groups.Add(new GroupResult
            {
                SpeciesName = group.Key,
                Center = center,
                Radius = range,
                Count = count,
                Limit = explicitLimit ?? settings.MaxCreatures
            });
        }

        if (groups.Count == 0 && speciesFilter.Count > 0)
        {
            foreach (var speciesName in speciesFilter.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var settings = AnimalScanner.GetBreedingSettings(speciesName);
                var range = hasExplicitRadius ? radiusOption : Mathf.Max(1f, settings.TotalCheckRange);
                groups.Add(new GroupResult
                {
                    SpeciesName = speciesName,
                    Center = GetSearchCenter(sign, edge, range),
                    Radius = range,
                    Count = 0,
                    Limit = explicitLimit ?? settings.MaxCreatures
                });
            }
        }

        if (groups.Count == 0)
        {
            var settings = AnimalScanner.GetBreedingSettings(string.Empty);
            var range = hasExplicitRadius ? radiusOption : Mathf.Max(1f, settings.TotalCheckRange);
            groups.Add(new GroupResult
            {
                SpeciesName = string.Empty,
                Center = GetSearchCenter(sign, edge, range),
                Radius = range,
                Count = 0,
                Limit = explicitLimit ?? settings.MaxCreatures
            });
        }

        var worst = groups
            .OrderByDescending(x => x.Count > x.Limit)
            .ThenByDescending(x => x.Count - x.Limit)
            .ThenByDescending(x => x.Limit > 0 ? x.Count / (double)x.Limit : 0d)
            .ThenByDescending(x => x.Count)
            .ThenBy(x => x.SpeciesName, StringComparer.OrdinalIgnoreCase)
            .First();

        return new Evaluation
        {
            Center = worst.Center,
            Radius = worst.Radius,
            Count = worst.Count,
            Limit = worst.Limit,
            SpeciesLabel = worst.SpeciesName,
            ShowSpecies = groups.Count > 1
        };
    }

    private int ParseOptions(string input, out int? limit, out List<string> species, out bool edge, out bool hasExplicitRadius)
    {
        var radius = AnimalScanner.ClampRadius(DefaultRadius);
        limit = null;
        species = new List<string>();
        edge = false;
        hasExplicitRadius = false;
        var numberIndex = 0;
        foreach (var option in GetOptions(input))
        {
            if (option == "edge")
            {
                edge = true;
                continue;
            }

            if (option == "center" || option == "centre")
            {
                edge = false;
                continue;
            }

            if (int.TryParse(option, out var value))
            {
                if (numberIndex == 0)
                {
                    radius = AnimalScanner.ClampRadius(value);
                    hasExplicitRadius = true;
                }
                else if (numberIndex == 1)
                {
                    limit = Math.Max(1, value);
                }

                numberIndex++;
                continue;
            }

            if (!string.IsNullOrWhiteSpace(option))
            {
                species.Add(option);
            }
        }

        return radius;
    }

    private sealed class GroupResult
    {
        public string SpeciesName { get; set; } = string.Empty;
        public Vector3 Center { get; set; }
        public float Radius { get; set; }
        public int Count { get; set; }
        public int Limit { get; set; }
    }

    private sealed class Evaluation
    {
        public Vector3 Center { get; set; }
        public float Radius { get; set; }
        public int Count { get; set; }
        public int Limit { get; set; }
        public string SpeciesLabel { get; set; } = string.Empty;
        public bool ShowSpecies { get; set; }
    }
}
