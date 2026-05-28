#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Cena VR única <see cref="AppSceneNames.MaasVrScene"/> — conteúdo muda conforme o card MAAS escolhido.
/// </summary>
public static class MaasVrSceneSetup
{
    const string ScenePath = "Assets/Scenes/MaasVrScene.unity";
    const string CatalogPath = "Assets/AppData/ScenarioCatalog.asset";

    [MenuItem("Tools/VR/Build MAAS VR Scene (All Areas)")]
    public static void BuildMaasVrSceneMenu() => BuildMaasVrScene("maas_financeiro");

    [MenuItem("Tools/VR/Build Financeiro Sports Car Scene")]
    public static void BuildFinanceiroLegacyMenu() => BuildMaasVrScene("maas_financeiro");

    public static void BuildMaasVrScene(string previewAreaId = "maas_financeiro")
    {
        OpenOrCreateScene();
        CleanupRoots();

        var env = new GameObject(TrainingRoomSpawn.EnvironmentName);
        Undo.RegisterCreatedObjectUndo(env, "Environment");
        MaasAreaShowcaseBuilder.RebuildUnder(env.transform, previewAreaId);
        PremiumShowcaseLighting.EnsureSceneLights(env.transform);

        var cam = VRCameraSceneRestore.RestoreMainCamera(alignSpawn: true);
        CardboardHeadTracking.EnsureOnMainCamera();

        var managers = new GameObject("Managers");
        Undo.RegisterCreatedObjectUndo(managers, "Managers");
        managers.AddComponent<CardboardRuntime>();
        var entry = managers.AddComponent<GameSceneEntry>();
        var catalog = AssetDatabase.LoadAssetAtPath<ScenarioCatalog>(CatalogPath);
        if (catalog != null)
        {
            var entrySo = new SerializedObject(entry);
            entrySo.FindProperty("scenarioCatalog").objectReferenceValue = catalog;
            entrySo.ApplyModifiedPropertiesWithoutUndo();
        }

        VrSessionExitEditor.EnsureVrSessionExit();

        var uiRoot = new GameObject("UI");
        Undo.RegisterCreatedObjectUndo(uiRoot, "UI");
        CreateMaasHud(uiRoot.transform, cam, GetAreaTitle(previewAreaId));

        WireGaze(cam.GetComponent<GazePointer>());
        UpdateAllScenariosAndBuildSettings();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log($"[MaasVrScene] Cena guardada. Todos os cards MAAS → {AppSceneNames.MaasVrScene} (pré-visualização: {previewAreaId}).");
    }

    static string GetAreaTitle(string areaId)
    {
        foreach (var area in MaasAreaDefinitions.All)
        {
            if (area.Id == areaId)
                return area.Title;
        }

        return "MAAS";
    }

    static void OpenOrCreateScene()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        var full = Path.Combine(Application.dataPath, "Scenes/MaasVrScene.unity");
        if (!File.Exists(full))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
        }
        else
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }
    }

    static void CleanupRoots()
    {
        foreach (var n in new[] { TrainingRoomSpawn.EnvironmentName, "Managers", "UI", "XROrigin" })
        {
            var go = GameObject.Find(n);
            if (go != null)
                Undo.DestroyObjectImmediate(go);
        }

        var mainCam = GameObject.FindGameObjectWithTag("MainCamera");
        if (mainCam != null && mainCam.transform.parent == null)
            Undo.DestroyObjectImmediate(mainCam);
    }

    static void CreateMaasHud(Transform uiParent, Camera cam, string areaTitle)
    {
        var canvasGo = new GameObject("WorldCanvas_Feedback");
        Undo.RegisterCreatedObjectUndo(canvasGo, "WorldCanvas");
        canvasGo.transform.SetParent(uiParent, false);

        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = cam;

        canvasGo.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 10f;
        canvasGo.AddComponent<GraphicRaycaster>();

        var rt = canvasGo.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(1100f, 420f);
        var spawn = TrainingRoomSpawn.ResolveSpawnPose();
        canvasGo.transform.position = spawn.position + spawn.rotation * new Vector3(0f, 0.15f, 0.85f);
        canvasGo.transform.rotation = spawn.rotation;
        canvasGo.transform.localScale = Vector3.one * 0.0035f;

        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var textGo = new GameObject("InstructionText");
        textGo.transform.SetParent(canvasGo.transform, false);
        var textRt = textGo.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = new Vector2(12f, 12f);
        textRt.offsetMax = new Vector2(-12f, -12f);
        var text = textGo.AddComponent<Text>();
        text.font = font;
        text.fontSize = 36;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.text = $"Área {areaTitle}\nOlhe para o objeto central (gaze ~2 s)\nDiga SAIR para voltar ou outra área para trocar";

        canvasGo.AddComponent<WorldCanvasFaceCamera>();
        VrHudBuilder.EnsureMinimalExitLabel(canvasGo.transform);
    }

    static void WireGaze(GazePointer gaze)
    {
        if (gaze == null)
            return;

        foreach (var gi in Object.FindObjectsByType<GazeInteractable>(FindObjectsInactive.Include))
        {
            var so = new SerializedObject(gi);
            so.FindProperty("gazePointer").objectReferenceValue = gaze;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    static void UpdateAllScenariosAndBuildSettings()
    {
        MaasScenarioCatalogEditor.EnsureMaasCatalog();

        var scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/Bootstrap.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/MainScene.unity", true),
            new EditorBuildSettingsScene(ScenePath, true)
        };
        EditorBuildSettings.scenes = scenes;
        AssetDatabase.SaveAssets();
    }
}
#endif
