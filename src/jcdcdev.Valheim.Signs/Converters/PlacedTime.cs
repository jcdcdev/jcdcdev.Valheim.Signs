using jcdcdev.Valheim.Core.Extensions;

namespace jcdcdev.Valheim.Signs.Converters;

internal static class PlacedTime
{
    private const string Key = "jcdcdev.Valheim.Signs.placedTime";

    public static float Now => TimeExtensions.CurrentDay + TimeExtensions.SmoothDayFraction;

    public static bool TryGet(Sign sign, out float placedTime)
    {
        placedTime = 0f;
        var zdo = sign.GetComponent<ZNetView>()?.GetZDO();
        if (zdo == null)
        {
            return false;
        }

        placedTime = zdo.GetFloat(Key, -1f);
        if (placedTime < 0f)
        {
            placedTime = Now;
            zdo.Set(Key, placedTime);
        }

        return true;
    }
}
