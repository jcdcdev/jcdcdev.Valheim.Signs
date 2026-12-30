using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace jcdcdev.Valheim.Signs;

public class HoverTargets : MonoBehaviour
{
    private const int Segments = 48;
    private const float BaseWidth = 0.12f;
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly Color RingColor = new(1f, 0.78f, 0.2f, 0.95f);
    private static readonly Color GlowColor = new(1f, 0.78f, 0.2f, 1f);
    private static HoverTargets? _instance;
    private readonly List<LineRenderer> _rings = new();
    private readonly List<Light> _lights = new();
    private readonly List<Component> _targets = new();
    private Material? _material;
    private float _hideAt;
    private int _activeRings;

    private static HoverTargets Instance
    {
        get
        {
            if (_instance != null)
            {
                return _instance;
            }

            var go = new GameObject("SignsHoverTargets");
            Object.DontDestroyOnLoad(go);
            _instance = go.AddComponent<HoverTargets>();
            return _instance;
        }
    }

    public static void Show(IEnumerable<Component>? targets)
    {
        try
        {
            Instance.ShowInternal(targets?.Where(x => x != null).ToList() ?? new List<Component>());
        }
        catch (Exception ex)
        {
            SignsPlugin.Instance.Logger.LogError(ex);
        }
    }

    private void Awake()
    {
        var shader = Shader.Find("Sprites/Default")
                     ?? Shader.Find("Unlit/Color")
                     ?? Shader.Find("GUI/Text Shader")
                     ?? Shader.Find("Standard");
        if (shader != null)
        {
            _material = new Material(shader) { color = Color.white };
        }
    }

    private void Update()
    {
        if (_activeRings == 0)
        {
            return;
        }

        if (Time.time > _hideAt)
        {
            HideAll();
            return;
        }

        var pulse = (Mathf.Sin(Time.time * 5f) + 1f) * 0.5f;
        var width = BaseWidth * (0.85f + 0.35f * pulse);
        var color = RingColor;
        color.a = 0.6f + 0.35f * pulse;
        for (var i = 0; i < _activeRings; i++)
        {
            var ring = _rings[i];
            ring.startWidth = width;
            ring.endWidth = width;
            ring.startColor = color;
            ring.endColor = color;
        }

        foreach (var light in _lights)
        {
            if (light != null && light.enabled)
            {
                light.intensity = 1.0f + 1.2f * pulse;
            }
        }

        if (MaterialMan.instance != null)
        {
            var glow = GlowColor * (0.05f + 0.2f * pulse);
            var tint = new Color(1f, 0.78f, 0.32f, 1f);
            foreach (var target in _targets)
            {
                if (target != null)
                {
                    MaterialMan.instance.SetValue(target.gameObject, ColorId, tint);
                    MaterialMan.instance.SetValue(target.gameObject, EmissionColorId, glow);
                }
            }
        }
    }

    private void ShowInternal(List<Component> targets)
    {
        if (targets.Count == 0)
        {
            HideAll();
            return;
        }

        if (!SameTargets(targets))
        {
            BuildRings(targets);
        }

        _hideAt = Time.time + 0.35f;
    }

    private bool SameTargets(List<Component> targets)
    {
        if (_targets.Count != targets.Count)
        {
            return false;
        }

        for (var i = 0; i < targets.Count; i++)
        {
            if (_targets[i] != targets[i])
            {
                return false;
            }
        }

        return true;
    }

    private void BuildRings(List<Component> targets)
    {
        ResetGlow(_targets);
        _targets.Clear();
        _targets.AddRange(targets);
        var count = Mathf.Min(targets.Count, 64);
        while (_rings.Count < count)
        {
            var go = new GameObject($"HoverTarget{_rings.Count}");
            go.transform.SetParent(transform, false);
            var line = go.AddComponent<LineRenderer>();
            ConfigureLine(line);
            _rings.Add(line);
        }

        while (_lights.Count < count)
        {
            var go = new GameObject($"HoverTargetLight{_lights.Count}");
            go.transform.SetParent(transform, false);
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = RingColor;
            light.shadows = LightShadows.None;
            light.range = 4f;
            light.enabled = false;
            _lights.Add(light);
        }

        for (var i = 0; i < count; i++)
        {
            var line = _rings[i];
            var target = targets[i];
            if (target == null)
            {
                line.enabled = false;
                if (_lights[i] != null)
                {
                    _lights[i].enabled = false;
                }
                continue;
            }

            var bounds = TargetBounds(target);
            var extent = Mathf.Max(bounds.extents.x, bounds.extents.y, bounds.extents.z);
            var radius = Mathf.Max(bounds.extents.x, bounds.extents.z) * 1.15f + 0.15f;
            var center = new Vector3(bounds.center.x, bounds.min.y + 0.08f, bounds.center.z);
            BuildRing(line, center, radius);
            line.enabled = true;
            if (_lights[i] != null)
            {
                _lights[i].transform.position = bounds.center;
                _lights[i].range = Mathf.Max(3.5f, extent * 3.5f + 1.5f);
                _lights[i].enabled = true;
            }
        }

        for (var i = count; i < _rings.Count; i++)
        {
            _rings[i].enabled = false;
        }

        for (var i = count; i < _lights.Count; i++)
        {
            if (_lights[i] != null)
            {
                _lights[i].enabled = false;
            }
        }

        _activeRings = count;
    }

    private void ConfigureLine(LineRenderer line)
    {
        line.useWorldSpace = true;
        line.loop = true;
        line.positionCount = Segments;
        line.startWidth = BaseWidth;
        line.endWidth = BaseWidth;
        line.startColor = RingColor;
        line.endColor = RingColor;
        line.numCapVertices = 2;
        line.numCornerVertices = 2;
        line.shadowCastingMode = ShadowCastingMode.Off;
        line.receiveShadows = false;
        line.alignment = LineAlignment.View;
        line.textureMode = LineTextureMode.Stretch;
        if (_material != null)
        {
            line.material = _material;
        }
        line.enabled = false;
    }

    private static Bounds TargetBounds(Component target)
    {
        var renderers = target.GetComponentsInChildren<Renderer>()
            .Where(x => x != null && x is not ParticleSystemRenderer && x is not LineRenderer && x is not TrailRenderer)
            .ToList();
        if (renderers.Count == 0)
        {
            return new Bounds(target.transform.position, Vector3.one);
        }

        var bounds = renderers[0].bounds;
        for (var i = 1; i < renderers.Count; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        return bounds;
    }

    private static void BuildRing(LineRenderer line, Vector3 center, float radius)
    {
        for (var i = 0; i < Segments; i++)
        {
            var angle = i / (float)Segments * Mathf.PI * 2f;
            var x = center.x + Mathf.Cos(angle) * radius;
            var z = center.z + Mathf.Sin(angle) * radius;
            line.SetPosition(i, new Vector3(x, center.y, z));
        }
    }

    private void HideAll()
    {
        ResetGlow(_targets);
        foreach (var ring in _rings)
        {
            if (ring != null)
            {
                ring.enabled = false;
            }
        }

        foreach (var light in _lights)
        {
            if (light != null)
            {
                light.enabled = false;
            }
        }

        _activeRings = 0;
        _targets.Clear();
    }

    private static void ResetGlow(List<Component> targets)
    {
        if (MaterialMan.instance == null)
        {
            return;
        }

        foreach (var target in targets)
        {
            if (target != null)
            {
                MaterialMan.instance.ResetValue(target.gameObject, ColorId);
                MaterialMan.instance.ResetValue(target.gameObject, EmissionColorId);
            }
        }
    }
}
