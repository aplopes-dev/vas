#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Monta MainScene para VR mobile (Cardboard): ambiente FBX, gaze, UI world space, fluxo de 3 interativos.
/// </summary>
public static class SetupVRSceneEditor
{
    const string ScenePath = "Assets/Scenes/MainScene.unity";
    [MenuItem("Tools/VR/Setup Mobile VR Scene")]
    public static void SetupMobileVRScene()
    {
        OpenOrCreateMainScene();
        CleanupPreviousRoots();

        var interactablesRoot = new GameObject("Interactables");
        Undo.RegisterCreatedObjectUndo(interactablesRoot, "Create Interactables");

        var env = EnsureEnvironmentInScene();
        var cam = EnsureMainCameraAndGaze();
        CardboardHeadTracking.EnsureOnMainCamera();
        AlignPlayerToTrainingRoom();

        var uiRoot = new GameObject("UI");
        Undo.RegisterCreatedObjectUndo(uiRoot, "Create UI");
        var canvasGo = CreateWorldFeedbackCanvas(uiRoot.transform);

        var managers = new GameObject("Managers");
        Undo.RegisterCreatedObjectUndo(managers, "Create Managers");
        var flow = managers.AddComponent<TrainingFlowManager>();
        managers.AddComponent<CardboardRuntime>();
        VrSessionExitEditor.EnsureVrSessionExit();

        var cubeGi = ResolveInteractable("Interactable_Cube", PrimitiveType.Cube, new Vector3(-0.85f, 1f, -4.2f), interactablesRoot.transform, cam);
        var sphereGi = ResolveInteractable("Interactable_Sphere", PrimitiveType.Sphere, new Vector3(0f, 1f, -4.2f), interactablesRoot.transform, cam);
        var cylGi = ResolveInteractable("Interactable_Cylinder", PrimitiveType.Cylinder, new Vector3(0.85f, 1f, -4.2f), interactablesRoot.transform, cam);

        var panel = canvasGo.GetComponent<FeedbackPanel>();
        WireTrainingFlow(flow, panel, cubeGi, sphereGi, cylGi);

        ConfigureCardboardXREditor.EnsureCardboardLoadersAndCamera();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[SetupVRSceneEditor] Cena guardada: " + ScenePath);
    }

