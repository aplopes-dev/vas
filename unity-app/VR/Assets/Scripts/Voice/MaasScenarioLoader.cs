using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Carrega ou troca o cenário MAAS (Bootstrap ou VR).
/// </summary>
public static class MaasScenarioLoader
{
    static bool _loading;

    public static bool IsLoading => _loading;

    public static void Load(ScenarioDefinition scenario)
    {
        if (scenario == null || string.IsNullOrEmpty(scenario.sceneName) || _loading)
            return;

        var active = SceneManager.GetActiveScene().name;
        if (AppSession.SelectedScenario == scenario &&
            active == scenario.sceneName &&
            active == AppSceneNames.MaasVrScene)
            return;

        AppSession.SelectedScenario = scenario;
        TrainingRoomRuntimeEnsure.ResetMaasBuildCacheForVoice();

        if (active == AppSceneNames.Bootstrap)
        {
            var flow = Object.FindAnyObjectByType<AppFlowController>();
            if (flow != null)
            {
                flow.LaunchScenarioFromVoice(scenario);
                return;
            }
        }

        _loading = true;
        AppShellOrientation.LeaveShellMode();
        SceneManager.LoadScene(scenario.sceneName);
        _loading = false;
    }
}
