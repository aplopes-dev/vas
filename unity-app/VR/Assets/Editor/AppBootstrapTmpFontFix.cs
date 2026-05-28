#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Corrige TextMeshPro sem Font Asset (erro "Can't Generate Mesh" no Editor).
/// </summary>
public static class AppBootstrapTmpFontFix
{
    const string BootstrapScenePath = "Assets/Scenes/Bootstrap.unity";

    [MenuItem("Tools/VR/Fix Bootstrap TMP Fonts")]
    public static void FixBootstrapSceneFonts() => FixScenes(BootstrapScenePath);

    [MenuItem("Tools/VR/Fix All Project TMP Fonts")]
    public static void FixAllProjectTmpFonts()
    {
        var paths = new System.Collections.Generic.List<string> { BootstrapScenePath };
        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (!scene.enabled || string.IsNullOrEmpty(scene.path))
                continue;

            if (!paths.Contains(scene.path))
                paths.Add(scene.path);
        }

        FixScenes(paths.ToArray());
    }

    static void FixScenes(params string[] scenePaths)
    {
        var total = 0;
        var original = EditorSceneManager.GetActiveScene().path;

        foreach (var path in scenePaths)
        {
            if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path))
                continue;

            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            total += FixAllTmpInScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[TMP Font Fix] {path}: OK");
        }

        if (!string.IsNullOrEmpty(original))
            EditorSceneManager.OpenScene(original, OpenSceneMode.Single);

        Debug.Log($"[TMP Font Fix] {total} componente(s) corrigido(s) em {scenePaths.Length} cena(s).");
    }

    [InitializeOnLoadMethod]
    static void RegisterPlayModeFix()
    {
        EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.ExitingEditMode)
            return;

        if (AppShellTmpFonts.Default == null)
            return;

        FixAllTmpInScene();
    }

    public static int FixAllTmpInScene()
    {
        var font = AppShellTmpFonts.Default;
        if (font == null)
        {
            Debug.LogError("[AppBootstrapTmpFontFix] Fonte TMP não encontrada.");
            return 0;
        }

        var count = 0;
        foreach (var tmp in Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include))
        {
            if (ApplyFont(tmp, font))
                count++;
        }

        foreach (var field in Object.FindObjectsByType<TMP_InputField>(FindObjectsInactive.Include))
        {
            if (ApplyInputField(field, font))
                count++;
        }

        return count;
    }

    static bool ApplyFont(TMP_Text tmp, TMP_FontAsset font)
    {
        if (!AppShellTmpFonts.NeedsApply(tmp) && tmp.font == font && tmp.fontSharedMaterial != null)
            return false;

        AppShellTmpFonts.Apply(tmp);
        EditorUtility.SetDirty(tmp);
        return true;
    }

    static bool ApplyInputField(TMP_InputField field, TMP_FontAsset font)
    {
        var changed = false;
        var so = new SerializedObject(field);
        var globalFont = so.FindProperty("m_GlobalFontAsset");
        if (globalFont != null && globalFont.objectReferenceValue != font)
        {
            globalFont.objectReferenceValue = font;
            changed = true;
        }

        if (so.ApplyModifiedPropertiesWithoutUndo())
            changed = true;

        field.fontAsset = font;

        if (field.textComponent != null && ApplyFont(field.textComponent, font))
            changed = true;

        if (field.placeholder is TMP_Text ph && ApplyFont(ph, font))
            changed = true;

        if (changed)
            EditorUtility.SetDirty(field);

        return changed;
    }
}
#endif
