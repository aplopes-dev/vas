#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Gera ícones ilustrados (PNG) para cada área MAAS — casa, família, carro, etc.
/// </summary>
public static class MaasAreaIconGenerator
{
    public const string IconsFolder = AppUIAssetsGenerator.UiFolder + "/AreaIcons";
    public const string ResourcesIconsFolder = "Assets/Resources/MaasAreaIcons";
    const int Size = 256;

    static readonly Dictionary<string, string> IconFileNames = new()
    {
        { "maas_espiritual", "area_espiritual.png" },
        { "maas_parentes", "area_parentes.png" },
        { "maas_conjugal", "area_conjugal.png" },
        { "maas_filhos", "area_filhos.png" },
        { "maas_social", "area_social.png" },
        { "maas_saude", "area_saude.png" },
        { "maas_servir", "area_servir.png" },
        { "maas_intelectual", "area_intelectual.png" },
        { "maas_financeiro", "area_financeiro.png" },
        { "maas_profissional", "area_profissional.png" },
        { "maas_emocional", "area_emocional.png" },
    };

    [MenuItem("Tools/VR/Generate MAAS Area Icons")]
    public static void GenerateAllMenu()
    {
        GenerateAll();
        AssetDatabase.SaveAssets();
        Debug.Log("[MaasAreaIcons] Ícones gerados em " + IconsFolder + " e " + ResourcesIconsFolder);
    }

    [MenuItem("Tools/VR/Assign MAAS Thumbnails To Scenario Cards")]
    public static void AssignThumbnailsMenu()
    {
        EnsureGenerated();
        AssignThumbnailsToScenarios();
        AssetDatabase.SaveAssets();
        Debug.Log("[MaasAreaIcons] Thumbnails ligados aos ScenarioDefinition.");
    }

    public static void EnsureGenerated()
    {
        foreach (var area in MaasAreaDefinitions.All)
        {
            var path = IconAssetPath(area.Id);
            if (AssetDatabase.LoadAssetAtPath<Sprite>(path) == null)
            {
                GenerateAll();
                return;
            }
        }
    }

    public static Sprite LoadIcon(string areaId)
    {
        if (!IconFileNames.TryGetValue(areaId, out var fileName))
            return null;

        return LoadSpriteAtPath($"{IconsFolder}/{fileName}");
    }

