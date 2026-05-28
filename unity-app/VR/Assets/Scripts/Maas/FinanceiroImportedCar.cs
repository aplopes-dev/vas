using UnityEngine;

/// <summary>
/// Instancia o prefab do carro GLB (Resources) no foco do cenário Financeiro.
/// </summary>
public static class FinanceiroImportedCar
{
    public const string ImportedCarObjectName = "ImportedCar_Glb";

    const float DefaultTargetLength = 2.35f;

    public static bool TrySpawn(Transform focusRoot, out Vector3 gazeLocalCenter, out Vector3 gazeSize)
    {
        gazeLocalCenter = new Vector3(0f, 0.45f, 0f);
        gazeSize = new Vector3(1.6f, 0.75f, 2.6f);

        var prefab = Resources.Load<GameObject>(FinanceiroCarPlacement.ResourcesPrefabName);
        if (prefab == null)
            return false;

        var placement = FinanceiroCarPlacement.Load();
        var car = Object.Instantiate(prefab, focusRoot);
        car.name = ImportedCarObjectName;

        ApplyPlacement(car.transform, focusRoot, placement);
        FinanceiroGlbMaterials.EnsureCompatible(car);

        if (TryGetRendererBounds(car.transform, out var bounds))
        {
            gazeLocalCenter = focusRoot.InverseTransformPoint(bounds.center);
            gazeSize = bounds.size + new Vector3(0.12f, 0.08f, 0.12f);
        }
        else if (placement != null)
        {
            gazeLocalCenter = placement.gazeLocalCenter;
            gazeSize = placement.gazeSize;
        }

        return true;
    }

    static void ApplyPlacement(Transform car, Transform focusRoot, FinanceiroCarPlacement placement)
    {
        var targetLength = placement != null && placement.targetLengthMeters > 0.01f
            ? placement.targetLengthMeters
            : DefaultTargetLength;
        var scaleMul = placement != null ? placement.uniformScale : 1f;
        car.localRotation = Quaternion.identity;
        car.localScale = Vector3.one;
        car.localPosition = Vector3.zero;

        var euler = placement != null && placement.useManualOrientation
            ? placement.localEulerAngles
            : FinanceiroCarOrientation.ResolveLayFlatEuler(car);

        car.localRotation = Quaternion.Euler(euler);

        var horizontal = FinanceiroGlbBounds.GetHorizontalExtent(car);
        if (horizontal > 0.001f)
            car.localScale = Vector3.one * (targetLength / horizontal) * scaleMul;

        FinanceiroGlbBounds.CenterOnFloor(car, focusRoot);
    }

    static bool TryGetRendererBounds(Transform root, out Bounds bounds) =>
        FinanceiroGlbBounds.TryGetRendererBounds(root, out bounds);
}
