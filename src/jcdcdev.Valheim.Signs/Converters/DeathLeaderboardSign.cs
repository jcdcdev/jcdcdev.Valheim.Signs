using System;

namespace jcdcdev.Valheim.Signs.Converters;

public class DeathLeaderboardSign : SimpleSign
{
    protected override string Tag => "deathBoard";

    protected override bool GetText(Sign sign, string input, out string? output)
    {
        var take = 3;
        var start = 1;
        var numberIndex = 0;
        var options = GetOptions(input);
        for (var i = 0; i < options.Count; i++)
        {
            var option = options[i];
            if (option == "start" && i + 1 < options.Count && int.TryParse(options[i + 1], out var startValue))
            {
                start = Math.Max(1, startValue);
                i++;
                continue;
            }

            if (!int.TryParse(option, out var result))
            {
                continue;
            }

            if (numberIndex == 0)
            {
                take = result;
            }
            else if (numberIndex == 1)
            {
                start = Math.Max(1, result);
            }

            numberIndex++;
        }

        var model = SignsPlugin.Instance.Client_GetOrRequestDeathLeaderboard();
        output = model?.GetSignText(take, start - 1);
        return true;
    }

    protected override bool GetHoverText(Sign sign, string input, out string? output)
    {
        output = "Deaths Leaderboard";
        return true;
    }
}
