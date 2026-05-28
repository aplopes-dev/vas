using UnityEngine;

/// <summary>
/// Instancia o GLB da cidade (Resources) como cenário completo do Servir.
/// </summary>
public static class ServirImportedCity
{
    public const string ImportedCityObjectName = "ImportedCity_Glb";

    const float DefaultTargetHorizontal = 72f;

    public static bool TrySpawn(Transform environmentRoot, out Bounds worldBounds)
    {
        worldBounds = default;
        if (environmentRoot == null)
            return false;

        var prefab = Resources.Load<GameObject>(ServirCityPlacement.ResourcesPrefabName);
        if (prefab == null)
            return false;

        var placement = ServirCityPlacement.Load();
        var city = Object.Instantiate(prefab, environmentRoot);
        city.name = ImportedCityObjectName;

        ApplyPlacement(city.transform, environmentRoot, placement);
        FinanceiroGlbMaterials.EnsureCompatible(city);

        return FinanceiroGlbBounds.TryGetRendererBounds(city.transform, out worldBounds);
    }

    public static bool TryFindWorldBounds(Transform environmentRoot, out Bounds worldBounds)
    {
        worldBounds = default;
        if (environmentRoot == null)
            return false;

        var city = environmentRoot.Find(ImportedCityObjectName);
        if (city == null)
            return false;

        return FinanceiroGlbBounds.TryGetRendererBounds(city.transform, out worldBounds);
    }

    static void ApplyPlacement(Transform city, Transform environmentRoot, ServirCityPlacement placement)
    {
        var target = placement != null && placement.targetHorizontalMeters > 0.01f
            ? placement.targetHorizontalMeters
            : DefaultTargetHorizontal;
        var scaleMul = placement != null ? placement.uniformScale : 1f;

        city.localRotation = Quaternion.identity;
        city.localScale = Vector3.one;
        city.localPosition = Vector3.zero;

        var euler = placement != null && placement.useManualOrientation
            ? placement.localEulerAngles
            : FinanceiroCarOrientation.ResolveLayFlatEuler(city);

        if (placement != null)
            euler.y += placement.additionalYawDegrees;

        city.localRotation = Quaternion.Euler(euler);

        var horizontal = FinanceiroGlbBounds.GetHorizontalExtent(city);
        if (horizontal > 0.001f)
            city.localScale = Vector3.one * (target / horizontal) * scaleMul;

        FinanceiroGlbBounds.CenterOnFloor(city, environmentRoot);
    }
}
