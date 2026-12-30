using System.Collections.Generic;
using UnityEngine;

namespace jcdcdev.Valheim.Signs.Converters;

public interface ISignHoverTargets
{
    IEnumerable<Component> GetHoverTargets(Sign sign, string input);
}
