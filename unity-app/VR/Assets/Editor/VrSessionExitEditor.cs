#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Botão 3D «Cenários» (gaze) + <see cref="VrSessionExit"/> na MainScene.
/// </summary>
public static class VrSessionExitEditor
{
    const string MainScenePath = "Assets/Scenes/MainScene.unity";

    [MenuItem("Tools/VR/Add VR Exit (Sair) To Main Scene")]
    public static void AddVrExitToMainScene()
    {
        if (!System.IO.File.Exists(System.IO.Path.Combine(Application.dataPath, "Scenes/MainScene.unity")))
        {
            Debug.LogWarning("[VrSessionExit] MainScene não existe.");
            return;
        }

        EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
        EnsureVrSessionExit();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[VrSessionExit] Botão 3D Cenários + saída configurados.");
    }

    public static void EnsureVrSessionExit()
    {
        var cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("[VrSessionExit] Sem Main Camera na cena.");
            return;
        }

        var gaze = cam.GetComponent<GazePointer>() ?? Undo.AddComponent<GazePointer>(cam.gameObject);
        var gazeSo = new SerializedObject(gaze);
        gazeSo.FindProperty("gazeCamera").objectReferenceValue = cam;
        gazeSo.ApplyModifiedPropertiesWithoutUndo();

        var canvas = GameObject.Find(VrHudBuilder.CanvasObjectName);
        if (canvas != null)
        {
            VrHudBuilder.PlaceCanvasInFrontOfSpawn(canvas.transform);
            VrHudBuilder.EnsureMinimalExitLabel(canvas.transform);
            if (canvas.GetComponent<WorldCanvasFaceCamera>() == null)
                Undo.AddComponent<WorldCanvasFaceCamera>(canvas);
        }

        var managers = GameObject.Find("Managers");
        if (managers == null)
        {
            managers = new GameObject("Managers");
            Undo.RegisterCreatedObjectUndo(managers, "Managers");
        }

        var exit = managers.GetComponent<VrSessionExit>();
        if (exit == null)
            exit = Undo.AddComponent<VrSessionExit>(managers);

        var so = new SerializedObject(exit);
        so.FindProperty("menuSceneName").stringValue = AppSceneNames.Bootstrap;
        so.FindProperty("listenForCardboardCloseButton").boolValue = true;
        so.ApplyModifiedPropertiesWithoutUndo();

        VrExitWorldButton.Ensure(exit, gaze);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }
}
#endif
