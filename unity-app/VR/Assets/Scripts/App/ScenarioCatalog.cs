using UnityEngine;

/// <summary>
/// Lista de cenários disponíveis (mock até existir backend).
/// </summary>
[CreateAssetMenu(fileName = "ScenarioCatalog", menuName = "VR/Scenario Catalog")]
public class ScenarioCatalog : ScriptableObject
{
    public ScenarioDefinition[] scenarios = { };
}
