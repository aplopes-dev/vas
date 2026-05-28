#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Gera os 11 cenários MAAS e o catálogo para o Bootstrap.
/// </summary>
public static class MaasScenarioCatalogEditor
{
    const string CatalogPath = "Assets/AppData/ScenarioCatalog.asset";
    const string ScenariosFolder = "Assets/AppData/Scenarios/MaaS";

    static readonly string[] ObsoleteMobilityScenarioIds =
    {
        "maas_transporte_publico",
        "maas_mobilidade_ativa",
        "maas_partilha_veiculos",
        "maas_estacionamento",
        "maas_hubs",
        "maas_a_pedido",
        "maas_bileticacao",
        "maas_informacao",
        "maas_sustentavel",
    };

    [MenuItem("Tools/VR/Apagar Cenários MAAS de Mobilidade (Obsoletos)")]
    public static void DeleteObsoleteMobilityScenariosMenu()
    {
        var removed = DeleteObsoleteMobilityScenarios();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[MaasScenarioCatalog] Removidos {removed} asset(s) obsoleto(s) de mobilidade.");
    }

    public static ScenarioCatalog EnsureMaasCatalog()
    {
        MaasAreaIconGenerator.EnsureGenerated();
        DeleteObsoleteMobilityScenarios();

        if (!AssetDatabase.IsValidFolder("Assets/AppData/Scenarios"))
            AssetDatabase.CreateFolder("Assets/AppData", "Scenarios");
        if (!AssetDatabase.IsValidFolder(ScenariosFolder))
            AssetDatabase.CreateFolder("Assets/AppData/Scenarios", "MaaS");

        var list = new ScenarioDefinition[MaasAreaDefinitions.All.Length];
        for (var i = 0; i < MaasAreaDefinitions.All.Length; i++)
        {
            var area = MaasAreaDefinitions.All[i];
            var path = $"{ScenariosFolder}/{area.Id}.asset";
            var def = AssetDatabase.LoadAssetAtPath<ScenarioDefinition>(path);
            if (def == null)
            {
                def = ScriptableObject.CreateInstance<ScenarioDefinition>();
                AssetDatabase.CreateAsset(def, path);
            }

            def.scenarioId = area.Id;
            def.areaCode = area.Code;
            def.displayName = area.Title;
            def.description = area.Description;
            def.accentColor = area.Accent;
            def.sceneName = AppSceneNames.MaasVrScene;
            def.thumbnail = MaasAreaIconGenerator.LoadIcon(area.Id);
            EditorUtility.SetDirty(def);
            list[i] = def;
        }

        var catalog = AssetDatabase.LoadAssetAtPath<ScenarioCatalog>(CatalogPath);
        if (catalog == null)
        {
            catalog = ScriptableObject.CreateInstance<ScenarioCatalog>();
            AssetDatabase.CreateAsset(catalog, CatalogPath);
        }

        catalog.scenarios = list;
        EditorUtility.SetDirty(catalog);
        return catalog;
    }

    /// <returns>Quantidade de assets apagados.</returns>
    public static int DeleteObsoleteMobilityScenarios()
    {
        var removed = 0;
        foreach (var id in ObsoleteMobilityScenarioIds)
        {
            var path = $"{ScenariosFolder}/{id}.asset";
            if (!AssetDatabase.LoadAssetAtPath<ScenarioDefinition>(path))
                continue;

            if (AssetDatabase.DeleteAsset(path))
                removed++;
        }

        return removed;
    }
}
#endif
