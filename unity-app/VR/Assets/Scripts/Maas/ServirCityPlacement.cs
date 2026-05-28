using UnityEngine;

/// <summary>
/// Escala e orientação do GLB new_york_city no cenário Servir.
/// </summary>
[CreateAssetMenu(fileName = "ServirCityPlacement", menuName = "VR/Servir City Placement")]
public class ServirCityPlacement : ScriptableObject
{
    public const string DefaultAssetPath = "Assets/AppData/ServirCityPlacement.asset";
    public const string ResourcesPrefabName = "ServirNewYorkCity";

    [Tooltip("Maior dimensão horizontal alvo do cenário (metros).")]
    public float targetHorizontalMeters = 72f;

    public float uniformScale = 1f;

    public bool useManualOrientation;

    public Vector3 localEulerAngles = new(-90f, 0f, 0f);

    [Tooltip("Rotação extra no Y (°).")]
    public float additionalYawDegrees;

    [Header("Spawn na rua")]
    public float spawnOffsetFromCenterX = -18f;
    public float spawnOffsetFromCenterZ = 6f;

    [Header("Gaze")]
    public Vector3 gazeLocalCenter = Vector3.zero;
    public Vector3 gazeSize = new(12f, 8f, 12f);

    static ServirCityPlacement _cached;

    public static ServirCityPlacement Load()
    {
        if (_cached != null)
            return _cached;

        _cached = Resources.Load<ServirCityPlacement>("ServirCityPlacement");
#if UNITY_EDITOR
        if (_cached == null)
            _cached = UnityEditor.AssetDatabase.LoadAssetAtPath<ServirCityPlacement>(DefaultAssetPath);
#endif
        return _cached;
    }
}
