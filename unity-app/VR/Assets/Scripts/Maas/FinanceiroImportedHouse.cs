using UnityEngine;

/// <summary>
/// Instancia a casa GLB (Resources) como cenário do Financeiro.
/// </summary>
public static class FinanceiroImportedHouse
{
    public const string ImportedHouseObjectName = "ImportedHouse_Glb";

    const float DefaultTargetHorizontal = 11f;

    public static bool TrySpawn(Transform environmentRoot, out Bounds worldBounds)
    {
        worldBounds = default;
        if (environmentRoot == null)
            return false;

        var prefab = Resources.Load<GameObject>(FinanceiroHousePlacement.ResourcesPrefabName);
        if (prefab == null)
            return false;

        var placement = FinanceiroHousePlacement.Load();
        var house = Object.Instantiate(prefab, environmentRoot);
        house.name = ImportedHouseObjectName;

        ApplyPlacement(house.transform, environmentRoot, placement);
        FinanceiroGlbMaterials.EnsureCompatible(house);

        return FinanceiroGlbBounds.TryGetRendererBounds(house.transform, out worldBounds);
    }

    public static bool TryFindWorldBounds(Transform environmentRoot, out Bounds worldBounds)
    {
        worldBounds = default;
        if (environmentRoot == null)
            return false;

        var house = environmentRoot.Find(ImportedHouseObjectName);
        if (house == null)
            return false;

        return FinanceiroGlbBounds.TryGetRendererBounds(house, out worldBounds);
    }

    static void ApplyPlacement(Transform house, Transform environmentRoot, FinanceiroHousePlacement placement)
    {
        var target = placement != null && placement.targetHorizontalMeters > 0.01f
            ? placement.targetHorizontalMeters
            : DefaultTargetHorizontal;
        var scaleMul = placement != null ? placement.uniformScale : 1f;

        house.localRotation = Quaternion.identity;
        house.localScale = Vector3.one;
        house.localPosition = Vector3.zero;

        var euler = placement != null && placement.useManualOrientation
            ? placement.localEulerAngles
            : FinanceiroCarOrientation.ResolveLayFlatEuler(house);

        if (placement != null)
            euler.y += placement.additionalYawDegrees;

        house.localRotation = Quaternion.Euler(euler);

        var horizontal = FinanceiroGlbBounds.GetHorizontalExtent(house);
        if (horizontal > 0.001f)
            house.localScale = Vector3.one * (target / horizontal) * scaleMul;

        FinanceiroGlbBounds.CenterOnFloor(house, environmentRoot);
    }
}
