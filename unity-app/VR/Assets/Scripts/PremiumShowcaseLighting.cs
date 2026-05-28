using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Iluminação ambiente e pontos coloridos para o showcase (mobile-friendly).
/// </summary>
public static class PremiumShowcaseLighting
{
    public static void ApplyAmbient()
    {
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.28f, 0.38f, 0.55f);
        RenderSettings.ambientEquatorColor = new Color(0.18f, 0.22f, 0.32f);
        RenderSettings.ambientGroundColor = new Color(0.08f, 0.1f, 0.14f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.028f;
        RenderSettings.fogColor = new Color(0.12f, 0.16f, 0.26f);
    }

    /// <summary>Garante luz direcional + 3 pontos na cena (idempotente).</summary>
    public static void EnsureSceneLights(Transform environmentRoot)
    {
        var existing = GameObject.Find("PremiumShowcase_Lights");
        if (existing != null)
        {
            if (Application.isPlaying)
                Object.Destroy(existing);
            else
                Object.DestroyImmediate(existing);
        }

        var root = new GameObject("PremiumShowcase_Lights");
        if (environmentRoot != null)
            root.transform.SetParent(environmentRoot.parent, false);

        ConfigureDirectionalLight();
        CreatePoint(root.transform, "Light_Cyan", new Vector3(-1.2f, 2.4f, 1.2f), new Color(0.5f, 0.9f, 1f), 1.1f, 7f);
        CreatePoint(root.transform, "Light_Magenta", new Vector3(1.2f, 2.2f, 0.8f), new Color(0.85f, 0.45f, 1f), 0.95f, 7f);
        CreatePoint(root.transform, "Light_Warm", new Vector3(0f, 2.5f, -0.8f), new Color(1f, 0.75f, 0.45f), 0.85f, 6f);
    }

    static void ConfigureDirectionalLight()
    {
        Light dir = null;
        foreach (var l in Object.FindObjectsByType<Light>())
        {
            if (l.type == LightType.Directional)
            {
                dir = l;
                break;
            }
        }

        if (dir == null)
        {
            var go = new GameObject("Directional Light");
            dir = go.AddComponent<Light>();
            dir.type = LightType.Directional;
        }

        dir.color = new Color(1f, 0.96f, 0.9f);
        dir.intensity = 1.05f;
        dir.shadows = LightShadows.Soft;
        dir.transform.rotation = Quaternion.Euler(42f, -28f, 0f);
    }

    static void CreatePoint(Transform parent, string name, Vector3 pos, Color color, float intensity, float range)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        var light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
        light.shadows = LightShadows.None;
    }
}