    static Sprite LoadSpriteAtPath(string assetPath)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        if (sprite != null)
            return sprite;

        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(assetPath))
        {
            if (asset is Sprite subSprite)
                return subSprite;
        }

        return null;
    }

    public static string IconAssetPath(string areaId) =>
        IconFileNames.TryGetValue(areaId, out var fileName) ? $"{IconsFolder}/{fileName}" : null;

    public static void GenerateAll()
    {
        EnsureFolder();
        foreach (var area in MaasAreaDefinitions.All)
            SaveIcon(area.Id, area.Accent, DrawIcon(area.Id));

        AssetDatabase.Refresh();
        AssignThumbnailsToScenarios();
    }

    static void AssignThumbnailsToScenarios()
    {
        const string scenariosFolder = "Assets/AppData/Scenarios/MaaS";
        foreach (var area in MaasAreaDefinitions.All)
        {
            var path = $"{scenariosFolder}/{area.Id}.asset";
            var def = AssetDatabase.LoadAssetAtPath<ScenarioDefinition>(path);
            if (def == null)
                continue;
            def.thumbnail = LoadIcon(area.Id);
            EditorUtility.SetDirty(def);
        }
    }

    static void EnsureFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/UI"))
            AssetDatabase.CreateFolder("Assets", "UI");
        if (!AssetDatabase.IsValidFolder(AppUIAssetsGenerator.UiFolder))
            AssetDatabase.CreateFolder("Assets/UI", "AppShell");
        if (!AssetDatabase.IsValidFolder(IconsFolder))
            AssetDatabase.CreateFolder(AppUIAssetsGenerator.UiFolder, "AreaIcons");
    }

    static void SaveIcon(string areaId, Color accent, Texture2D tex)
    {
        if (!IconFileNames.TryGetValue(areaId, out var fileName))
            return;

        var assetPath = $"{IconsFolder}/{fileName}";
        var full = Path.Combine(Application.dataPath, "..", assetPath).Replace("\\", "/");
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        File.WriteAllBytes(full, tex.EncodeToPNG());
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
        importer.maxTextureSize = 256;
        importer.SaveAndReimport();
        MirrorIconToResources(areaId, assetPath);
    }

    static void MirrorIconToResources(string areaId, string sourceAssetPath)
    {
        EnsureResourcesFolder();
        var destPath = $"{ResourcesIconsFolder}/{areaId}.png";
        if (AssetDatabase.LoadAssetAtPath<Object>(destPath) != null)
            AssetDatabase.DeleteAsset(destPath);

        if (!AssetDatabase.CopyAsset(sourceAssetPath, destPath))
        {
            Debug.LogWarning($"[MaasAreaIcons] Falha ao copiar ícone para Resources: {areaId}");
            return;
        }

        AssetDatabase.ImportAsset(destPath, ImportAssetOptions.ForceUpdate);
    }

    static void EnsureResourcesFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder(ResourcesIconsFolder))
            AssetDatabase.CreateFolder("Assets/Resources", "MaasAreaIcons");
    }

    static Texture2D DrawIcon(string areaId)
    {
        var tex = NewCanvas();
        var accent = ColorFor(areaId);
        PaintBackground(tex, accent);

        switch (areaId)
        {
            case "maas_espiritual": DrawEspiritual(tex); break;
            case "maas_parentes": DrawCasaFamilia(tex, 3); break;
            case "maas_conjugal": DrawCasal(tex); break;
            case "maas_filhos": DrawFamiliaFilhos(tex); break;
            case "maas_social": DrawSocial(tex); break;
            case "maas_saude": DrawSaude(tex); break;
            case "maas_servir": DrawServir(tex); break;
            case "maas_intelectual": DrawIntelectual(tex); break;
            case "maas_financeiro": DrawFinanceiro(tex); break;
            case "maas_profissional": DrawCarroEscritorio(tex); break;
            case "maas_emocional": DrawEmocional(tex); break;
        }

        tex.Apply();
        return tex;
    }

    static Color ColorFor(string id)
    {
        foreach (var a in MaasAreaDefinitions.All)
        {
            if (a.Id == id)
                return a.Accent;
        }

        return AppShellTheme.Accent;
    }

    static Texture2D NewCanvas()
    {
        var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        for (var y = 0; y < Size; y++)
        for (var x = 0; x < Size; x++)
            tex.SetPixel(x, y, Color.clear);
        return tex;
    }

    static void PaintBackground(Texture2D tex, Color accent)
    {
        var center = new Vector2(Size * 0.5f, Size * 0.52f);
        var deep = new Color(accent.r * 0.12f, accent.g * 0.14f, accent.b * 0.2f, 1f);
        var glow = new Color(accent.r * 0.55f, accent.g * 0.55f, accent.b * 0.65f, 1f);
        for (var y = 0; y < Size; y++)
        {
            for (var x = 0; x < Size; x++)
            {
                var d = Vector2.Distance(new Vector2(x, y), center) / (Size * 0.48f);
                var t = Mathf.Clamp01(d);
                var c = Color.Lerp(glow, deep, t * t);
                tex.SetPixel(x, y, c);
            }
        }

        FillRoundRect(tex, new Rect(18, 18, Size - 36, Size - 36), new Color(1f, 1f, 1f, 0.06f), 22);
    }

    static void DrawEspiritual(Texture2D tex)
    {
        var ink = Ink();
        FillCircle(tex, new Vector2(128, 150), 42, new Color(1f, 0.92f, 0.55f, 1f));
        for (var i = 0; i < 8; i++)
        {
            var a = i * Mathf.PI * 2f / 8f - Mathf.PI * 0.5f;
            var p0 = new Vector2(128, 150) + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 52f;
            var p1 = p0 + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 28f;
            DrawLine(tex, p0, p1, new Color(1f, 0.95f, 0.7f, 0.85f), 5f);
        }

        FillRoundRect(tex, new Rect(98, 168, 60, 52), ink, 8);
        FillCircle(tex, new Vector2(128, 118), 22, ink);
    }

    static void DrawCasaFamilia(Texture2D tex, int people)
    {
        var ink = Ink();
        var wall = new Color(0.95f, 0.9f, 0.82f, 1f);
        FillRoundRect(tex, new Rect(62, 118, 132, 88), wall, 10);
        FillTriangle(tex, new Vector2(62, 118), new Vector2(194, 118), new Vector2(128, 62), new Color(0.82f, 0.38f, 0.32f, 1f));
        FillRoundRect(tex, new Rect(118, 148, 28, 38), new Color(0.45f, 0.28f, 0.18f, 1f), 4);
        FillRoundRect(tex, new Rect(78, 138, 22, 22), new Color(0.55f, 0.78f, 0.98f, 1f), 4);
        FillRoundRect(tex, new Rect(156, 138, 22, 22), new Color(0.55f, 0.78f, 0.98f, 1f), 4);

        var xs = people switch
        {
            3 => new[] { 92f, 128f, 164f },
            _ => new[] { 108f, 148f },
        };
        foreach (var x in xs)
            DrawPerson(tex, x, 198, ink, x == 128 ? 1.1f : 0.95f);
    }

    static void DrawCasal(Texture2D tex)
    {
        var ink = Ink();
        DrawPerson(tex, 98, 200, ink, 1.05f);
        DrawPerson(tex, 158, 200, new Color(0.95f, 0.45f, 0.62f, 1f), 1.05f);
        DrawHeart(tex, new Vector2(128, 108), 34, new Color(0.98f, 0.35f, 0.48f, 1f));
        DrawLine(tex, new Vector2(108, 168), new Vector2(148, 168), ink, 6f);
    }

    static void DrawFamiliaFilhos(Texture2D tex)
    {
        var ink = Ink();
        DrawPerson(tex, 128, 205, ink, 1.15f);
        DrawPerson(tex, 88, 188, new Color(0.98f, 0.78f, 0.35f, 1f), 0.72f);
        DrawPerson(tex, 168, 188, new Color(0.98f, 0.78f, 0.35f, 1f), 0.72f);
        FillCircle(tex, new Vector2(128, 92), 16, new Color(0.95f, 0.4f, 0.35f, 1f));
    }

    static void DrawSocial(Texture2D tex)
    {
        var ink = Ink();
        FillRoundRect(tex, new Rect(48, 132, 160, 18), new Color(0.55f, 0.36f, 0.22f, 1f), 8);
        DrawPerson(tex, 78, 198, ink, 0.9f);
        DrawPerson(tex, 128, 198, new Color(0.4f, 0.75f, 0.98f, 1f), 0.9f);
        DrawPerson(tex, 178, 198, new Color(0.55f, 0.9f, 0.55f, 1f), 0.9f);
        FillCircle(tex, new Vector2(88, 124), 10, new Color(0.95f, 0.5f, 0.2f, 1f));
        FillCircle(tex, new Vector2(128, 124), 10, new Color(0.35f, 0.65f, 0.95f, 1f));
        FillCircle(tex, new Vector2(168, 124), 10, new Color(0.9f, 0.35f, 0.4f, 1f));
    }

    static void DrawSaude(Texture2D tex)
    {
        var ink = Ink();
        DrawPerson(tex, 128, 200, ink, 1f);
        DrawHeart(tex, new Vector2(128, 108), 30, new Color(0.95f, 0.28f, 0.35f, 1f));
        var pulse = new Color(0.35f, 0.92f, 0.55f, 1f);
        DrawLine(tex, new Vector2(44, 78), new Vector2(84, 78), pulse, 6f);
        DrawLine(tex, new Vector2(84, 78), new Vector2(104, 48), pulse, 6f);
        DrawLine(tex, new Vector2(104, 48), new Vector2(128, 92), pulse, 6f);
        DrawLine(tex, new Vector2(128, 92), new Vector2(152, 48), pulse, 6f);
        DrawLine(tex, new Vector2(152, 48), new Vector2(172, 78), pulse, 6f);
        DrawLine(tex, new Vector2(172, 78), new Vector2(212, 78), pulse, 6f);
    }

    static void DrawServir(Texture2D tex)
    {
        var skin = new Color(0.96f, 0.78f, 0.62f, 1f);
        FillRoundRect(tex, new Rect(72, 108, 112, 72), new Color(0.92f, 0.55f, 0.22f, 1f), 12);
        FillRoundRect(tex, new Rect(82, 118, 92, 18), new Color(0.98f, 0.85f, 0.55f, 1f), 6);
        FillCircle(tex, new Vector2(92, 178), 18, skin);
        FillCircle(tex, new Vector2(164, 178), 18, skin);
        FillRoundRect(tex, new Rect(78, 148, 100, 38), skin, 14);
    }

    static void DrawIntelectual(Texture2D tex)
    {
        var cover = new Color(0.28f, 0.48f, 0.92f, 1f);
        FillRoundRect(tex, new Rect(58, 98, 56, 78), cover, 6);
        FillRoundRect(tex, new Rect(100, 108, 56, 68), new Color(0.92f, 0.42f, 0.32f, 1f), 6);
        FillRoundRect(tex, new Rect(142, 118, 56, 58), new Color(0.35f, 0.78f, 0.48f, 1f), 6);
        for (var i = 0; i < 5; i++)
            FillRoundRect(tex, new Rect(66 + i * 8, 108 + i * 4, 40, 6), new Color(1f, 1f, 1f, 0.35f), 2);
        FillRoundRect(tex, new Rect(108, 72, 40, 22), Ink(), 10);
    }

    static void DrawFinanceiro(Texture2D tex)
    {
        var gold = new Color(0.98f, 0.82f, 0.28f, 1f);
        for (var i = 0; i < 4; i++)
            FillCircle(tex, new Vector2(98 + i * 18, 142 - i * 6), 28 - i * 3, gold);
        FillRoundRect(tex, new Rect(88, 168, 80, 48), new Color(0.42f, 0.72f, 0.52f, 1f), 10);
        DrawLine(tex, new Vector2(108, 188), new Vector2(148, 188), Ink(), 5f);
        DrawLine(tex, new Vector2(128, 178), new Vector2(128, 198), Ink(), 5f);
    }

    static void DrawCarroEscritorio(Texture2D tex)
    {
        FillRoundRect(tex, new Rect(148, 88, 68, 92), new Color(0.72f, 0.78f, 0.9f, 1f), 8);
        for (var row = 0; row < 4; row++)
        for (var col = 0; col < 2; col++)
            FillRoundRect(tex, new Rect(156 + col * 26, 98 + row * 18, 16, 12), new Color(0.9f, 0.95f, 1f, 0.9f), 3);

        var body = new Color(0.2f, 0.55f, 0.95f, 1f);
        FillRoundRect(tex, new Rect(38, 138, 118, 42), body, 16);
        FillRoundRect(tex, new Rect(58, 118, 78, 28), new Color(0.55f, 0.78f, 0.98f, 0.95f), 12);
        FillCircle(tex, new Vector2(68, 182), 16, Ink());
        FillCircle(tex, new Vector2(128, 182), 16, Ink());
        FillCircle(tex, new Vector2(68, 182), 8, new Color(0.75f, 0.78f, 0.82f, 1f));
        FillCircle(tex, new Vector2(128, 182), 8, new Color(0.75f, 0.78f, 0.82f, 1f));
        FillRoundRect(tex, new Rect(48, 152, 18, 10), new Color(1f, 0.85f, 0.2f, 1f), 4);
    }

    static void DrawEmocional(Texture2D tex)
    {
        DrawHeart(tex, new Vector2(92, 118), 36, new Color(0.95f, 0.38f, 0.42f, 1f));
        FillRoundRect(tex, new Rect(132, 88, 72, 68), new Color(0.55f, 0.48f, 0.95f, 1f), 18);
        for (var i = 0; i < 3; i++)
            FillRoundRect(tex, new Rect(142, 98 + i * 16, 52, 8), new Color(1f, 1f, 1f, 0.35f), 4);
    }

    static void DrawPerson(Texture2D tex, float cx, float feetY, Color color, float scale)
    {
        var headR = 18f * scale;
        var bodyH = 44f * scale;
        var bodyW = 34f * scale;
        FillCircle(tex, new Vector2(cx, feetY - bodyH - headR * 1.6f), headR, color);
        FillRoundRect(tex, new Rect(cx - bodyW * 0.5f, feetY - bodyH, bodyW, bodyH), color, 10);
    }

    static void DrawHeart(Texture2D tex, Vector2 center, float size, Color color)
    {
        FillCircle(tex, center + new Vector2(-size * 0.28f, size * 0.1f), size * 0.38f, color);
        FillCircle(tex, center + new Vector2(size * 0.28f, size * 0.1f), size * 0.38f, color);
        FillTriangle(tex,
            center + new Vector2(-size * 0.55f, size * 0.2f),
            center + new Vector2(size * 0.55f, size * 0.2f),
            center + new Vector2(0, -size * 0.55f),
            color);
    }

    static Color Ink() => new(0.12f, 0.14f, 0.2f, 1f);

    static void FillCircle(Texture2D tex, Vector2 center, float radius, Color color)
    {
        var r2 = radius * radius;
        var minX = Mathf.Max(0, Mathf.FloorToInt(center.x - radius));
        var maxX = Mathf.Min(Size - 1, Mathf.CeilToInt(center.x + radius));
        var minY = Mathf.Max(0, Mathf.FloorToInt(center.y - radius));
        var maxY = Mathf.Min(Size - 1, Mathf.CeilToInt(center.y + radius));
        for (var y = minY; y <= maxY; y++)
        for (var x = minX; x <= maxX; x++)
        {
            var d = (new Vector2(x, y) - center).sqrMagnitude;
            if (d <= r2)
                Blend(tex, x, y, color);
        }
    }

    static void FillRoundRect(Texture2D tex, Rect rect, Color color, float radius)
    {
        for (var y = Mathf.FloorToInt(rect.yMin); y <= Mathf.CeilToInt(rect.yMax); y++)
        for (var x = Mathf.FloorToInt(rect.xMin); x <= Mathf.CeilToInt(rect.xMax); x++)
        {
            if (x < 0 || y < 0 || x >= Size || y >= Size)
                continue;
            var inside = x >= rect.xMin + radius && x <= rect.xMax - radius
                         || y >= rect.yMin + radius && y <= rect.yMax - radius;
            if (inside || InsideRoundRect(rect, new Vector2(x, y), radius))
                Blend(tex, x, y, color);
        }
    }

    static bool InsideRoundRect(Rect r, Vector2 p, float rad)
    {
        if (p.x >= r.xMin && p.x <= r.xMax && p.y >= r.yMin && p.y <= r.yMax)
            return true;
        var corners = new[]
        {
            new Vector2(r.xMin + rad, r.yMin + rad),
            new Vector2(r.xMax - rad, r.yMin + rad),
            new Vector2(r.xMin + rad, r.yMax - rad),
            new Vector2(r.xMax - rad, r.yMax - rad),
        };
        foreach (var c in corners)
        {
            if ((p - c).sqrMagnitude <= rad * rad)
                return true;
        }

        return false;
    }

    static void FillTriangle(Texture2D tex, Vector2 a, Vector2 b, Vector2 c, Color color)
    {
        var minX = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x))));
        var maxX = Mathf.Min(Size - 1, Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x))));
        var minY = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y))));
        var maxY = Mathf.Min(Size - 1, Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y))));
        for (var y = minY; y <= maxY; y++)
        for (var x = minX; x <= maxX; x++)
        {
            var p = new Vector2(x, y);
            if (PointInTriangle(p, a, b, c))
                Blend(tex, x, y, color);
        }
    }

    static bool PointInTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
    {
        var d1 = Sign(p, a, b);
        var d2 = Sign(p, b, c);
        var d3 = Sign(p, c, a);
        var hasNeg = d1 < 0 || d2 < 0 || d3 < 0;
        var hasPos = d1 > 0 || d2 > 0 || d3 > 0;
        return !(hasNeg && hasPos);
    }

    static float Sign(Vector2 p1, Vector2 p2, Vector2 p3) =>
        (p1.x - p3.x) * (p2.y - p3.y) - (p2.x - p3.x) * (p1.y - p3.y);

    static void DrawLine(Texture2D tex, Vector2 a, Vector2 b, Color color, float width)
    {
        var steps = Mathf.CeilToInt(Vector2.Distance(a, b));
        for (var i = 0; i <= steps; i++)
        {
            var t = i / (float)steps;
            var p = Vector2.Lerp(a, b, t);
            FillCircle(tex, p, width * 0.5f, color);
        }
    }

    static void Blend(Texture2D tex, int x, int y, Color fg)
    {
        var bg = tex.GetPixel(x, y);
        var a = fg.a + bg.a * (1f - fg.a);
        if (a <= 0.0001f)
        {
            tex.SetPixel(x, y, Color.clear);
            return;
        }

        var r = (fg.r * fg.a + bg.r * bg.a * (1f - fg.a)) / a;
        var g = (fg.g * fg.a + bg.g * bg.a * (1f - fg.a)) / a;
        var b = (fg.b * fg.a + bg.b * bg.a * (1f - fg.a)) / a;
        tex.SetPixel(x, y, new Color(r, g, b, a));
    }
}
#endif
