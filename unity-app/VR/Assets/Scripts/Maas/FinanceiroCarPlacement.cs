using UnityEngine;

/// <summary>
/// Escala/posição do carro GLB importado no cenário Financeiro.
/// </summary>
[CreateAssetMenu(fileName = "FinanceiroCarPlacement", menuName = "VR/Financeiro Car Placement")]
public class FinanceiroCarPlacement : ScriptableObject
{
    public const string DefaultAssetPath = "Assets/AppData/FinanceiroCarPlacement.asset";
    public const string ResourcesPrefabName = "FinanceiroSportsCar";

    [Header("Carro GLB")]
    [Tooltip("Comprimento alvo em metros (maior = carro maior).")]
    public float targetLengthMeters = 2.35f;

    [Tooltip("Multiplicador extra de escala.")]
    public float uniformScale = 1f;

    [Tooltip("Se desligado, a orientação é detectada automaticamente (GLB em pé → no chão).")]
    public bool useManualOrientation;

    public Vector3 localEulerAngles = new(-90f, 180f, 0f);

    [HideInInspector]
    public Vector3 localPosition;

    [Header("Gaze")]
    public Vector3 gazeLocalCenter = new(0f, 0.45f, 0f);
    public Vector3 gazeSize = new(1.6f, 0.75f, 2.6f);

    static FinanceiroCarPlacement _cached;

    public static FinanceiroCarPlacement Load()
    {
        if (_cached != null)
            return _cached;

        _cached = Resources.Load<FinanceiroCarPlacement>("FinanceiroCarPlacement");
#if UNITY_EDITOR
        if (_cached == null)
            _cached = UnityEditor.AssetDatabase.LoadAssetAtPath<FinanceiroCarPlacement>(DefaultAssetPath);
#endif
        return _cached;
    }
}
