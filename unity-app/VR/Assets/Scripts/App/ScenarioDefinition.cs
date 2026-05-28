using UnityEngine;

/// <summary>
/// Um cenário jogável (mapeia para uma cena Unity).
/// </summary>
[CreateAssetMenu(fileName = "ScenarioDefinition", menuName = "VR/Scenario Definition")]
public class ScenarioDefinition : ScriptableObject
{
    [Tooltip("Identificador estável (ex.: training_room).")]
    public string scenarioId = "training_room";

    public string displayName = "Sala de treino";

    [Tooltip("Código curto exibido no card (ex.: 01).")]
    public string areaCode = "01";

    public Color accentColor = new(0.36f, 0.88f, 1f, 1f);

    [TextArea(2, 4)]
    public string description = "Experiência de gaze com três objetos.";

    [Tooltip("Cena em Build Settings (ex.: MainScene).")]
    public string sceneName = AppSceneNames.MainScene;

    public Sprite thumbnail;
}
