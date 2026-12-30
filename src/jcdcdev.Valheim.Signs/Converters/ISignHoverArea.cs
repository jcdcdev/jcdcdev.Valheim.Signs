using UnityEngine;

namespace jcdcdev.Valheim.Signs.Converters;

public interface ISignHoverArea
{
    bool TryGetHoverArea(Sign sign, string input, out Vector3 center, out float radius);
}