    static void OpenOrCreateMainScene()
    {
        var full = Path.Combine(Application.dataPath, "Scenes/MainScene.unity");
        if (!File.Exists(full))
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
        }
        else
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }
    }

    static void CleanupPreviousRoots()
    {
        // Mantém Environment (Start_Area, interativos do modelo) — não depende do FBX no disco.
        foreach (var n in new[] { "Managers", "UI", "Interactables", "TrainingMVP" })
        {
            var go = GameObject.Find(n);
            if (go != null)
                Undo.DestroyObjectImmediate(go);
        }
    }

    /// <summary>Usa <c>Environment</c> existente na cena; só instancia FBX se faltar ambiente.</summary>
    static GameObject EnsureEnvironmentInScene()
    {
        var existing = GameObject.Find(TrainingRoomSpawn.EnvironmentName);
        if (existing != null)
        {
            TrainingRoomSceneFix.RebuildTrainingRoomGeometryIfNeeded();
            TrainingRoomLightImportFix.FixAreaLightsUnder(existing);
            if (TrainingRoomSpawn.HasStartAreaInScene())
                Debug.Log("[SetupVRSceneEditor] Environment na cena com Start_Area — FBX não necessário.");
            else
                Debug.LogWarning("[SetupVRSceneEditor] Environment sem Start_Area. Confirme a hierarquia ou exporte o FBX.");
            return existing;
        }

        return InstantiateEnvironmentFromFbx();
    }

    static GameObject InstantiateEnvironmentFromFbx()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(TrainingRoomSpawn.DefaultFbxAssetPath);
        if (prefab == null)
        {
            Debug.LogWarning(
                "[SetupVRSceneEditor] Sem Environment na cena e sem "
                + TrainingRoomSpawn.DefaultFbxAssetPath
                + ". Exporte a sala do Blender (File → Export → FBX) para esse caminho, ou crie um GameObject Environment com Start_Area.");
            return null;
        }

        var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        inst.name = TrainingRoomSpawn.EnvironmentName;
        TrainingRoomLightImportFix.FixAreaLightsUnder(inst);
        Undo.RegisterCreatedObjectUndo(inst, "Environment");
        return inst;
    }

    static Camera EnsureMainCameraAndGaze() => VRCameraSceneRestore.RestoreMainCamera(alignSpawn: false);

    static GameObject CreateWorldFeedbackCanvas(Transform uiParent)
    {
        var canvasGo = new GameObject("WorldCanvas_Feedback");
        Undo.RegisterCreatedObjectUndo(canvasGo, "WorldCanvas");
        canvasGo.transform.SetParent(uiParent, false);

        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;

        canvasGo.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 10f;
        canvasGo.AddComponent<GraphicRaycaster>();

        var rt = canvasGo.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(1000f, 400f);
        PlaceFeedbackCanvasInFrontOfSpawn(canvasGo.transform);
        canvasGo.transform.localScale = Vector3.one * 0.0035f;

        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        var instGo = new GameObject("InstructionText");
        instGo.transform.SetParent(canvasGo.transform, false);
        var instRt = instGo.AddComponent<RectTransform>();
        instRt.anchorMin = new Vector2(0f, 0.42f);
        instRt.anchorMax = new Vector2(1f, 1f);
        instRt.offsetMin = new Vector2(16f, 0f);
        instRt.offsetMax = new Vector2(-16f, -8f);
        var instText = instGo.AddComponent<Text>();
        instText.font = font;
        instText.fontSize = 40;
        instText.color = Color.white;
        instText.alignment = TextAnchor.MiddleCenter;
        instText.horizontalOverflow = HorizontalWrapMode.Wrap;
        instText.text = "Feedback";

        var compGo = new GameObject("CompletionText");
        compGo.transform.SetParent(canvasGo.transform, false);
        var compRt = compGo.AddComponent<RectTransform>();
        compRt.anchorMin = new Vector2(0f, 0.22f);
        compRt.anchorMax = new Vector2(1f, 0.42f);
        compRt.offsetMin = new Vector2(16f, 8f);
        compRt.offsetMax = new Vector2(-16f, -4f);
        var compText = compGo.AddComponent<Text>();
        compText.font = font;
        compText.fontSize = 44;
        compText.color = new Color(0.65f, 1f, 0.7f);
        compText.alignment = TextAnchor.MiddleCenter;
        compText.text = "Concluído!";
        compGo.SetActive(false);

        var fp = canvasGo.AddComponent<FeedbackPanel>();
        var so = new SerializedObject(fp);
        so.FindProperty("instructionText").objectReferenceValue = instText;
        so.FindProperty("completionText").objectReferenceValue = compText;
        so.FindProperty("completionGroup").objectReferenceValue = compGo;
        so.ApplyModifiedPropertiesWithoutUndo();

        canvasGo.AddComponent<WorldCanvasFaceCamera>();
        VrHudBuilder.EnsureMinimalExitLabel(canvasGo.transform);

        return canvasGo;
    }

    static GazeInteractable ResolveInteractable(
        string objectName,
        PrimitiveType fallback,
        Vector3 localPosition,
        Transform fallbackParent,
        Camera cam)
    {
        var tr = FindFirstTransformByName(objectName);
        if (tr != null)
            return EnsureGazeOnColliderObject(tr, cam);

        var go = GameObject.CreatePrimitive(fallback);
        go.name = objectName;
        go.transform.SetParent(fallbackParent, false);
        go.transform.position = localPosition;
        go.transform.localScale = Vector3.one * 0.35f;
        Undo.RegisterCreatedObjectUndo(go, objectName);

        return EnsureGazeOnColliderObject(go.transform, cam);
    }

    static Transform FindFirstTransformByName(string objectName)
    {
        foreach (var tr in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include))
        {
            if (tr.name == objectName)
                return tr;
        }

        return null;
    }

    /// <summary>O collider que recebe o hit deve ter o GazeInteractable (mesmo GameObject).</summary>
    static GazeInteractable EnsureGazeOnColliderObject(Transform t, Camera cam)
    {
        var col = t.GetComponentInChildren<Collider>(true);
        var target = col != null ? col.gameObject : t.gameObject;
        if (col == null)
            target.AddComponent<BoxCollider>();

        var gaze = cam.GetComponent<GazePointer>();
        var gi = target.GetComponent<GazeInteractable>() ?? target.AddComponent<GazeInteractable>();
        var so = new SerializedObject(gi);
        so.FindProperty("gazePointer").objectReferenceValue = gaze;
        so.FindProperty("focusDurationRequired").floatValue = 2f;
        so.ApplyModifiedPropertiesWithoutUndo();
        return gi;
    }

    [MenuItem("Tools/VR/Align Player To Start_Area")]
    public static void AlignPlayerToTrainingRoomFromMenu()
    {
        AlignPlayerToTrainingRoom();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }

    public static void AlignPlayerToTrainingRoom()
    {
        var start = TrainingRoomSpawn.FindStartArea();
        if (start == null)
        {
            Debug.LogWarning(
                "[SetupVRSceneEditor] Start_Area não encontrado (procure sob Environment). "
                + "Ajuste XROrigin ao fallback ou exporte o modelo do Blender.");
        }

        var origin = GameObject.Find("XROrigin");
        if (origin == null)
        {
            VRCameraSceneRestore.RestoreMainCamera(alignSpawn: false);
            origin = GameObject.Find("XROrigin");
        }

        if (origin != null)
        {
            TrainingRoomSpawn.ApplyToPlayerRig(origin.transform);
            Undo.RegisterFullObjectHierarchyUndo(origin, "Align XROrigin");
            if (start != null)
                Debug.Log($"[SetupVRSceneEditor] XROrigin alinhado a Start_Area em {start.position}.");
        }

        var canvas = GameObject.Find("WorldCanvas_Feedback");
        if (canvas != null)
        {
            PlaceFeedbackCanvasInFrontOfSpawn(canvas.transform);
            Undo.RegisterFullObjectHierarchyUndo(canvas, "Align feedback canvas");
        }
    }

    static void PlaceFeedbackCanvasInFrontOfSpawn(Transform canvas) =>
        VrHudBuilder.PlaceCanvasInFrontOfSpawn(canvas);

    static void WireTrainingFlow(
        TrainingFlowManager flow,
        FeedbackPanel panel,
        GazeInteractable cube,
        GazeInteractable sphere,
        GazeInteractable cylinder)
    {
        var so = new SerializedObject(flow);
        so.FindProperty("feedbackPanel").objectReferenceValue = panel;
        so.FindProperty("interactableCube").objectReferenceValue = cube;
        so.FindProperty("interactableSphere").objectReferenceValue = sphere;
        so.FindProperty("interactableCylinder").objectReferenceValue = cylinder;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
#endif
