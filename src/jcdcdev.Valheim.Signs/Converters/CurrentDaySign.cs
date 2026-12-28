using System.Linq;
using jcdcdev.Valheim.Core.Extensions;

namespace jcdcdev.Valheim.Signs.Converters;

public class CurrentDaySign : SimpleSign
{
    protected override string Tag => "currentDay";

    public override bool CanConvert(Sign sign, string input) =>
        base.CanConvert(sign, input) || input.StartsWithInvariant("daysPlayed") || input.StartsWithInvariant("daysPassed");

    protected override bool GetText(Sign sign, string input, out string? output)
    {
        var options = GetOptions(input);
        var withLabel = options.Any(x => x == "label");
        output = withLabel ? $"Day {TimeExtensions.CurrentDay}" : TimeExtensions.CurrentDay.ToString();
        return true;
    }

    protected override bool GetHoverText(Sign sign, string input, out string? output)
    {
        output = input.StartsWithInvariant("daysPlayed") || input.StartsWithInvariant("daysPassed") ? "Days Played" : "Current Day";
        return true;
    }
}
