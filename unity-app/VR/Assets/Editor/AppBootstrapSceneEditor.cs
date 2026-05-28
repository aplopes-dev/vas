#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

/// <summary>
/// Cria cena Bootstrap (splash/login/cenários) e regista-a antes de MainScene no build.
/// </summary>
public static class AppBootstrapSceneEditor
{
    const string BootstrapScenePath = "Assets/Scenes/Bootstrap.unity";
    const string MainScenePath = "Assets/Scenes/MainScene.unity";
    const string MaasVrScenePath = "Assets/Scenes/MaasVrScene.unity";
    const string CatalogPath = "Assets/AppData/ScenarioCatalog.asset";
    const string ScenarioPath = "Assets/AppData/Scenarios/TrainingRoom.asset";

    [MenuItem("Tools/VR/Add Game Scene Entry To Main Scene")]
    public static void AddGameSceneEntryToMain()
    {
        if (!EnsureEditorNotInPlayMode("Add Game Scene Entry To Main Scene"))
            return;

        if (!File.Exists(Path.Combine(Application.dataPath, "Scenes/MainScene.unity")))
        {
            Debug.LogWarning("[AppBootstrap] MainScene não existe. Execute Setup Mobile VR Scene primeiro.");
            return;
        }

        EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
        if (Object.FindAnyObjectByType<GameSceneEntry>() != null)
        {
            Debug.Log("[AppBootstrap] GameSceneEntry já existe na MainScene.");
            return;
        }

        var go = new GameObject("GameSceneEntry");
        var entry = go.AddComponent<GameSceneEntry>();
        var catalog = AssetDatabase.LoadAssetAtPath<ScenarioCatalog>("Assets/AppData/ScenarioCatalog.asset");
        if (catalog != null)
        {
            var entrySo = new SerializedObject(entry);
            entrySo.FindProperty("scenarioCatalog").objectReferenceValue = catalog;
            entrySo.ApplyModifiedPropertiesWithoutUndo();
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[AppBootstrap] GameSceneEntry adicionado à MainScene.");
    }

    [MenuItem("Tools/VR/Refresh App Bootstrap UI (Premium Layout)")]
    public static void RefreshAppBootstrapUi()
    {
        SetupAppBootstrap();
    }

    [MenuItem("Tools/VR/Setup App Bootstrap (Splash + Login)")]
    public static void SetupAppBootstrap()
    {
        if (!EnsureEditorNotInPlayMode("Setup App Bootstrap (Splash + Login)"))
            return;

        EnsureFolders();
        AppUIAssetsGenerator.EnsureGenerated();
        var catalog = MaasScenarioCatalogEditor.EnsureMaasCatalog();
        BuildBootstrapScene(catalog);
        EnsureBuildSettings();
        AssetDatabase.SaveAssets();
        Debug.Log("[AppBootstrap] Bootstrap premium pronto. Primeira cena: Bootstrap → MainScene.");
    }

    /// <summary>
    /// EditorSceneManager não permite criar/abrir cenas durante Play mode.
    /// </summary>
    static bool EnsureEditorNotInPlayMode(string menuLabel)
    {
        if (!EditorApplication.isPlaying && !EditorApplication.isPlayingOrWillChangePlaymode)
            return true;

        EditorUtility.DisplayDialog(
            "Modo Play ativo",
            $"Não é possível executar \"{menuLabel}\" durante o Play mode.\n\n" +
            "Clique em Stop na barra do editor e execute o menu novamente.",
            "OK");
        return false;
    }

    static void EnsureFolders()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");
        if (!AssetDatabase.IsValidFolder("Assets/AppData"))
            AssetDatabase.CreateFolder("Assets", "AppData");
        if (!AssetDatabase.IsValidFolder("Assets/AppData/Scenarios"))
            AssetDatabase.CreateFolder("Assets/AppData", "Scenarios");
    }

    static ScenarioDefinition EnsureDefaultScenario()
    {
        var existing = AssetDatabase.LoadAssetAtPath<ScenarioDefinition>(ScenarioPath);
        if (existing != null)
            return existing;

        var def = ScriptableObject.CreateInstance<ScenarioDefinition>();
        def.scenarioId = "training_room";
        def.displayName = "Sala de treino";
        def.description = "Experiência de gaze: cubo, esfera e cilindro.";
        def.sceneName = "MainScene";
        AssetDatabase.CreateAsset(def, ScenarioPath);
        return def;
    }

    static ScenarioCatalog EnsureCatalog(ScenarioDefinition scenario)
    {
        var catalog = AssetDatabase.LoadAssetAtPath<ScenarioCatalog>(CatalogPath);
        if (catalog == null)
        {
            catalog = ScriptableObject.CreateInstance<ScenarioCatalog>();
            AssetDatabase.CreateAsset(catalog, CatalogPath);
        }

        catalog.scenarios = new[] { scenario };
        EditorUtility.SetDirty(catalog);
        return catalog;
    }

    static void BuildBootstrapScene(ScenarioCatalog catalog)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
        es.AddComponent<InputSystemUIInputModule>();
#else
        es.AddComponent<StandaloneInputModule>();
#endif

        var canvasGo = new GameObject("AppCanvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0f;
        canvasGo.AddComponent<GraphicRaycaster>();
        canvasGo.AddComponent<AppShellOrientationGuard>();

        var root = new GameObject("Screens");
        root.transform.SetParent(canvasGo.transform, false);
        var rootRt = root.AddComponent<RectTransform>();
        Stretch(rootRt);

        AppBootstrapUIBuilder.BuildAll(root.transform, catalog, out _);

        EditorSceneManager.SaveScene(scene, BootstrapScenePath);
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static void EnsureBuildSettings()
    {
        var bootstrapGuid = AssetDatabase.AssetPathToGUID(BootstrapScenePath);
        var mainGuid = AssetDatabase.AssetPathToGUID(MainScenePath);

        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>
        {
            new(BootstrapScenePath, true),
            new(MainScenePath, true)
        };

        if (!string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(MaasVrScenePath)))
            scenes.Add(new EditorBuildSettingsScene(MaasVrScenePath, true));

        if (string.IsNullOrEmpty(bootstrapGuid))
            Debug.LogWarning("[AppBootstrap] Guarde Bootstrap.unity antes de build.");
        if (string.IsNullOrEmpty(mainGuid))
            Debug.LogWarning("[AppBootstrap] MainScene não encontrada.");

        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
#endif
