using UnityEngine;

/// <summary>
/// Bounds e assentamento no chão para GLBs do Financeiro (carro, casa).
/// </summary>
public static class FinanceiroGlbBounds
{
    public static bool TryGetRendererBounds(Transform root, out Bounds bounds)
    {
        bounds = default;
        var renderers = root.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            return false;

        bounds = renderers[0].bounds;
        for (var i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        return bounds.size.sqrMagnitude > 0.0001f;
    }

    public static float GetHorizontalExtent(Transform root)
    {
        if (!TryGetRendererBounds(root, out var bounds))
            return 1f;

        return Mathf.Max(bounds.size.x, bounds.size.z);
    }

    public static void CenterOnFloor(Transform model, Transform parent)
    {
        if (!TryGetRendererBounds(model, out var bounds))
        {
            model.localPosition = Vector3.zero;
            return;
        }

        var centerLocal = parent.InverseTransformPoint(bounds.center);
        var minLocal = parent.InverseTransformPoint(bounds.min);
        model.localPosition = new Vector3(-centerLocal.x, -minLocal.y, -centerLocal.z);
    }
}
