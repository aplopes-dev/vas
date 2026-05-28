#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>
/// Recria a Main Camera VR (filha do XROrigin) e religa gaze, canvas e interativos.
/// </summary>
public static class VRCameraSceneRestore
{
    [MenuItem("Tools/VR/Restore Main Camera")]
    public static void RestoreFromMenu()
    {
        RestoreMainCamera(alignSpawn: true);
        Debug.Log("[VRCameraSceneRestore] Main Camera restaurada. Guarda a cena e reexporta o iOS.");
    }

    public static Camera RestoreMainCamera(bool alignSpawn)
    {
        var origin = GameObject.Find("XROrigin");
        if (origin == null)
        {
            origin = new GameObject("XROrigin");
            Undo.RegisterCreatedObjectUndo(origin, "Create XROrigin");
        }

        var cam = FindOrCreateMainCamera(origin.transform);
        Undo.RegisterFullObjectHierarchyUndo(cam.gameObject, "Restore Main Camera");

        cam.transform.SetParent(origin.transform, false);
        cam.transform.localPosition = Vector3.zero;
        cam.transform.localRotation = Quaternion.identity;
        cam.tag = "MainCamera";

        if (cam.GetComponent<AudioListener>() == null)
            Undo.AddComponent<AudioListener>(cam.gameObject);

        var uacd = cam.GetComponent<UniversalAdditionalCameraData>();
        if (uacd == null)
            uacd = Undo.AddComponent<UniversalAdditionalCameraData>(cam.gameObject);
        CardboardRenderingSetup.ApplyForCardboard(cam);

        var gaze = cam.GetComponent<GazePointer>() ?? Undo.AddComponent<GazePointer>(cam.gameObject);
        var gazeSo = new SerializedObject(gaze);
        gazeSo.FindProperty("gazeCamera").objectReferenceValue = cam;
        gazeSo.ApplyModifiedPropertiesWithoutUndo();

        if (cam.GetComponent<CardboardHeadTracking>() == null)
            Undo.AddComponent<CardboardHeadTracking>(cam.gameObject);

        WireGazeInteractables(gaze);
        WireWorldCanvas(cam);

        if (alignSpawn)
            TrainingRoomSpawn.ApplyToPlayerRig(origin.transform);

        EditorSceneManager.MarkSceneDirty(cam.gameObject.scene);
        return cam;
    }

    static Camera FindOrCreateMainCamera(Transform xrOrigin)
    {
        var tagged = GameObject.FindGameObjectWithTag("MainCamera");
        if (tagged != null)
        {
            var c = tagged.GetComponent<Camera>();
            if (c != null)
                return c;
        }

        var child = xrOrigin.Find("Main Camera");
        if (child != null)
        {
            var c = child.GetComponent<Camera>();
            if (c != null)
                return c;
        }

        var go = new GameObject("Main Camera");
        Undo.RegisterCreatedObjectUndo(go, "Main Camera");
        go.tag = "MainCamera";
        var cam = go.AddComponent<Camera>();
        go.AddComponent<AudioListener>();
        return cam;
    }

    static void WireGazeInteractables(GazePointer gaze)
    {
        foreach (var gi in Object.FindObjectsByType<GazeInteractable>(FindObjectsInactive.Include))
        {
            var so = new SerializedObject(gi);
            so.FindProperty("gazePointer").objectReferenceValue = gaze;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    static void WireWorldCanvas(Camera cam)
    {
        var canvas = Object.FindAnyObjectByType<Canvas>(FindObjectsInactive.Include);
        if (canvas == null || canvas.renderMode != RenderMode.WorldSpace)
            return;

        canvas.worldCamera = cam;
        EditorUtility.SetDirty(canvas);
    }
}
#endif
