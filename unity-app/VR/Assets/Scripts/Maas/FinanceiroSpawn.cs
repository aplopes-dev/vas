using UnityEngine;

/// <summary>
/// Spawn e percurso lateral no cenário Financeiro (GLB).
/// Coordenadas locais ao <see cref="MaasAreaShowcaseBuilder.FocusRootName"/> (carro ~180° no Y).
/// </summary>
public static class FinanceiroSpawn
{
    /// <summary>Spawn distante ao lado do carro (porta do condutor).</summary>
    public const float FarSpawnLocalX = -6.1f;
    public const float FarSpawnLocalZ = 0.2f;

    /// <summary>Paragem junto à porta antes de entrar.</summary>
    public const float ApproachStopLocalX = -1.55f;
    public const float ApproachStopLocalZ = 0f;

    /// <summary>Interior — ligeiro avanço em X/Z a partir da porta.</summary>
    public const float EnterCarLocalX = 0.02f;
    public const float EnterCarLocalZ = -0.1f;

    /// <summary>Altura dos olhos ao caminhar ao lado (GLB pequeno — abaixo do 1,62 m padrão).</summary>
    public const float DefaultApproachEyeHeight = 1.22f;

    /// <summary>Altura sentado / dentro do habitáculo.</summary>
    public const float DefaultEnterEyeHeight = 0.88f;

    /// <summary>Ponto no flanco do carro para o olhar durante a caminhada.</summary>
    public const float LookFlankLocalX = -0.75f;
    public const float LookFlankLocalY = 0.32f;
    public const float LookFlankLocalZ = 0.05f;

    public static bool IsActiveScenario()
    {
        var scenario = AppSession.SelectedScenario;
        return scenario != null && scenario.scenarioId == "maas_financeiro";
    }

    public static Vector3 ResolveStartPadLocal() =>
        new(FarSpawnLocalX, MaasShowcasePrimitives.FloorY + 0.006f, FarSpawnLocalZ);

    public static float ResolveApproachEyeHeight()
    {
        if (!TryGetImportedCarBounds(out var bounds))
            return DefaultApproachEyeHeight;

        var h = bounds.size.y;
        if (h < 0.2f)
            return DefaultApproachEyeHeight;

        var eye = Mathf.Clamp(bounds.min.y + h * 0.48f + 0.05f, 0.95f, 1.32f);
        return Mathf.Min(eye, bounds.max.y - 0.22f);
    }

    public static float ResolveEnterEyeHeight()
    {
        if (!TryGetImportedCarBounds(out var bounds))
            return DefaultEnterEyeHeight;

        var h = bounds.size.y;
        if (h < 0.2f)
            return DefaultEnterEyeHeight;

        return Mathf.Clamp(bounds.min.y + h * 0.34f, 0.78f, bounds.max.y - 0.16f);
    }

    public static (Vector3 position, Quaternion rotation) ResolveSpawnPose()
    {
        var eyeY = ResolveApproachEyeHeight();
        var position = ResolveSpawnWorld(eyeY);
        var look = ResolveWalkLookPoint(eyeY);
        var forward = look - position;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.0001f)
            return (position, Quaternion.identity);

        return (position, Quaternion.LookRotation(forward.normalized, Vector3.up));
    }

    public static Vector3 ResolveSpawnWorld(float eyeY) =>
        ToWorldAtEyeHeight(FarSpawnLocalX, FarSpawnLocalZ, eyeY);

    public static Vector3 ResolveApproachStop(float eyeY) =>
        ToWorldAtEyeHeight(ApproachStopLocalX, ApproachStopLocalZ, eyeY);

    public static Vector3 ResolveWalkLookPoint(float eyeY)
    {
        var focus = FindFocus();
        if (focus != null)
        {
            var p = focus.TransformPoint(LookFlankLocalX, LookFlankLocalY, LookFlankLocalZ);
            p.y = Mathf.Min(p.y, eyeY - 0.08f);
            return p;
        }

        return new Vector3(LookFlankLocalX, LookFlankLocalY, LookFlankLocalZ);
    }

    public static Vector3 ResolveHouseLookPoint(float eyeY)
    {
        var env = TrainingRoomSpawn.FindNamedTransform(TrainingRoomSpawn.EnvironmentName);
        if (env != null && FinanceiroImportedHouse.TryFindWorldBounds(env, out var houseBounds))
        {
            var p = new Vector3(houseBounds.center.x, eyeY, houseBounds.center.z);
            return p;
        }

        return ResolveWalkLookPoint(eyeY);
    }

    public static Vector3 ResolveCarWorldPoint(float eyeY)
    {
        var focus = FindFocus();
        if (focus != null)
        {
            var p = focus.position;
            p.y = eyeY;
            return p;
        }

        return new Vector3(0f, eyeY, 0f);
    }

    static Transform FindFocus() =>
        TrainingRoomSpawn.FindNamedTransform(MaasAreaShowcaseBuilder.FocusRootName);

    static Vector3 ToWorldAtEyeHeight(float localX, float localZ, float eyeY)
    {
        var p = ResolveHorizontalPoint(localX, localZ);
        p.y = eyeY;
        return p;
    }

    public static Vector3 ResolveHorizontalPoint(float localX, float localZ)
    {
        var focus = FindFocus();
        return focus != null
            ? focus.TransformPoint(localX, 0f, localZ)
            : new Vector3(localX, 0f, localZ);
    }

    public static bool TryGetImportedCarTopY(out float roofY)
    {
        if (TryGetImportedCarBounds(out var bounds))
        {
            roofY = bounds.max.y;
            return true;
        }

        roofY = 0f;
        return false;
    }

    static bool TryGetImportedCarBounds(out Bounds bounds)
    {
        bounds = default;
        var focus = FindFocus();
        if (focus == null)
            return false;

        Transform car = null;
        foreach (Transform child in focus)
        {
            if (child.name == FinanceiroImportedCar.ImportedCarObjectName)
            {
                car = child;
                break;
            }
        }

        if (car == null)
            car = focus;

        var renderers = car.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            return false;

        bounds = renderers[0].bounds;
        for (var i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        return bounds.size.sqrMagnitude > 0.0001f;
    }
}
