using UnityEngine;

/// <summary>
/// Materiais URP Lit com texturas procedurais (funciona no Editor e no iPhone sem assets externos).
/// </summary>
public static class PremiumShowcaseMaterials
{
    static Material _floor;
    static Material _wallNorth;
    static Material _wallSide;
    static Material _ceiling;
    static Material _emissive;
    static Material _pedestal;
    static Material _startPad;
    static Material _cube;
    static Material _sphere;
    static Material _cylinder;
    static Material _accent;
    static Material _skyDome;

    public static Material Floor => _floor ??= CreateTiled("PS_Floor",
        MakeChecker(256, new Color(0.12f, 0.14f, 0.22f), new Color(0.22f, 0.75f, 0.92f)), 3f, 0.35f, 0.08f);

    public static Material WallNorth => _wallNorth ??= CreateTiled("PS_WallN",
        MakeVerticalGradient(128, new Color(0.45f, 0.28f, 0.72f), new Color(0.12f, 0.16f, 0.28f)), 2f, 0.15f, 0f);

    public static Material WallSide => _wallSide ??= CreateTiled("PS_WallS",
        MakeVerticalGradient(128, new Color(0.18f, 0.55f, 0.68f), new Color(0.1f, 0.14f, 0.24f)), 2f, 0.15f, 0f);

    public static Material Ceiling => _ceiling ??= CreateSolid("PS_Ceiling", new Color(0.08f, 0.1f, 0.16f), 0.2f, 0f);

    public static Material EmissiveStrip => _emissive ??= CreateEmissive("PS_Emissive", new Color(0.4f, 0.95f, 1f), 2.2f);

    public static Material Pedestal => _pedestal ??= CreateSolid("PS_Pedestal", new Color(0.75f, 0.78f, 0.85f), 0.75f, 0.25f);

    public static Material StartPad => _startPad ??= CreateEmissive("PS_Start", new Color(0.35f, 1f, 0.65f), 1.4f);

    public static Material Cube => _cube ??= CreateSolid("PS_Cube", new Color(1f, 0.42f, 0.28f), 0.55f, 0.05f);

    public static Material Sphere => _sphere ??= CreateSolid("PS_Sphere", new Color(0.35f, 0.95f, 0.55f), 0.65f, 0.1f);

    public static Material Cylinder => _cylinder ??= CreateSolid("PS_Cylinder", new Color(0.55f, 0.45f, 1f), 0.6f, 0.08f);

    public static Material AccentDecor => _accent ??= CreateSolid("PS_Accent", new Color(1f, 0.78f, 0.25f), 0.5f, 0.15f);

    public static Material SkyDome => _skyDome ??= CreateUnlit("PS_Sky",
        MakeVerticalGradient(256, new Color(0.35f, 0.55f, 0.95f), new Color(0.05f, 0.07f, 0.14f)));

    static Shader LitShader
    {
        get
        {
            var s = Shader.Find("Universal Render Pipeline/Lit");
            return s != null ? s : Shader.Find("Standard");
        }
    }

    static Shader UnlitShader
    {
        get
        {
            var s = Shader.Find("Universal Render Pipeline/Unlit");
            return s != null ? s : Shader.Find("Unlit/Color");
        }
    }

    public static Material CreateSolidMaterial(string name, Color color, float smoothness = 0.35f, float metallic = 0.08f) =>
        CreateSolid(name, color, smoothness, metallic);

    static Material CreateSolid(string name, Color color, float smoothness, float metallic)
    {
        var mat = new Material(LitShader) { name = name };
        SetBase(mat, color);
        SetSurface(mat, smoothness, metallic);
        return mat;
    }

    static Material CreateTiled(string name, Texture2D tex, float scale, float smoothness, float metallic)
    {
        var mat = new Material(LitShader) { name = name };
        SetBase(mat, Color.white);
        if (tex != null)
        {
            mat.mainTexture = tex;
            mat.SetTexture("_BaseMap", tex);
            mat.SetTextureScale("_BaseMap", new Vector2(scale, scale));
        }

        SetSurface(mat, smoothness, metallic);
        return mat;
    }

    static Material CreateEmissive(string name, Color color, float intensity)
    {
        var mat = new Material(LitShader) { name = name };
        SetBase(mat, color * 0.35f);
        mat.EnableKeyword("_EMISSION");
        var em = color * intensity;
        mat.SetColor("_EmissionColor", em);
        if (mat.HasProperty("_EmissiveColor"))
            mat.SetColor("_EmissiveColor", em);
        SetSurface(mat, 0.85f, 0.1f);
        return mat;
    }

    static Material CreateUnlit(string name, Texture2D tex)
    {
        var mat = new Material(UnlitShader) { name = name };
        if (tex != null)
        {
            mat.mainTexture = tex;
            if (mat.HasProperty("_BaseMap"))
                mat.SetTexture("_BaseMap", tex);
        }

        return mat;
    }

    static void SetBase(Material mat, Color color)
    {
        mat.color = color;
        if (mat.HasProperty("_BaseColor"))
            mat.SetColor("_BaseColor", color);
    }

    static void SetSurface(Material mat, float smoothness, float metallic)
    {
        if (mat.HasProperty("_Smoothness"))
            mat.SetFloat("_Smoothness", smoothness);
        if (mat.HasProperty("_Metallic"))
            mat.SetFloat("_Metallic", metallic);
    }

    static Texture2D MakeChecker(int size, Color a, Color b)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Repeat;
        var cells = 8;
        var cell = size / cells;
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var cx = x / cell;
                var cy = y / cell;
                tex.SetPixel(x, y, (cx + cy) % 2 == 0 ? a : b);
            }
        }

        tex.Apply();
        return tex;
    }

    static Texture2D MakeVerticalGradient(int height, Color top, Color bottom)
    {
        var tex = new Texture2D(4, height, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        for (var y = 0; y < height; y++)
        {
            var c = Color.Lerp(bottom, top, y / (float)(height - 1));
            for (var x = 0; x < 4; x++)
                tex.SetPixel(x, y, c);
        }

        tex.Apply();
        return tex;
    }
}
