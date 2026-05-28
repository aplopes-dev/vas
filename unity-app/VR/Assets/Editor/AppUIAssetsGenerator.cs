#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Gera sprites/texturas do shell da app (cantos arredondados, gradiente) sem dependências externas.
/// </summary>
public static class AppUIAssetsGenerator
{
    public const string UiFolder = "Assets/UI/AppShell";
    public const string RoundedSpritePath = UiFolder + "/rounded_panel.png";
    public const string GradientBgPath = UiFolder + "/bg_gradient.png";
    public const string AccentGlowPath = UiFolder + "/accent_glow.png";

    [MenuItem("Tools/VR/Generate App UI Assets")]
    public static void GenerateAll()
    {
        EnsureFolder();
        SaveSprite(RoundedSpritePath, CreateRoundedRect(128, 28, Color.white));
        SaveSprite(GradientBgPath, CreateVerticalGradient(4, 512,
            new Color(0.04f, 0.06f, 0.12f, 1f),
            new Color(0.07f, 0.11f, 0.2f, 1f),
            new Color(0.05f, 0.08f, 0.14f, 1f)));
        SaveSprite(AccentGlowPath, CreateRadialGlow(256, new Color(0.35f, 0.85f, 1f, 0.55f)));
        AssetDatabase.Refresh();
        Debug.Log("[AppUIAssets] Assets gerados em " + UiFolder);
    }

    public static void EnsureGenerated()
    {
        if (AssetDatabase.LoadAssetAtPath<Sprite>(RoundedSpritePath) == null)
            GenerateAll();
        MaasAreaIconGenerator.EnsureGenerated();
    }

    static void EnsureFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/UI"))
            AssetDatabase.CreateFolder("Assets", "UI");
        if (!AssetDatabase.IsValidFolder(UiFolder))
            AssetDatabase.CreateFolder("Assets/UI", "AppShell");
    }

    static Texture2D CreateRoundedRect(int size, int radius, Color fill)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        var corners = new[]
        {
            new Vector2(radius, radius),
            new Vector2(size - 1 - radius, radius),
            new Vector2(radius, size - 1 - radius),
            new Vector2(size - 1 - radius, size - 1 - radius)
        };

        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var alpha = 0f;
                if (x >= radius && x <= size - 1 - radius && y >= radius && y <= size - 1 - radius)
                    alpha = 1f;
                else
                {
                    foreach (var c in corners)
                    {
                        var d = Vector2.Distance(new Vector2(x, y), c);
                        if (d <= radius)
                            alpha = 1f;
                        else if (d < radius + 1.5f)
                            alpha = Mathf.Max(alpha, Mathf.Clamp01(radius + 1.5f - d));
                    }
                }

                tex.SetPixel(x, y, new Color(fill.r, fill.g, fill.b, fill.a * alpha));
            }
        }

        tex.Apply();
        return tex;
    }

    static Texture2D CreateVerticalGradient(int width, int height, Color top, Color mid, Color bottom)
    {
        var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        for (var y = 0; y < height; y++)
        {
            var t = y / (float)(height - 1);
            var c = t < 0.5f
                ? Color.Lerp(top, mid, t * 2f)
                : Color.Lerp(mid, bottom, (t - 0.5f) * 2f);
            for (var x = 0; x < width; x++)
                tex.SetPixel(x, y, c);
        }

        tex.Apply();
        return tex;
    }

    static Texture2D CreateRadialGlow(int size, Color center)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        var half = size * 0.5f;
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var d = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                var a = Mathf.Clamp01(1f - d);
                a *= a;
                tex.SetPixel(x, y, new Color(center.r, center.g, center.b, center.a * a));
            }
        }

        tex.Apply();
        return tex;
    }

    static void SaveSprite(string assetPath, Texture2D tex)
    {
        var png = tex.EncodeToPNG();
        var full = Path.Combine(Application.dataPath, "..", assetPath).Replace("\\", "/");
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        File.WriteAllBytes(full, png);
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null)
            return;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Bilinear;
        if (assetPath.Contains("rounded"))
            importer.spriteBorder = new Vector4(28, 28, 28, 28);
        importer.SaveAndReimport();
    }

    public static Sprite LoadRoundedSprite() =>
        AssetDatabase.LoadAssetAtPath<Sprite>(RoundedSpritePath);

    public static Sprite LoadGradientSprite() =>
        AssetDatabase.LoadAssetAtPath<Sprite>(GradientBgPath);

    public static Sprite LoadGlowSprite() =>
        AssetDatabase.LoadAssetAtPath<Sprite>(AccentGlowPath);
}
#endif
