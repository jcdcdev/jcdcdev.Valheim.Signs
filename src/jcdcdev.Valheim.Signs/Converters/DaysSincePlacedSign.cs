using System;
using System.Linq;
using jcdcdev.Valheim.Core.Extensions;

namespace jcdcdev.Valheim.Signs.Converters;

public class DaysSincePlacedSign : SimpleSign
{
    private const string PlacedTimeKey = "jcdcdev.Valheim.Signs.placedTime";
    protected override string Tag => "daysSincePlaced";

    public override bool CanConvert(Sign sign, string input) =>
        base.CanConvert(sign, input) || input.StartsWithInvariant("timeSincePlaced");

    protected override bool GetText(Sign sign, string input, out string? output)
    {
        var zdo = sign.GetComponent<ZNetView>()?.GetZDO();
        if (zdo == null)
        {
            output = null;
            return false;
        }

        var now = TimeExtensions.CurrentDay + TimeExtensions.SmoothDayFraction;
        var placed = zdo.GetFloat(PlacedTimeKey, -1f);
        if (placed < 0f)
        {
            placed = now;
            zdo.Set(PlacedTimeKey, placed);
        }

        var days = (int)Math.Floor(Math.Max(0f, now - placed));
        var options = GetOptions(input);
        if (options.Any(x => x == "label"))
        {
            output = days == 1 ? "1 day" : $"{days} days";
            return true;
        }

        output = days.ToString();
        return true;
    }

    protected override bool GetHoverText(Sign sign, string input, out string? output)
    {
        output = "Days Since Placed";
        return true;
    }
}
