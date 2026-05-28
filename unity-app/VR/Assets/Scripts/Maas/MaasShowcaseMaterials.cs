using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Materiais por área MAAS (acento + variantes).
/// </summary>
public static class MaasShowcaseMaterials
{
    static readonly Dictionary<Color, Material> FloorCache = new();
    static readonly Dictionary<Color, Material> WallCache = new();
    static readonly Dictionary<Color, Material> GlowCache = new();
    static readonly Dictionary<Color, Material> SolidCache = new();

    public static Material Floor(Color accent) => Get(FloorCache, accent, 0.35f, 0.08f);
    public static Material Wall(Color accent) => Get(WallCache, accent, 0.15f, 0.12f);
    public static Material Ceiling(Color accent) => Get(SolidCache, accent * 0.35f, 0.1f, 0.02f);
    public static Material StartPad(Color accent) => Get(GlowCache, accent, 0.55f, 0.15f);
    public static Material AccentGlow(Color accent) => Get(GlowCache, accent, 0.85f, 0.35f);
    public static Material Solid(Color accent, float smooth = 0.65f, float metal = 0.12f) =>
        Get(SolidCache, accent, smooth, metal);

    static Material Get(Dictionary<Color, Material> cache, Color accent, float smooth, float metal)
    {
        if (cache.TryGetValue(accent, out var mat))
            return mat;

        mat = PremiumShowcaseMaterials.CreateSolidMaterial($"Maas_{accent}", accent, smooth, metal);
        cache[accent] = mat;
        return mat;
    }
}
