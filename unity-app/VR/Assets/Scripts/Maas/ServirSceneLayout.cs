using UnityEngine;

/// <summary>
/// Spawn e foco no cenário GLB do Servir (New York City).
/// </summary>
public static class ServirSceneLayout
{
    public static Vector3 ResolveFocusPosition(Bounds cityBounds, bool hasCity)
    {
        if (!hasCity)
            return new Vector3(0f, 0f, MaasShowcasePrimitives.FocusZ);

        return new Vector3(cityBounds.center.x, 0f, cityBounds.center.z);
    }

    public static void BuildStartPad(Transform environmentRoot, Color accent, Bounds cityBounds, bool hasCity)
    {
        var local = ResolveStartPadLocal(cityBounds, hasCity);
        MaasShowcasePrimitives.BuildStartPad(environmentRoot, accent, local);
    }

    public static Vector3 ResolveStartPadLocal(Bounds cityBounds, bool hasCity)
    {
        if (!hasCity)
            return new Vector3(0f, MaasShowcasePrimitives.FloorY + 0.006f, MaasShowcasePrimitives.StartZ);

        var placement = ServirCityPlacement.Load();
        var ox = placement != null ? placement.spawnOffsetFromCenterX : -18f;
        var oz = placement != null ? placement.spawnOffsetFromCenterZ : 6f;

        return new Vector3(
            cityBounds.center.x + ox,
            MaasShowcasePrimitives.FloorY + 0.006f,
            cityBounds.center.z + oz);
    }

    public static void ResolveGazeFromCity(Transform focusRoot, Bounds cityBounds, out Vector3 localCenter, out Vector3 size)
    {
        var placement = ServirCityPlacement.Load();
        size = placement != null ? placement.gazeSize : new Vector3(12f, 8f, 12f);

        localCenter = focusRoot != null
            ? focusRoot.InverseTransformPoint(cityBounds.center)
            : cityBounds.center;

        var s = cityBounds.size;
        size = new Vector3(
            Mathf.Max(s.x * 0.35f, size.x),
            Mathf.Max(s.y * 0.25f, size.y),
            Mathf.Max(s.z * 0.35f, size.z));
    }
}
