using System;
using System.Linq;

namespace jcdcdev.Valheim.Signs.Converters;

public class PlacedDaySign : SimpleSign
{
    protected override string Tag => "placedDay";

    protected override bool GetText(Sign sign, string input, out string? output)
    {
        if (!PlacedTime.TryGet(sign, out var placed))
        {
            output = null;
            return false;
        }

        var day = (int)Math.Floor(placed);
        var options = GetOptions(input);
        output = options.Any(x => x == "label") ? $"Day {day}" : day.ToString();
        return true;
    }

    protected override bool GetHoverText(Sign sign, string input, out string? output)
    {
        output = "Placed Day";
        return true;
    }
}
