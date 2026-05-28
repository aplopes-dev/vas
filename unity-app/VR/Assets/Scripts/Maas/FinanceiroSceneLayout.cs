using UnityEngine;

/// <summary>
/// Posiciona carro e casa: aproximação lateral em -X, carro entre rua e fachada.
/// </summary>
public static class FinanceiroSceneLayout
{
    /// <summary>Face da casa voltada para onde o jogador caminha (-X).</summary>
    public const float ApproachFromLocalX = -1f;

    public static Vector3 ResolveCarFocusPosition(Transform environmentRoot, bool hasHouseBounds, Bounds houseWorldBounds)
    {
        if (!hasHouseBounds || environmentRoot == null)
            return Vector3.zero;

        var placement = FinanceiroHousePlacement.Load();
        var gap = placement != null ? placement.carGapFromApproachFaceMeters : 0.85f;
        var carLength = FinanceiroCarPlacement.Load()?.targetLengthMeters ?? 2.35f;

        var x = houseWorldBounds.min.x - gap - carLength * 0.22f;
        var z = houseWorldBounds.center.z;
        return new Vector3(x, 0f, z);
    }

    public static void BuildStartPadUnderFocus(Transform focusRoot, Color accent)
    {
        if (focusRoot == null)
            return;

        MaasShowcasePrimitives.BuildStartPad(
            focusRoot,
            accent,
            FinanceiroSpawn.ResolveStartPadLocal());
    }
}
