using UnityEngine;

namespace jcdcdev.Valheim.Signs;

public class HoverHammerDetector : MonoBehaviour
{
    private static int _interactMask;

    private void Update()
    {
        try
        {
            if (SignsPlugin.Instance.HoverMode.Value != HoverHighlightMode.Hammer)
            {
                return;
            }

            var player = Player.m_localPlayer;
            if (player == null)
            {
                return;
            }

            var item = player.RightItem;
            if (item == null || item.m_shared == null || item.m_shared.m_name != "$item_hammer")
            {
                return;
            }

            var camera = GameCamera.instance;
            if (camera == null)
            {
                return;
            }

            if (_interactMask == 0)
            {
                _interactMask = LayerMask.GetMask("item", "piece", "piece_nonsolid", "Default", "static_solid", "Default_small", "character",
                    "character_net", "terrain", "vehicle", "character_ghost");
            }

            if (!Physics.Raycast(camera.transform.position, camera.transform.forward, out var hit, 50f, _interactMask))
            {
                return;
            }

            var sign = hit.collider.GetComponentInParent<Sign>();
            if (sign == null)
            {
                return;
            }

            if (Vector3.Distance(player.m_eye.position, hit.point) > player.m_maxInteractDistance + sign.GetHoverOffset())
            {
                return;
            }

            var text = SignsPlugin.Instance.GetSignOriginalText(sign);
            if (!string.IsNullOrEmpty(text))
            {
                SignsPlugin.Instance.ShowHoverVisualsForSign(sign, text);
            }
        }
        catch (System.Exception ex)
        {
            SignsPlugin.Instance.Logger.LogError(ex);
        }
    }
}
