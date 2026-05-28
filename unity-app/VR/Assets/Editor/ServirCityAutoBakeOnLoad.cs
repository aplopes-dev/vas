#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Gera ServirNewYorkCity.prefab na primeira abertura do projeto se ainda não existir.
/// </summary>
[UnityEditor.InitializeOnLoad]
static class ServirCityAutoBakeOnLoad
{
    const string PrefabResourcesPath = "Assets/Resources/ServirNewYorkCity.prefab";

    static ServirCityAutoBakeOnLoad()
    {
        EditorApplication.delayCall += TryBakeOnce;
    }

    static void TryBakeOnce()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += TryBakeOnce;
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabResourcesPath) != null)
            return;

        var glbPath = ServirCitySetupEditor.FindCityGlbSourcePath();
        if (string.IsNullOrEmpty(glbPath))
            return;

        Debug.Log("[ServirCity] Prefab em falta — bake automático (1–3 min)…");
        ServirCitySetupEditor.RunSetupFromGlb(glbPath);
    }
}
#endif
