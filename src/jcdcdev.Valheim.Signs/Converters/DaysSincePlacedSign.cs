using System;
using System.Linq;

namespace jcdcdev.Valheim.Signs.Converters;

public class DaysSincePlacedSign : SimpleSign
{
    protected override string Tag => "daysSincePlaced";

    protected override bool GetText(Sign sign, string input, out string? output)
    {
        if (!PlacedTime.TryGet(sign, out var placedDay, out var placedFraction, out _))
        {
            output = null;
            return false;
        }

        var elapsed = Math.Max(0d, PlacedTime.Now - (placedDay + (double)placedFraction));
        var days = (int)Math.Floor(elapsed + 1e-6);
        var options = GetOptions(input);
        if (options.Any(x => x == "label"))
        {
            output = days == 1 ? "1  day" : $"{days}  days";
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
