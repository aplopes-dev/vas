using UnityEngine;

/// <summary>
/// Corrige GLB exportados em pé (eixo Y = comprimento) para assentarem no chão Unity (Y = cima).
/// </summary>
public static class FinanceiroCarOrientation
{
    static readonly Vector3[] CandidateEuler =
    {
        new(-90f, 0f, 0f),
        new(90f, 0f, 0f),
        new(-90f, 180f, 0f),
        new(90f, 180f, 0f),
        new(-90f, 90f, 0f),
        new(-90f, -90f, 0f),
        new(0f, 0f, 0f),
        new(0f, 180f, 0f),
        new(0f, 90f, 0f),
        new(0f, -90f, 0f),
        new(0f, 0f, 90f),
        new(0f, 0f, -90f),
    };

    /// <summary>Escolhe rotação local para o carro ficar no chão, comprimento preferencialmente em Z.</summary>
    public static Vector3 ResolveLayFlatEuler(Transform car)
    {
        var bestEuler = new Vector3(-90f, 180f, 0f);
        var bestScore = float.NegativeInfinity;
        var savedRot = car.localRotation;
        var savedPos = car.localPosition;
        var savedScale = car.localScale;

        car.localScale = Vector3.one;
        car.localPosition = Vector3.zero;

        foreach (var euler in CandidateEuler)
        {
            car.localRotation = Quaternion.Euler(euler);
            if (!TryBounds(car, out var size))
                continue;

            var score = ScoreSize(size);
            if (score > bestScore)
            {
                bestScore = score;
                bestEuler = euler;
            }
        }

        car.localRotation = savedRot;
        car.localPosition = savedPos;
        car.localScale = savedScale;
        return bestEuler;
    }

    static float ScoreSize(Vector3 size)
    {
        var horizontal = Mathf.Max(size.x, size.z);
        var vertical = size.y;

        if (vertical >= horizontal)
            return -vertical * 20f;

        var heightRatio = vertical / Mathf.Max(horizontal, 0.001f);
        if (heightRatio > 0.72f)
            return horizontal - vertical * 8f;

        var lengthAlongZ = size.z >= size.x * 0.85f ? 1.2f : 0f;
        return horizontal * 3f - vertical + lengthAlongZ;
    }

    static bool TryBounds(Transform root, out Vector3 size)
    {
        size = default;
        var renderers = root.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            return false;

        var bounds = renderers[0].bounds;
        for (var i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        size = bounds.size;
        return size.sqrMagnitude > 0.0001f;
    }
}
