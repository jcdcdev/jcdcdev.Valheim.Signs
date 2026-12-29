using System;
using System.Linq;

namespace jcdcdev.Valheim.Signs.Converters;

public class DaysSincePlacedSign : SimpleSign
{
    protected override string Tag => "daysSincePlaced";

    protected override bool GetText(Sign sign, string input, out string? output)
    {
        if (!PlacedTime.TryGet(sign, out var placed, out _))
        {
            output = null;
            return false;
        }

        var days = (int)Math.Floor(Math.Max(0f, PlacedTime.Now - placed));
        var options = GetOptions(input);
        if (options.Any(x => x == "label"))
        {
            output = days == 1 ? "1\nday" : $"{days}\ndays";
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
