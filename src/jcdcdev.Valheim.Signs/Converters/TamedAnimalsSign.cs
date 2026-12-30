using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace jcdcdev.Valheim.Signs.Converters;

public class TamedAnimalsSign : SimpleSign, ISignHoverArea
{
    private const int DefaultRadius = 10;

    protected override string Tag => "tamedAnimals";

    public bool TryGetHoverArea(Sign sign, string input, out Vector3 center, out float radius)
    {
        var searchRadius = ParseOptions(input, out _, out _, out var edge);
        center = GetSearchCenter(sign, edge, searchRadius);
        radius = searchRadius;
        return radius >= 1f;
    }

    protected override bool GetText(Sign sign, string input, out string? output)
    {
        var radius = ParseOptions(input, out var species, out var showOffspring, out var edge);
        var center = GetSearchCenter(sign, edge, radius);
        var animals = AnimalScanner.FindTamedNearby(center, radius, species);
        var total = animals.Count;
        if (showOffspring)
        {
            var offspring = animals.Count(x => x.IsOffspring);
            output = $"Tamed: {total}\nOffspring: {offspring}";
        }
        else
        {
            output = $"Tamed: {total}";
        }

        return true;
    }

    protected override bool GetHoverText(Sign sign, string input, out string? output)
    {
        output = "Tamed Animals";
        return true;
    }

    private int ParseOptions(string input, out List<string> species, out bool showOffspring, out bool edge)
    {
        var radius = AnimalScanner.ClampRadius(DefaultRadius);
        species = new List<string>();
        showOffspring = false;
        edge = false;
        var parsedRadius = false;
        foreach (var option in GetOptions(input))
        {
            if (option == "offspring")
            {
                showOffspring = true;
                continue;
            }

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

            if (!parsedRadius && int.TryParse(option, out var value))
            {
                radius = AnimalScanner.ClampRadius(value);
                parsedRadius = true;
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
