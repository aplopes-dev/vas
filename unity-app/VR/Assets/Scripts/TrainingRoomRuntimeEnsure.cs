using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Garante geometria visível em <c>Environment</c> no dispositivo (FBX em falta / prefab partido).
/// </summary>
public static class TrainingRoomRuntimeEnsure
{
    static string _lastBuiltMaasAreaId;

    public static void ResetMaasBuildCacheForVoice() => _lastBuiltMaasAreaId = null;

    public static void EnsureVisibleEnvironment()
    {
        var env = GameObject.Find(TrainingRoomSpawn.EnvironmentName);
        if (env == null)
            return;

        var areaId = ResolveMaasAreaId();
        if (areaId != null)
        {
            // MaasVrScene vem com preview no Editor (ex.: Financeiro) — sempre reconstruir para a área da sessão.
            if (_lastBuiltMaasAreaId == areaId &&
                MaasAreaShowcaseBuilder.CountMeshRenderersUnder(env.transform) >=
                MaasShowcasePrimitives.MinVisibleMeshCount)
                return;

            MaasAreaShowcaseBuilder.RebuildUnder(env.transform, areaId);
            _lastBuiltMaasAreaId = areaId;
            if (areaId == "maas_financeiro")
                FinanceiroShowroomLighting.EnsureSceneLights(env.transform);
            else if (areaId == "maas_servir")
                ServirCityLighting.EnsureSceneLights(env.transform);
            else
                PremiumShowcaseLighting.EnsureSceneLights(env.transform);
            return;
        }

        if (PremiumShowcaseBuilder.CountMeshRenderersUnder(env.transform) >= PremiumShowcaseBuilder.MinVisibleMeshCount)
            return;

        PremiumShowcaseBuilder.RebuildUnder(env.transform);
        PremiumShowcaseLighting.EnsureSceneLights(env.transform);
    }

    static string ResolveMaasAreaId()
    {
        var fromSession = MaasAreaShowcaseBuilder.ResolveActiveAreaId();
        if (fromSession != null)
            return fromSession;

        var scene = SceneManager.GetActiveScene().name;
        if (scene == "FinanceiroScene")
            return "maas_financeiro";

        return null;
    }

    [RuntimeInitializeOnLoadMethod]
    static void RegisterMaasSceneHooks()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    static void OnSceneUnloaded(Scene scene)
    {
        if (scene.name == AppSceneNames.MaasVrScene || scene.name == "FinanceiroScene")
            _lastBuiltMaasAreaId = null;
    }
}
