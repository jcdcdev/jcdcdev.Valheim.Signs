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
        var searchRadius = ParseOptions(input, out _, out _, out var edge);
        center = GetSearchCenter(sign, edge, searchRadius);
        radius = searchRadius;
        return radius >= 1f;
    }

    protected override bool GetText(Sign sign, string input, out string? output)
    {
        var radius = ParseOptions(input, out var limit, out var species, out var edge);
        var center = GetSearchCenter(sign, edge, radius);
        var animals = AnimalScanner.FindNearby(center, radius, species);
        var count = animals.Count(x => x.IsTamed());
        output = count > limit
            ? $"{count} / {limit}\n<color=\"red\">OVERCROWDED</color>"
            : $"{count} / {limit}";
        return true;
    }

    protected override bool GetHoverText(Sign sign, string input, out string? output)
    {
        output = "Animal Overcrowding";
        return true;
    }

    private int ParseOptions(string input, out int limit, out List<string> species, out bool edge)
    {
        var radius = AnimalScanner.ClampRadius(DefaultRadius);
        limit = DefaultLimit;
        species = new List<string>();
        edge = false;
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
}
