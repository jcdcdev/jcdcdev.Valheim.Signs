using System;
using System.Linq;
using jcdcdev.Valheim.Core.Extensions;

namespace jcdcdev.Valheim.Signs.Converters;

public class PlacedDaySign : SimpleSign
{
    private static readonly string[] DateTimeOptions = { "12", "s", "f", "g", "r", "u", "emoji" };

    protected override string Tag => "placedDay";

    protected override bool GetText(Sign sign, string input, out string? output)
    {
        if (!PlacedTime.TryGet(sign, out var placed, out var placedAt))
        {
            output = null;
            return false;
        }

        var options = GetOptions(input);
        if (options.Any(x => x == "emoji"))
        {
            output = TimeExtensions.ToEmojiClock(placedAt);
            return true;
        }

        if (options.Any(DateTimeOptions.Contains))
        {
            output = placedAt.ToString(TimeExtensions.GetTimeFormat(input));
            return true;
        }

        var day = (int)Math.Floor(placed);
        output = options.Any(x => x == "label") ? $"Day {day}" : day.ToString();
        return true;
    }

    protected override bool GetHoverText(Sign sign, string input, out string? output)
    {
        output = "Placed Day";
        return true;
    }
}
