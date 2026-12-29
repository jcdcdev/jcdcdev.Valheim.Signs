using System.Linq;
using jcdcdev.Valheim.Core.Extensions;

namespace jcdcdev.Valheim.Signs.Converters;

public class CurrentDaySign : SimpleSign
{
    protected override string Tag => "currentDay";

    protected override bool GetText(Sign sign, string input, out string? output)
    {
        var options = GetOptions(input);
        var withLabel = options.Any(x => x == "label");
        output = withLabel ? $"Day {TimeExtensions.CurrentDay}" : TimeExtensions.CurrentDay.ToString();
        return true;
    }

    protected override bool GetHoverText(Sign sign, string input, out string? output)
    {
        output = "Current Day";
        return true;
    }
}
