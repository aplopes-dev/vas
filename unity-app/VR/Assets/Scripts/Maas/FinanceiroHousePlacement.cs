using UnityEngine;

/// <summary>
/// Escala e orientação da casa GLB no cenário Financeiro.
/// </summary>
[CreateAssetMenu(fileName = "FinanceiroHousePlacement", menuName = "VR/Financeiro House Placement")]
public class FinanceiroHousePlacement : ScriptableObject
{
    public const string DefaultAssetPath = "Assets/AppData/FinanceiroHousePlacement.asset";
    public const string ResourcesPrefabName = "FinanceiroModernHouse";

    [Tooltip("Maior dimensão horizontal alvo (metros).")]
    public float targetHorizontalMeters = 11f;

    public float uniformScale = 1f;

    [Tooltip("Se desligado, orientação automática (mesma lógica do carro).")]
    public bool useManualOrientation;

    public Vector3 localEulerAngles = new(-90f, 180f, 0f);

    [Tooltip("Rotação extra no Y (°), horário visto de cima = +90).")]
    public float additionalYawDegrees = 90f;

    [Header("Carro na entrada")]
    [Tooltip("Distância do carro à face da casa voltada para a aproximação (-X).")]
    public float carGapFromApproachFaceMeters = 0.85f;

    static FinanceiroHousePlacement _cached;

    public static FinanceiroHousePlacement Load()
    {
        if (_cached != null)
            return _cached;

        _cached = Resources.Load<FinanceiroHousePlacement>("FinanceiroHousePlacement");
#if UNITY_EDITOR
        if (_cached == null)
            _cached = UnityEditor.AssetDatabase.LoadAssetAtPath<FinanceiroHousePlacement>(DefaultAssetPath);
#endif
        return _cached;
    }
}
