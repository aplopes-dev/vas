using UnityEngine;

/// <summary>
/// Obtém o sprite do ícone de uma área MAAS (asset ou Resources).
/// </summary>
public static class ScenarioThumbnailResolver
{
    public static Sprite Resolve(ScenarioDefinition scenario)
    {
        if (scenario == null)
            return null;

        if (scenario.thumbnail != null)
            return scenario.thumbnail;

        if (string.IsNullOrEmpty(scenario.scenarioId))
            return null;

        return Resources.Load<Sprite>($"MaasAreaIcons/{scenario.scenarioId}");
    }
}
