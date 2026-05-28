using UnityEngine;

/// <summary>
/// Coloca o rig VR em <c>Environment/Start_Area</c> (cena ou FBX importado).
/// Não exige ficheiro <c>training_room.fbx</c> se a hierarquia já estiver na cena.
/// </summary>
public static class TrainingRoomSpawn
{
    public const float EyeHeightMeters = 1.62f;

    /// <summary>Fallback se <c>Start_Area</c> não existir na cena.</summary>
    public static readonly Vector3 FallbackEyePosition = new(0f, EyeHeightMeters, -1.15f);

    public const string StartAreaName = "Start_Area";
    public const string EnvironmentName = "Environment";

    /// <summary>Caminho opcional para importar sala a partir do Blender.</summary>
    public const string DefaultFbxAssetPath = "Assets/ImportedModels/training_room.fbx";

    public static Transform FindStartArea() => FindTransformByName(StartAreaName);

    public static bool HasStartAreaInScene() => FindStartArea() != null;

    public static void ApplyToPlayerRig(Transform xrOrigin)
    {
        if (xrOrigin == null)
            return;

        var (position, rotation) = ResolveSpawnPose();
        xrOrigin.SetPositionAndRotation(position, rotation);
    }

    public static Transform FindNamedTransform(string objectName) => FindTransformByName(objectName);

    public static (Vector3 position, Quaternion rotation) ResolveSpawnPose()
    {
        if (FinanceiroSpawn.IsActiveScenario())
            return FinanceiroSpawn.ResolveSpawnPose();

        if (ServirSpawn.IsActiveScenario())
            return ServirSpawn.ResolveSpawnPose();

        var start = FindTransformByName(StartAreaName);
        if (start == null)
            return (FallbackEyePosition, Quaternion.identity);

        var position = start.position;
        position.y = EyeHeightMeters;

        var lookTarget = FindLookTarget(position);
        var forward = lookTarget - position;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.0001f)
            return (position, Quaternion.identity);

        return (position, Quaternion.LookRotation(forward.normalized, Vector3.up));
    }

    static Vector3 FindLookTarget(Vector3 eyePosition)
    {
        var sportsCar = FindTransformByName(MaasAreaShowcaseBuilder.FocusRootName);
        if (sportsCar != null)
        {
            var target = sportsCar.position;
            target.y = eyePosition.y;
            return target;
        }

        var cube = FindTransformByName("Interactable_Cube");
        var sphere = FindTransformByName("Interactable_Sphere");
        var cylinder = FindTransformByName("Interactable_Cylinder");

        if (cube != null && sphere != null && cylinder != null)
        {
            var center = (cube.position + sphere.position + cylinder.position) / 3f;
            center.y = eyePosition.y;
            return center;
        }

        return new Vector3(0f, eyePosition.y, 1.35f);
    }

    static Transform FindTransformByName(string objectName)
    {
        var env = GameObject.Find(EnvironmentName);
        if (env != null)
        {
            foreach (var t in env.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == objectName)
                    return t;
            }
        }

        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include))
        {
            if (t.name == objectName)
                return t;
        }

        return null;
    }
}
