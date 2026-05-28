using UnityEngine;

/// <summary>
/// Mantém materiais glTF/URP do carro importado; só corrige shaders em falha (rosa).
/// </summary>
public static class FinanceiroGlbMaterials
{
    static Shader _urpLit;

    public static void EnsureCompatible(GameObject root)
    {
        if (root == null)
            return;

        foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            var mats = renderer.sharedMaterials;
            var changed = false;

            for (var i = 0; i < mats.Length; i++)
            {
                var mat = mats[i];
                if (mat == null || IsSupportedMaterial(mat))
                    continue;

                mats[i] = UpgradeToUrpLit(mat);
                changed = true;
            }

            if (changed)
                renderer.sharedMaterials = mats;
        }
    }

    public static bool IsSupportedMaterial(Material mat)
    {
        if (mat == null)
            return false;

        var shader = mat.shader;
        if (shader == null || !shader.isSupported)
            return false;

        if (shader.name.StartsWith("Hidden/") || shader.name.Contains("InternalError"))
            return false;

        var n = shader.name;
        if (n.Contains("glTF", System.StringComparison.OrdinalIgnoreCase))
            return true;

        if (n.Contains("Universal", System.StringComparison.OrdinalIgnoreCase)
            || n.Contains("URP", System.StringComparison.OrdinalIgnoreCase))
            return true;

        if (n.StartsWith("Shader Graphs/", System.StringComparison.Ordinal))
            return true;

        // Built-in Standard ainda pode renderizar texturas em alguns imports.
        return n is "Standard" or "Standard (Specular setup)";
    }

    static Material UpgradeToUrpLit(Material source)
    {
        var urpLit = GetUrpLitShader();
        if (urpLit == null)
            return source;

        var dest = new Material(urpLit);
        CopyBaseColorAndMap(source, dest);
        CopyNormalMap(source, dest);
        CopyMetallicSmoothness(source, dest);
        return dest;
    }

    static void CopyBaseColorAndMap(Material from, Material to)
    {
        var color = Color.white;
        if (from.HasProperty("_BaseColor"))
            color = from.GetColor("_BaseColor");
        else if (from.HasProperty("_Color"))
            color = from.GetColor("_Color");

        if (to.HasProperty("_BaseColor"))
            to.SetColor("_BaseColor", color);
        if (to.HasProperty("_Color"))
            to.SetColor("_Color", color);

        var tex = GetTexture(from, "_BaseMap", "_MainTex", "baseColorTexture");
        if (tex != null && to.HasProperty("_BaseMap"))
            to.SetTexture("_BaseMap", tex);

        CopyScaleOffset(from, to, "_BaseMap", "_MainTex", "baseColorTexture");
    }

    static void CopyNormalMap(Material from, Material to)
    {
        var tex = GetTexture(from, "_BumpMap", "_NormalMap", "normalTexture");
        if (tex == null || !to.HasProperty("_BumpMap"))
            return;

        to.SetTexture("_BumpMap", tex);
        if (from.HasProperty("_BumpScale") && to.HasProperty("_BumpScale"))
            to.SetFloat("_BumpScale", from.GetFloat("_BumpScale"));
    }

    static void CopyMetallicSmoothness(Material from, Material to)
    {
        if (from.HasProperty("_Metallic") && to.HasProperty("_Metallic"))
            to.SetFloat("_Metallic", from.GetFloat("_Metallic"));

        if (from.HasProperty("_Smoothness") && to.HasProperty("_Smoothness"))
            to.SetFloat("_Smoothness", from.GetFloat("_Smoothness"));
        else if (from.HasProperty("_Glossiness") && to.HasProperty("_Smoothness"))
            to.SetFloat("_Smoothness", from.GetFloat("_Glossiness"));

        var metallicTex = GetTexture(from, "_MetallicGlossMap", "metallicRoughnessTexture");
        if (metallicTex != null && to.HasProperty("_MetallicGlossMap"))
            to.SetTexture("_MetallicGlossMap", metallicTex);
    }

    static Texture GetTexture(Material mat, params string[] propertyNames)
    {
        foreach (var name in propertyNames)
        {
            if (mat.HasProperty(name))
            {
                var tex = mat.GetTexture(name);
                if (tex != null)
                    return tex;
            }
        }

        return null;
    }

    static void CopyScaleOffset(Material from, Material to, params string[] propertyNames)
    {
        foreach (var name in propertyNames)
        {
            if (!from.HasProperty(name) || !to.HasProperty(name))
                continue;

            to.SetTextureScale(name, from.GetTextureScale(name));
            to.SetTextureOffset(name, from.GetTextureOffset(name));
            return;
        }
    }

    static Shader GetUrpLitShader()
    {
        if (_urpLit != null)
            return _urpLit;

        _urpLit = Shader.Find("Universal Render Pipeline/Lit");
        return _urpLit;
    }
}
