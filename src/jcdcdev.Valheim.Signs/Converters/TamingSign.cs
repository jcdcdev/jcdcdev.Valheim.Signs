using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace jcdcdev.Valheim.Signs.Converters;

public class TamingSign : SimpleSign, ISignHoverTargets
{
    private const int DefaultRadius = 10;
    private readonly Dictionary<string, CachedTargets> _hoverTargetCache = new();

    protected override string Tag => "taming";

    public IEnumerable<Component> GetHoverTargets(Sign sign, string input)
    {
        var key = $"{sign.GetInstanceID()}:{input}";
        if (_hoverTargetCache.TryGetValue(key, out var cached) && Time.time < cached.Expires)
        {
            return cached.Targets;
        }

        var target = FindTarget(sign, input);
        var targets = new List<Component>();
        if (target != null)
        {
            targets.Add(target);
        }

        _hoverTargetCache[key] = new CachedTargets { Expires = Time.time + 1f, Targets = targets };
        return targets;
    }

    private Tameable? FindTarget(Sign sign, string input)
    {
        var radius = ParseOptions(input, out var species, out var edge);
        var center = GetSearchCenter(sign, edge, radius);
        return AnimalScanner.FindNearby(center, radius, species).FirstOrDefault();
    }

    protected override bool GetText(Sign sign, string input, out string? output)
    {
        var radius = ParseOptions(input, out var species, out var edge);
        var center = GetSearchCenter(sign, edge, radius);
        var tameable = AnimalScanner.FindNearby(center, radius, species).FirstOrDefault();
        if (tameable == null)
        {
            output = Constants.ErrorMessage($"No animal found within {radius} blocks");
            return false;
        }

        var name = tameable.GetName();
        if (tameable.IsTamed())
        {
            output = $"{name}\nTamed";
            return true;
        }

        var zdo = tameable.GetComponent<ZNetView>()?.GetZDO();
        var statusKey = tameable.GetStatusString();
        if (statusKey != "$hud_tameinprogress")
        {
            output = $"{name} {Localization.instance.Localize(statusKey).Trim()}";
            return true;
        }

        var remaining = zdo != null ? zdo.GetFloat(ZDOVars.s_tameTimeLeft, tameable.m_tamingTime) : tameable.m_tamingTime;
        var total = Mathf.Max(0.01f, tameable.m_tamingTime);
        var progress = Mathf.RoundToInt(Mathf.Clamp01(1f - remaining / total) * 100f);
        output = $"{name} Taming\n{progress}% ({FormatDuration(remaining)})";
        return true;
    }

    protected override bool GetHoverText(Sign sign, string input, out string? output)
    {
        output = "Taming Data";
        return true;
    }

    private int ParseOptions(string input, out List<string> species, out bool edge)
    {
        var radius = AnimalScanner.ClampRadius(DefaultRadius);
        species = new List<string>();
        edge = false;
        var parsedRadius = false;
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

    private static string FormatDuration(float seconds)
    {
        var total = Mathf.Max(0, Mathf.CeilToInt(seconds));
        var minutes = total / 60;
        var secs = total % 60;
        if (minutes > 0)
        {
            return secs > 0 ? $"{minutes}m {secs}s" : $"{minutes}m";
        }

        return $"{secs}s";
    }

    private sealed class CachedTargets
    {
        public float Expires { get; set; }
        public List<Component> Targets { get; set; } = new();
    }
}
