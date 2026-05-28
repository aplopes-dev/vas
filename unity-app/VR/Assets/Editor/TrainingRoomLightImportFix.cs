#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// URP no mobile só suporta area lights em modo Baked (lightmaps). O FBX do Blender exporta
/// Light_Main como area em modo realtime — converte para Point ao importar ou na cena.
/// </summary>
public static class TrainingRoomLightImportFix
{
    [InitializeOnLoadMethod]
    static void ScheduleAreaLightFixOnEditorLoad()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            var count = FixAreaLights(FindObjectsInactive.Include);
            if (count > 0)
            {
                EditorSceneManagerMarkDirty();
                Debug.Log($"[TrainingRoomLightImportFix] {count} luz(es) area convertida(s) para Point (URP mobile).");
            }
        };
    }

    [MenuItem("Tools/VR/Fix URP Area Lights In Scene")]
    public static void FixAreaLightsInOpenScene()
    {
        var count = FixAreaLights(FindObjectsInactive.Include);
        EditorSceneManagerMarkDirty();
        Debug.Log($"[TrainingRoomLightImportFix] {count} luz(es) area convertida(s) para Point.");
    }

    public static void FixAreaLightsUnder(GameObject root)
    {
        if (root == null)
            return;

        var count = 0;
        foreach (var light in root.GetComponentsInChildren<Light>(true))
        {
            if (TryConvertAreaToPoint(light))
                count++;
        }

        if (count > 0)
            EditorSceneManagerMarkDirty();
    }

    static int FixAreaLights(FindObjectsInactive findInactive)
    {
        var count = 0;
        foreach (var light in Object.FindObjectsByType<Light>(findInactive))
        {
            if (TryConvertAreaToPoint(light))
                count++;
        }

        return count;
    }

    internal static bool TryConvertAreaToPoint(Light light)
    {
        if (light == null || !IsUnsupportedAreaLight(light))
            return false;

        var wasIntensity = light.intensity;
        light.type = LightType.Point;
        light.range = 12f;
        light.intensity = Mathf.Clamp(wasIntensity * 0.02f, 1.2f, 4f);
        light.lightmapBakeType = LightmapBakeType.Realtime;
        EditorUtility.SetDirty(light);
        return true;
    }

    static bool IsUnsupportedAreaLight(Light light)
    {
        if (light.type is LightType.Rectangle or LightType.Disc)
            return light.lightmapBakeType != LightmapBakeType.Baked;

        return false;
    }

    static void EditorSceneManagerMarkDirty()
    {
        if (!Application.isPlaying)
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
    }

    class TrainingRoomFbxPostprocessor : AssetPostprocessor
    {
        void OnPostprocessModel(GameObject root)
        {
            if (!assetPath.EndsWith("training_room.fbx"))
                return;

            foreach (var light in root.GetComponentsInChildren<Light>(true))
                TryConvertAreaToPoint(light);
        }
    }
}
#endif
