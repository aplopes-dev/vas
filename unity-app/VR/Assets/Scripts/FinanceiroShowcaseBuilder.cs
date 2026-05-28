using UnityEngine;

/// <summary>
/// Mantido por compatibilidade; delega para <see cref="MaasAreaShowcaseBuilder"/>.
/// </summary>
public static class FinanceiroShowcaseBuilder
{
    public const int MinVisibleMeshCount = MaasShowcasePrimitives.MinVisibleMeshCount;
    public const string SportsCarRootName = MaasShowcasePrimitives.FocusRootName;
    public const string InteractableCarName = MaasShowcasePrimitives.InteractableFocusName;

    public static int CountMeshRenderersUnder(Transform root) =>
        MaasAreaShowcaseBuilder.CountMeshRenderersUnder(root);

    public static void RebuildUnder(Transform environmentRoot) =>
        MaasAreaShowcaseBuilder.RebuildUnder(environmentRoot, "maas_financeiro");
}
