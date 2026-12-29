using System;
using jcdcdev.Valheim.Core.Extensions;

namespace jcdcdev.Valheim.Signs.Converters;

internal static class PlacedTime
{
    private const string Key = "jcdcdev.Valheim.Signs.placedTime";
    private const string TimestampKey = "jcdcdev.Valheim.Signs.placedTimestamp";

    public static float Now => TimeExtensions.CurrentDay + TimeExtensions.SmoothDayFraction;

    public static bool TryGet(Sign sign, out float placedTime, out DateTime timestamp)
    {
        placedTime = 0f;
        timestamp = default;
        var zdo = sign.GetComponent<ZNetView>()?.GetZDO();
        if (zdo == null)
        {
            return false;
        }

        placedTime = zdo.GetFloat(Key, -1f);
        var ticks = zdo.GetLong(TimestampKey, 0L);
        if (placedTime < 0f)
        {
            placedTime = Now;
            zdo.Set(Key, placedTime);
        }

        if (ticks <= 0L)
        {
            ticks = DateTime.UtcNow.Ticks;
            zdo.Set(TimestampKey, ticks);
        }

        timestamp = new DateTime(ticks, DateTimeKind.Utc).ToLocalTime();
        return true;
    }
}
