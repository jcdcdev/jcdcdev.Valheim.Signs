using System;
using jcdcdev.Valheim.Core.Extensions;

namespace jcdcdev.Valheim.Signs.Converters;

internal static class PlacedTime
{
    private const string Key = "jcdcdev.Valheim.Signs.placedTime";
    private const string TimestampKey = "jcdcdev.Valheim.Signs.placedTimestamp";

    public static float Now => TimeExtensions.CurrentDay + TimeExtensions.SmoothDayFraction;

    public static void Ensure(Sign sign)
    {
        var zdo = sign.GetComponent<ZNetView>()?.GetZDO();
        if (zdo == null)
        {
            return;
        }

        if (zdo.GetFloat(Key, -1f) < 0f)
        {
            zdo.Set(Key, Now);
        }

        if (zdo.GetLong(TimestampKey, 0L) <= 0L)
        {
            zdo.Set(TimestampKey, DateTime.UtcNow.Ticks);
        }
    }

    public static bool TryGet(Sign sign, out float placedTime, out DateTime timestamp)
    {
        placedTime = 0f;
        timestamp = default;
        var zdo = sign.GetComponent<ZNetView>()?.GetZDO();
        if (zdo == null)
        {
            return false;
        }

        Ensure(sign);
        placedTime = zdo.GetFloat(Key, Now);
        var ticks = zdo.GetLong(TimestampKey, DateTime.UtcNow.Ticks);
        timestamp = new DateTime(ticks, DateTimeKind.Utc).ToLocalTime();
        return true;
    }
}
