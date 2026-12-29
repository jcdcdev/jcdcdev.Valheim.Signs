using System;
using jcdcdev.Valheim.Core.Extensions;

namespace jcdcdev.Valheim.Signs.Converters;

internal static class PlacedTime
{
    private const string DayKey = "jcdcdev.Valheim.Signs.placedDay";
    private const string FractionKey = "jcdcdev.Valheim.Signs.placedDayFraction";
    private const string TimestampKey = "jcdcdev.Valheim.Signs.placedTimestamp";

    public static double Now => TimeExtensions.CurrentDay + (double)TimeExtensions.SmoothDayFraction;

    public static void Ensure(Sign sign)
    {
        var zdo = sign.GetComponent<ZNetView>()?.GetZDO();
        if (zdo == null)
        {
            return;
        }

        if (zdo.GetInt(DayKey, -1) < 0)
        {
            zdo.Set(DayKey, TimeExtensions.CurrentDay);
            zdo.Set(FractionKey, TimeExtensions.SmoothDayFraction);
        }

        if (zdo.GetLong(TimestampKey, 0L) <= 0L)
        {
            zdo.Set(TimestampKey, DateTime.UtcNow.Ticks);
        }
    }

    public static bool TryGet(Sign sign, out int placedDay, out float placedFraction, out DateTime timestamp)
    {
        placedDay = 0;
        placedFraction = 0f;
        timestamp = default;
        var zdo = sign.GetComponent<ZNetView>()?.GetZDO();
        if (zdo == null)
        {
            return false;
        }

        Ensure(sign);
        placedDay = zdo.GetInt(DayKey, TimeExtensions.CurrentDay);
        placedFraction = zdo.GetFloat(FractionKey, TimeExtensions.SmoothDayFraction);
        var ticks = zdo.GetLong(TimestampKey, DateTime.UtcNow.Ticks);
        timestamp = new DateTime(ticks, DateTimeKind.Utc).ToLocalTime();
        return true;
    }
}
