using UnityEngine;

/// <summary>
/// Materiais do showroom Financeiro (carro esportivo, acentos dourado/verde).
/// </summary>
public static class FinanceiroShowcaseMaterials
{
    static Material _floor;
    static Material _wall;
    static Material _ceiling;
    static Material _emissiveGold;
    static Material _startPad;
    static Material _carPaint;
    static Material _carGlass;
    static Material _wheel;
    static Material _trim;
    static Material _skyDome;

    public static Material Floor => _floor ??= PremiumShowcaseMaterials.CreateSolidMaterial("FIN_Floor",
        new Color(0.06f, 0.09f, 0.12f), 0.82f, 0.35f);

    public static Material Wall => _wall ??= PremiumShowcaseMaterials.CreateSolidMaterial("FIN_Wall",
        new Color(0.1f, 0.14f, 0.2f), 0.25f, 0.05f);

    public static Material Ceiling => _ceiling ??= PremiumShowcaseMaterials.CreateSolidMaterial("FIN_Ceiling",
        new Color(0.04f, 0.06f, 0.09f), 0.15f, 0f);

    public static Material EmissiveGold => _emissiveGold ??= PremiumShowcaseMaterials.CreateSolidMaterial("FIN_Gold",
        new Color(1f, 0.82f, 0.28f), 0.9f, 0.55f);

    public static Material StartPad => _startPad ??= PremiumShowcaseMaterials.CreateSolidMaterial("FIN_Start",
        new Color(0.28f, 0.88f, 0.55f), 0.75f, 0.2f);

    public static Material CarPaint => _carPaint ??= PremiumShowcaseMaterials.CreateSolidMaterial("FIN_CarPaint",
        new Color(0.92f, 0.12f, 0.14f), 0.92f, 0.72f);

    public static Material CarGlass => _carGlass ??= PremiumShowcaseMaterials.CreateSolidMaterial("FIN_Glass",
        new Color(0.12f, 0.16f, 0.22f), 0.95f, 0.15f);

    public static Material Wheel => _wheel ??= PremiumShowcaseMaterials.CreateSolidMaterial("FIN_Wheel",
        new Color(0.08f, 0.08f, 0.09f), 0.35f, 0.05f);

    public static Material Trim => _trim ??= PremiumShowcaseMaterials.CreateSolidMaterial("FIN_Trim",
        new Color(0.75f, 0.78f, 0.82f), 0.88f, 0.9f);

    public static Material SkyDome => _skyDome ??= PremiumShowcaseMaterials.SkyDome;
}
