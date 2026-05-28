using TMPro;
using UnityEngine;

/// <summary>
/// Fonte TMP padrão do shell Bootstrap (evita "No Font Asset has been assigned").
/// </summary>
public static class AppShellTmpFonts
{
    const string PackageFontPath =
        "Packages/com.unity.textmeshpro/Resources/Fonts & Materials/LiberationSans SDF.asset";

    const string ResourcesFontPath = "Fonts & Materials/LiberationSans SDF";

    static TMP_FontAsset _default;

    public static TMP_FontAsset Default
    {
        get
        {
            if (_default != null)
                return _default;

            _default = Resources.Load<TMP_FontAsset>(ResourcesFontPath);
#if UNITY_EDITOR
            if (_default == null)
                _default = UnityEditor.AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(PackageFontPath);
#endif
            if (_default == null)
                Debug.LogWarning("[AppShellTmpFonts] LiberationSans SDF não encontrada. Importe TMP Essentials.");

            return _default;
        }
    }

    public static bool NeedsApply(TMP_Text text) =>
        text != null && (text.font == null || text.fontSharedMaterial == null);

    public static void ApplyAllInChildren(GameObject root)
    {
        if (root == null)
            return;

        foreach (var tmp in root.GetComponentsInChildren<TMP_Text>(true))
            Apply(tmp);

        foreach (var field in root.GetComponentsInChildren<TMP_InputField>(true))
            Apply(field);
    }

    public static int ApplyAllLoaded()
    {
        var count = 0;
        foreach (var tmp in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include))
        {
            if (!NeedsApply(tmp))
                continue;

            Apply(tmp);
            count++;
        }

        foreach (var field in Object.FindObjectsByType<TMP_InputField>(FindObjectsInactive.Include))
        {
            var before = field.fontAsset;
            Apply(field);
            if (before != field.fontAsset)
                count++;
        }

        return count;
    }

    public static void Apply(TMP_Text text)
    {
        if (text == null)
            return;

        var font = Default;
        if (font == null)
            return;

        if (text.font != font)
            text.font = font;

        if (text.fontSharedMaterial == null && font.material != null)
            text.fontSharedMaterial = font.material;
    }

    public static void Apply(TextMeshProUGUI text) => Apply((TMP_Text)text);

    public static void Apply(TMP_InputField field)
    {
        if (field == null)
            return;

        var font = Default;
        if (font == null)
            return;

        field.fontAsset = font;

        if (field.textComponent != null)
            Apply(field.textComponent);

        if (field.placeholder is TMP_Text placeholderText)
            Apply(placeholderText);
    }
}
