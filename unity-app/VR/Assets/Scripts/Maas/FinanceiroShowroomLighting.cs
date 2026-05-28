using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Iluminação neutra tipo showroom para o GLB do Financeiro (menos névoa, luz no carro).
/// </summary>
public static class FinanceiroShowroomLighting
{
    const string LightsRootName = "FinanceiroShowroom_Lights";

    public static void ApplyAmbient()
    {
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.42f, 0.46f, 0.52f);
        RenderSettings.ambientEquatorColor = new Color(0.28f, 0.3f, 0.34f);
        RenderSettings.ambientGroundColor = new Color(0.14f, 0.15f, 0.17f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.009f;
        RenderSettings.fogColor = new Color(0.2f, 0.22f, 0.28f);
    }

    public static void EnsureSceneLights(Transform environmentRoot)
    {
        ApplyAmbient();

        var existing = GameObject.Find(LightsRootName);
        if (existing != null)
        {
            if (Application.isPlaying)
                Object.Destroy(existing);
            else
                Object.DestroyImmediate(existing);
        }

        var premium = GameObject.Find("PremiumShowcase_Lights");
        if (premium != null)
        {
            if (Application.isPlaying)
                Object.Destroy(premium);
            else
                Object.DestroyImmediate(premium);
        }

        var root = new GameObject(LightsRootName);
        if (environmentRoot != null)
            root.transform.SetParent(environmentRoot.parent, false);

        ConfigureKeyDirectional();
        CreateSpot(root.transform, "Key_Left", new Vector3(-2.6f, 3.4f, 1.8f), new Vector3(18f, 42f, 0f),
            new Color(1f, 0.98f, 0.95f), 2.8f, 14f);
        CreateSpot(root.transform, "Key_Right", new Vector3(2.6f, 3.2f, -1.2f), new Vector3(22f, -38f, 0f),
            new Color(0.95f, 0.97f, 1f), 2.2f, 14f);
        CreatePoint(root.transform, "Fill_Rear", new Vector3(0f, 2.6f, -3.8f),
            new Color(0.75f, 0.82f, 1f), 0.55f, 10f);
        CreatePoint(root.transform, "Bounce_Floor", new Vector3(0f, 0.35f, 2.2f),
            new Color(1f, 0.92f, 0.82f), 0.35f, 6f);
    }

    static void ConfigureKeyDirectional()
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

        dir.color = new Color(1f, 0.97f, 0.92f);
        dir.intensity = 1.25f;
        dir.shadows = LightShadows.Soft;
        dir.shadowStrength = 0.72f;
        dir.transform.rotation = Quaternion.Euler(38f, -18f, 0f);
    }

    static void CreateSpot(Transform parent, string name, Vector3 pos, Vector3 euler, Color color, float intensity, float range)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.rotation = Quaternion.Euler(euler);
        var light = go.AddComponent<Light>();
        light.type = LightType.Spot;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
        light.spotAngle = 52f;
        light.innerSpotAngle = 28f;
        light.shadows = LightShadows.None;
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
