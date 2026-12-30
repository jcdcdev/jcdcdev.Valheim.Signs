using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Object = UnityEngine.Object;

namespace jcdcdev.Valheim.Signs.Converters;

public class SmelterContentSign : SimpleSign, ISignHoverTargets
{
    private readonly Dictionary<int, CachedTargets> _hoverTargetCache = new();
    protected override TimeSpan ExpireSignTextAfter => TimeSpan.FromSeconds(SignsPlugin.Instance.SmelterCacheExpireTime.Value);

    protected override string Tag => "smelterContent";
    protected override bool UseCache => true;

    public IEnumerable<Component> GetHoverTargets(Sign sign, string input)
    {
        var key = sign.GetInstanceID();
        if (_hoverTargetCache.TryGetValue(key, out var cached) && Time.time < cached.Expires)
        {
            return cached.Targets;
        }

        var target = FindNearestSmelter(sign);
        var targets = new List<Component>();
        if (target != null)
        {
            targets.Add(target);
        }

        _hoverTargetCache[key] = new CachedTargets { Expires = Time.time + 1f, Targets = targets };
        return targets;
    }

    private sealed class CachedTargets
    {
        public float Expires { get; set; }
        public List<Component> Targets { get; set; } = new();
    }

    private static Smelter? FindNearestSmelter(Sign sign)
    {
        var smelterRadius = SignsPlugin.Instance.SmelterRadius.Value;
        var signPosition = sign.transform.position;
        var smelters = Object.FindObjectsByType<Smelter>(FindObjectsSortMode.InstanceID) ?? Array.Empty<Smelter>();
        return smelters
            .Where(x => x != null)
            .OrderBy(x => Vector3.Distance(signPosition, x.transform.position))
            .FirstOrDefault(x => Vector3.Distance(signPosition, x.transform.position) <= smelterRadius);
    }

    protected override bool GetText(Sign sign, string input, out string? output)
    {
        var options = GetOptions(input);
        var showLabel = options.All(x => x != "l");
        var showFuel = options.Any(x => x == "f");
        var showOre = options.Any(x => x == "o");

        if (!showFuel && !showOre)
        {
            showFuel = true;
            showOre = true;
            showLabel = true;
        }

        var smelterRadius = SignsPlugin.Instance.SmelterRadius.Value;
        var smelter = FindNearestSmelter(sign);
        if (smelter == null)
        {
            output = Constants.ErrorMessage($"No smelter found within {smelterRadius} blocks");
            return false;
        }

        var ore = smelter.GetQueueSize();
        var fuel = smelter.GetFuel();
        var oreType = smelter.GetQueuedOre();
        var fuelType = smelter.m_fuelItem.name;

        var sb = new StringBuilder();
        if (showFuel)
        {
            if (showLabel)
            {
                sb.Append($"{fuelType}: ");
            }

            sb.Append($"{fuel}\n");
        }

        if (showOre)
        {
            if (showLabel)
            {
                sb.Append($"{oreType}: ");
            }

            sb.Append($"{ore}\n");
        }

        output = sb.ToString();
        return true;
    }

    protected override bool GetHoverText(Sign sign, string input, out string? output)
    {
        output = "Smelter Content";
        return true;
    }
}
