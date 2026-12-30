using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace jcdcdev.Valheim.Signs;

public class HoverRing : MonoBehaviour
{
    private const int Segments = 96;
    private const float LineWidth = 0.18f;
    private static readonly Color RingColor = new(0.35f, 0.95f, 1f, 0.95f);
    private static HoverRing? _instance;
    private LineRenderer? _line;
    private float _hideAt;
    private Vector3 _lastCenter;
    private float _lastRadius = -1f;
    private bool _built;

    private static HoverRing Instance
    {
        get
        {
            if (_instance != null)
            {
                return _instance;
            }

            var go = new GameObject("SignsHoverRing");
            Object.DontDestroyOnLoad(go);
            _instance = go.AddComponent<HoverRing>();
            return _instance;
        }
    }

    public static void Show(Vector3 center, float radius)
    {
        if (radius <= 0f)
        {
            return;
        }

        try
        {
            Instance.ShowInternal(center, radius);
        }
        catch (Exception ex)
        {
            SignsPlugin.Instance.Logger.LogError(ex);
        }
    }

    private void Awake()
    {
        _line = gameObject.AddComponent<LineRenderer>();
        var shader = Shader.Find("Sprites/Default")
                     ?? Shader.Find("Unlit/Color")
                     ?? Shader.Find("GUI/Text Shader")
                     ?? Shader.Find("Standard");
        if (shader != null)
        {
            _line.material = new Material(shader) { color = RingColor };
        }

        _line.useWorldSpace = true;
        _line.loop = true;
        _line.positionCount = Segments;
        _line.startWidth = LineWidth;
        _line.endWidth = LineWidth;
        _line.startColor = RingColor;
        _line.endColor = RingColor;
        _line.numCapVertices = 2;
        _line.numCornerVertices = 2;
        _line.shadowCastingMode = ShadowCastingMode.Off;
        _line.receiveShadows = false;
        _line.alignment = LineAlignment.View;
        _line.textureMode = LineTextureMode.Stretch;
        _line.enabled = false;
    }

    private void Update()
    {
        if (_line != null && _line.enabled && Time.time > _hideAt)
        {
            _line.enabled = false;
        }
    }

    private void ShowInternal(Vector3 center, float radius)
    {
        if (_line == null)
        {
            return;
        }

        if (!_built || (center - _lastCenter).sqrMagnitude > 0.0001f || Mathf.Abs(radius - _lastRadius) > 0.001f)
        {
            Build(center, radius);
            _lastCenter = center;
            _lastRadius = radius;
            _built = true;
            SignsPlugin.Instance.Logger.LogDebug($"HoverRing: center={center} radius={radius} shader={_line?.material?.shader?.name}");
        }

        _line!.enabled = true;
        _hideAt = Time.time + 0.35f;
    }

    private void Build(Vector3 center, float radius)
    {
        if (_line == null)
        {
            return;
        }

        var groundY = GroundY(center);
        for (var i = 0; i < Segments; i++)
        {
            var angle = i / (float)Segments * Mathf.PI * 2f;
            var x = center.x + Mathf.Cos(angle) * radius;
            var z = center.z + Mathf.Sin(angle) * radius;
            _line.SetPosition(i, new Vector3(x, groundY, z));
        }
    }

    private static float GroundY(Vector3 center)
    {
        var probe = new Vector3(center.x, center.y - 0.1f, center.z);
        if (Physics.Raycast(probe, Vector3.down, out var hit, 100f, ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.point.y + 0.06f;
        }

        if (Heightmap.GetHeight(center, out var height))
        {
            return height + 0.06f;
        }

        return center.y;
    }
}
