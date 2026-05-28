using UnityEngine;

/// <summary>
/// Spawn VR no cenário GLB do Servir.
/// </summary>
public static class ServirSpawn
{
    public static bool IsActiveScenario()
    {
        var scenario = AppSession.SelectedScenario;
        return scenario != null && scenario.scenarioId == "maas_servir";
    }

    public static (Vector3 position, Quaternion rotation) ResolveSpawnPose()
    {
        var start = TrainingRoomSpawn.FindStartArea();
        if (start == null)
            return (TrainingRoomSpawn.FallbackEyePosition, Quaternion.identity);

        var position = start.position;
        position.y = TrainingRoomSpawn.EyeHeightMeters;

        var look = ResolveLookTarget(position);
        var forward = look - position;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.0001f)
            return (position, Quaternion.identity);

        return (position, Quaternion.LookRotation(forward.normalized, Vector3.up));
    }

    static Vector3 ResolveLookTarget(Vector3 eyePosition)
    {
        var focus = TrainingRoomSpawn.FindNamedTransform(MaasAreaShowcaseBuilder.FocusRootName);
        if (focus != null)
        {
            var target = focus.position;
            target.y = eyePosition.y;
            return target;
        }

        var env = TrainingRoomSpawn.FindNamedTransform(TrainingRoomSpawn.EnvironmentName);
        if (env != null && ServirImportedCity.TryFindWorldBounds(env, out var bounds))
        {
            var center = bounds.center;
            center.y = eyePosition.y;
            return center;
        }

        return new Vector3(0f, eyePosition.y, MaasShowcasePrimitives.FocusZ);
    }
}
