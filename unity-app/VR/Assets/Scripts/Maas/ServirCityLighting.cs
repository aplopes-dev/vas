using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Iluminação exterior para o cenário urbano do Servir.
/// </summary>
public static class ServirCityLighting
{
    const string LightsRootName = "ServirCity_Lights";

    public static void ApplyAmbient()
    {
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.55f, 0.62f, 0.78f);
        RenderSettings.ambientEquatorColor = new Color(0.38f, 0.4f, 0.45f);
        RenderSettings.ambientGroundColor = new Color(0.18f, 0.19f, 0.22f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.006f;
        RenderSettings.fogColor = new Color(0.45f, 0.52f, 0.65f);
    }

    public static void EnsureSceneLights(Transform environmentRoot)
    {
        ApplyAmbient();

        DestroyIfExists("ServirCity_Lights");
        DestroyIfExists("PremiumShowcase_Lights");
        DestroyIfExists("FinanceiroShowroom_Lights");

        var root = new GameObject(LightsRootName);
        if (environmentRoot != null)
            root.transform.SetParent(environmentRoot.parent, false);

        ConfigureDirectional();
    }

    static void DestroyIfExists(string name)
    {
        var existing = GameObject.Find(name);
        if (existing == null)
            return;

        if (Application.isPlaying)
            Object.Destroy(existing);
        else
            Object.DestroyImmediate(existing);
    }

    static void ConfigureDirectional()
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

        dir.color = new Color(1f, 0.96f, 0.88f);
        dir.intensity = 1.15f;
        dir.shadows = LightShadows.Soft;
        dir.shadowStrength = 0.65f;
        dir.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
    }
}
