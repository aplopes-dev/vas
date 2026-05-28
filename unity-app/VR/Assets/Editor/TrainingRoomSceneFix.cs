#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Corrige Environment sem FBX: reconstrói geometria, gaze nos interativos e spawn em Start_Area.
/// </summary>
public static class TrainingRoomSceneFix
{
    [MenuItem("Tools/VR/Rebuild Training Room (Visible Geometry)")]
    public static void RebuildTrainingRoomFromMenu() => RebuildPremiumShowcaseFromMenu();

    [MenuItem("Tools/VR/Rebuild Premium Showcase")]
    public static void RebuildPremiumShowcaseFromMenu()
    {
        RebuildPremiumShowcase();
        VRCameraSceneRestore.RestoreMainCamera(alignSpawn: true);
        SetupVRSceneEditor.AlignPlayerToTrainingRoom();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[TrainingRoomSceneFix] Showcase premium reconstruído. Guarda a cena e testa no iPhone.");
    }

    [MenuItem("Tools/VR/Diagnose Training Room")]
    public static void Diagnose()
    {
        var env = GameObject.Find(TrainingRoomSpawn.EnvironmentName);
        if (env == null)
        {
            Debug.LogWarning("[TrainingRoomSceneFix] Não há GameObject Environment na cena.");
            return;
        }

        var meshCount = PremiumShowcaseBuilder.CountMeshRenderersUnder(env.transform);
        var bounds = PremiumShowcaseBuilder.ComputeWorldBounds(env.transform);
        var start = TrainingRoomSpawn.FindStartArea();
        var prefabMissing = PrefabUtility.IsPartOfPrefabInstance(env)
            && PrefabUtility.GetCorrespondingObjectFromOriginalSource(env) == null;

        Debug.Log(
            $"[TrainingRoomSceneFix] Environment: meshRenderers={meshCount}, "
            + $"boundsSize={bounds.size}, Start_Area={(start != null ? start.position.ToString() : "ausente")}, "
            + $"prefabPartido={prefabMissing}");
    }

    /// <returns>True se reconstruiu geometria.</returns>
    public static bool RebuildTrainingRoomGeometryIfNeeded()
    {
        var env = GameObject.Find(TrainingRoomSpawn.EnvironmentName);
        if (env == null)
            return false;

        var meshCount = PremiumShowcaseBuilder.CountMeshRenderersUnder(env.transform);
        var bounds = PremiumShowcaseBuilder.ComputeWorldBounds(env.transform);
        var tooSmall = bounds.size.magnitude > 0.01f && bounds.size.magnitude < 1.5f;

        if (meshCount >= PremiumShowcaseBuilder.MinVisibleMeshCount && !tooSmall)
            return false;

        RebuildPremiumShowcase();
        return true;
    }

    public static void RebuildTrainingRoomGeometry() => RebuildPremiumShowcase();

    public static void RebuildPremiumShowcase()
    {
        var env = EnsureEnvironmentRoot();
        UnpackBrokenPrefab(env);

        env.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        env.transform.localScale = Vector3.one;

        PremiumShowcaseBuilder.RebuildUnder(env.transform);
        PremiumShowcaseLighting.EnsureSceneLights(env.transform);
        TrainingRoomLightImportFix.FixAreaLightsUnder(env);

        EnsureGazeOnInteractables(env.transform);
    }

    [InitializeOnLoadMethod]
    static void RebuildBrokenEnvironmentOnEditorLoad()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            if (BuildPipeline.isBuildingPlayer)
                return;

            var scene = EditorSceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.path.EndsWith("MainScene.unity"))
                return;

            if (!RebuildTrainingRoomGeometryIfNeeded())
                return;

            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("[TrainingRoomSceneFix] Environment sem meshes — sala procedural reconstruída automaticamente.");
        };
    }

    static GameObject EnsureEnvironmentRoot()
    {
        var env = GameObject.Find(TrainingRoomSpawn.EnvironmentName);
        if (env != null)
            return env;

        env = new GameObject(TrainingRoomSpawn.EnvironmentName);
        Undo.RegisterCreatedObjectUndo(env, "Create Environment");
        return env;
    }

    static void UnpackBrokenPrefab(GameObject env)
    {
        if (!PrefabUtility.IsPartOfAnyPrefab(env))
            return;

        var source = PrefabUtility.GetCorrespondingObjectFromOriginalSource(env);
        if (source != null)
            return;

        PrefabUtility.UnpackPrefabInstance(env, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
    }

    static void EnsureGazeOnInteractables(Transform environmentRoot)
    {
        var cam = Camera.main;
        if (cam == null)
            cam = VRCameraSceneRestore.RestoreMainCamera(alignSpawn: false);

        if (cam == null)
            return;

        var gaze = cam.GetComponent<GazePointer>() ?? Undo.AddComponent<GazePointer>(cam.gameObject);
        var gazeSo = new SerializedObject(gaze);
        gazeSo.FindProperty("gazeCamera").objectReferenceValue = cam;
        gazeSo.ApplyModifiedPropertiesWithoutUndo();

        foreach (var objectName in new[] { "Interactable_Cube", "Interactable_Sphere", "Interactable_Cylinder" })
        {
            var tr = environmentRoot.Find(objectName);
            if (tr == null)
                continue;

            var gi = tr.GetComponent<GazeInteractable>() ?? Undo.AddComponent<GazeInteractable>(tr.gameObject);
            var so = new SerializedObject(gi);
            so.FindProperty("gazePointer").objectReferenceValue = gaze;
            so.FindProperty("focusDurationRequired").floatValue = 2f;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
#endif
