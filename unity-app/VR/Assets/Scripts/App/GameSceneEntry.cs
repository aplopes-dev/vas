using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Ponto de entrada da cena VR: valida sessão ou infere cenário pelo nome da cena (play direto no Editor).
/// </summary>
public class GameSceneEntry : MonoBehaviour
{
    const string CatalogAssetPath = "Assets/AppData/ScenarioCatalog.asset";

    [SerializeField]
    ScenarioCatalog scenarioCatalog;

    public ScenarioCatalog ScenarioCatalog => ResolveCatalog();

    [SerializeField]
    bool logSessionOnStart = true;

    [SerializeField]
    bool inferScenarioFromActiveSceneWhenSessionEmpty = true;

    void Start()
    {
        if (GetComponent<CardboardRuntime>() == null && FindAnyObjectByType<CardboardRuntime>() == null)
            Debug.LogWarning("[GameSceneEntry] CardboardRuntime em falta na cena VR.");

        if (inferScenarioFromActiveSceneWhenSessionEmpty)
            TryInferScenarioFromActiveScene();

        if (!logSessionOnStart)
            return;

        var scenario = AppSession.SelectedScenario;
        if (scenario == null)
        {
            var sceneName = SceneManager.GetActiveScene().name;
            Debug.LogWarning(
                $"[GameSceneEntry] Nenhum cenário em AppSession (iniciou em '{sceneName}' sem passar pelo Bootstrap?).");
            return;
        }

        Debug.Log($"[GameSceneEntry] VR: {scenario.displayName} ({scenario.scenarioId}) — {AppSession.UserDisplayName}");
    }

    void TryInferScenarioFromActiveScene()
    {
        if (AppSession.SelectedScenario != null)
            return;

        var catalog = ResolveCatalog();
        if (catalog?.scenarios == null)
            return;

        var activeScene = SceneManager.GetActiveScene().name;
        ScenarioDefinition match = null;
        foreach (var scenario in catalog.scenarios)
        {
            if (scenario == null || scenario.sceneName != activeScene)
                continue;

            match = scenario;
        }

        if (match == null)
            return;

        // MaasVrScene é partilhada por todos os cards MAAS — só inferir se houver um único cenário na cena.
        if (activeScene == AppSceneNames.MaasVrScene)
            return;

        ApplyPlayDirectSession(match);
        if (logSessionOnStart)
            Debug.Log($"[GameSceneEntry] Cenário inferido para '{activeScene}': {match.displayName}");
    }

    ScenarioCatalog ResolveCatalog()
    {
        if (scenarioCatalog != null)
            return scenarioCatalog;

#if UNITY_EDITOR
        scenarioCatalog = UnityEditor.AssetDatabase.LoadAssetAtPath<ScenarioCatalog>(CatalogAssetPath);
#endif
        return scenarioCatalog;
    }

    static void ApplyPlayDirectSession(ScenarioDefinition scenario)
    {
        AppSession.SelectedScenario = scenario;

        if (!string.IsNullOrEmpty(AppSession.UserEmail))
            return;

        AppSession.UserEmail = "dev@vr.app";
        AppSession.UserDisplayName = "Dev";
    }
}
