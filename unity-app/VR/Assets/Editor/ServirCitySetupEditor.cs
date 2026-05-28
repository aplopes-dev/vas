#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Gera prefab da cidade Servir via bake direto (GLB grande não passa pelo importador de assets).
/// </summary>
public static class ServirCitySetupEditor
{
    const string ImportedModelsFolder = "Assets/ImportedModels";
    const string DefaultGlbName = "new_york_city.glb";
    const string PrefabsFolder = "Assets/Prefabs";
    const string ResourcesFolder = "Assets/Resources";
    const string PrefabFileName = "ServirNewYorkCity.prefab";

    [MenuItem("Tools/VR/Servir NYC — Isolar GLB (evitar crash do importador)")]
    public static void QuarantineServirGlbMenu()
    {
        if (EditorCompilationGuard.IsEditorBusyForBake())
            return;

        var glbPath = FindCityGlbSourcePath();
        if (string.IsNullOrEmpty(glbPath))
        {
            EditorUtility.DisplayDialog(
                "Servir NYC",
                $"Não encontrei {DefaultGlbName} em {ImportedModelsFolder}.",
                "OK");
            return;
        }

        if (!ServirCityGlbQuarantine.QuarantineAndMirrorToStreaming(glbPath))
        {
            EditorUtility.DisplayDialog("Servir NYC", "Não foi possível isolar o GLB.", "OK");
            return;
        }

        EditorUtility.DisplayDialog(
            "Servir NYC",
            "O ficheiro foi renomeado para .glb.off (o Unity deixa de importá-lo).\n\n" +
            "Agora execute: Tools/VR/Setup Servir NYC City GLB…",
            "OK");
    }

    [MenuItem("Tools/VR/Repair Servir NYC GLB Import")]
    public static void RepairServirCityGlbImport()
    {
        if (EditorCompilationGuard.IsEditorBusyForBake())
            return;

        var glbPath = FindCityGlbSourcePath();
        if (string.IsNullOrEmpty(glbPath))
        {
            EditorUtility.DisplayDialog(
                "Servir NYC",
                $"Coloque {DefaultGlbName} em {ImportedModelsFolder}.",
                "OK");
            return;
        }

        if (IsUnityGlbImporterPath(glbPath))
            ServirCityGlbQuarantine.QuarantineAndMirrorToStreaming(glbPath);

        SetupFromGlb(FindCityGlbSourcePath());
    }

    [MenuItem("Tools/VR/Setup Servir NYC City GLB…")]
    public static void SetupServirCityMenu()
    {
        if (EditorCompilationGuard.IsEditorBusyForBake())
            return;

        var glbPath = FindCityGlbSourcePath();
        if (string.IsNullOrEmpty(glbPath))
        {
            var picked = EditorUtility.OpenFilePanel(
                "Escolher cidade (.glb)",
                Path.GetFullPath(ImportedModelsFolder),
                "glb");

            if (string.IsNullOrEmpty(picked))
                return;

            if (!AssetDatabase.IsValidFolder(ImportedModelsFolder))
                AssetDatabase.CreateFolder("Assets", "ImportedModels");

            var dest = Path.Combine(ImportedModelsFolder, Path.GetFileName(picked)).Replace('\\', '/');
            File.Copy(picked, dest, true);
            AssetDatabase.Refresh();
            glbPath = dest;
        }

        if (IsUnityGlbImporterPath(glbPath))
        {
            var isolate = EditorUtility.DisplayDialog(
                "Servir NYC",
                "GLBs grandes costumam crashar o importador do Unity.\n\n" +
                "Isolar o ficheiro (.glb.off) antes de gerar o prefab?",
                "Sim, isolar",
                "Continuar sem isolar");

            if (isolate)
            {
                ServirCityGlbQuarantine.QuarantineAndMirrorToStreaming(glbPath);
                glbPath = FindCityGlbSourcePath();
            }
        }

        RunSetupFromGlb(glbPath);
    }

    /// <summary>Entrada para bake automático e menus (não bloqueia compilação).</summary>
    public static void RunSetupFromGlb(string glbPath) => SetupFromGlb(glbPath);

    /// <summary>Caminho relativo ao projeto do GLB no disco (importado ou em quarentena).</summary>
    public static string FindCityGlbSourcePath()
    {
        var candidates = new[]
        {
            $"{ImportedModelsFolder}/{DefaultGlbName}{ServirCityGlbQuarantine.QuarantinedSuffix}",
            ServirCityGlbQuarantine.StreamingGlbRelative,
            $"{ImportedModelsFolder}/{DefaultGlbName}",
        };

        var projectRoot = Path.GetDirectoryName(Application.dataPath) ?? "";
        foreach (var rel in candidates)
        {
            var full = Path.Combine(projectRoot, rel.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(full))
                return rel.Replace('\\', '/');
        }

        return null;
    }

    static void SetupFromGlb(string glbProjectPath)
    {
        glbProjectPath = glbProjectPath?.Replace('\\', '/');
        if (string.IsNullOrEmpty(glbProjectPath))
        {
            Debug.LogError("[ServirCity] Nenhum GLB encontrado.");
            return;
        }

        ServirCityGlbDirectBake.BeginBake(glbProjectPath, (ok, source) =>
        {
            if (!ok || source == null)
            {
                EditorUtility.DisplayDialog(
                    "Servir NYC",
                    "Bake direto falhou.\n\n" +
                    "1. Feche apps pesados e tente de novo.\n" +
                    "2. Use: Servir NYC — Isolar GLB.\n" +
                    "3. Veja erros na Console.",
                    "OK");
                return;
            }

            SavePrefabFromBake(glbProjectPath, source);
        });
    }

    static void SavePrefabFromBake(string glbProjectPath, GameObject source)
    {
        if (!AssetDatabase.IsValidFolder(PrefabsFolder))
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder(ResourcesFolder))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder("Assets/AppData"))
            AssetDatabase.CreateFolder("Assets", "AppData");

        source.name = "ServirNewYorkCity";
        var fitRoot = new GameObject("Environment_Fit").transform;
        source.transform.SetParent(fitRoot, false);
        try
        {
            var placement = LoadOrCreatePlacement();
            AutoFitPlacement(source.transform, fitRoot, placement, out var cityBounds);

            placement.spawnOffsetFromCenterX = -Mathf.Max(cityBounds.extents.x * 0.35f, 12f);
            placement.spawnOffsetFromCenterZ = cityBounds.extents.z * 0.15f;
            placement.gazeLocalCenter = Vector3.zero;
            placement.gazeSize = cityBounds.size * 0.4f;

            var prefabPath = $"{PrefabsFolder}/{PrefabFileName}";
            var resourcesPath = $"{ResourcesFolder}/{PrefabFileName}";
            PrefabUtility.SaveAsPrefabAsset(source, prefabPath);
            PrefabUtility.SaveAsPrefabAsset(
                AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath),
                resourcesPath);

            SyncPlacementToResources(placement);

            EditorUtility.SetDirty(placement);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (IsUnityGlbImporterPath(glbProjectPath))
                ServirCityGlbQuarantine.QuarantineAndMirrorToStreaming(glbProjectPath);

            Debug.Log(
                $"[ServirCity] Prefab criado (bake direto, sem importador de assets).\n" +
                $"• Fonte: {glbProjectPath}\n" +
                $"• Prefab: {resourcesPath}\n" +
                $"• Escala horizontal: {placement.targetHorizontalMeters:F1} m\n" +
                "Teste: Bootstrap → SERVIR.");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(fitRoot.gameObject);
        }
    }

    static void AutoFitPlacement(Transform city, Transform environmentRoot, ServirCityPlacement placement, out Bounds cityBounds)
    {
        placement.targetHorizontalMeters = 72f;
        placement.uniformScale = 1f;
        placement.useManualOrientation = false;
        placement.additionalYawDegrees = 0f;

        city.localRotation = Quaternion.identity;
        city.localScale = Vector3.one;
        city.localPosition = Vector3.zero;

        placement.localEulerAngles = FinanceiroCarOrientation.ResolveLayFlatEuler(city);
        city.localRotation = Quaternion.Euler(placement.localEulerAngles);

        var horizontal = Mathf.Max(CalculateRendererBounds(city).size.x, CalculateRendererBounds(city).size.z);
        if (horizontal > 0.001f)
            city.localScale = Vector3.one * (placement.targetHorizontalMeters / horizontal);

        cityBounds = CalculateRendererBounds(city);
        var centerLocal = environmentRoot.InverseTransformPoint(cityBounds.center);
        var minLocal = environmentRoot.InverseTransformPoint(cityBounds.min);
        city.localPosition = new Vector3(-centerLocal.x, -minLocal.y, -centerLocal.z);
        cityBounds = CalculateRendererBounds(city);
    }

    static ServirCityPlacement LoadOrCreatePlacement()
    {
        var placement = AssetDatabase.LoadAssetAtPath<ServirCityPlacement>(ServirCityPlacement.DefaultAssetPath);
        if (placement != null)
            return placement;

        placement = ScriptableObject.CreateInstance<ServirCityPlacement>();
        AssetDatabase.CreateAsset(placement, ServirCityPlacement.DefaultAssetPath);
        return placement;
    }

    static void SyncPlacementToResources(ServirCityPlacement placement)
    {
        var path = $"{ResourcesFolder}/ServirCityPlacement.asset";
        var res = AssetDatabase.LoadAssetAtPath<ServirCityPlacement>(path);
        if (res == null)
        {
            res = ScriptableObject.CreateInstance<ServirCityPlacement>();
            AssetDatabase.CreateAsset(res, path);
        }

        EditorUtility.CopySerialized(placement, res);
        EditorUtility.SetDirty(res);
    }

    /// <summary>
    /// Batch/CI: <c>-batchmode -quit -executeMethod ServirCitySetupEditor.BatchSetupServirCityAndQuit</c>
    /// </summary>
    public static void BatchSetupServirCityAndQuit()
    {
        var glbPath = FindCityGlbSourcePath();
        if (string.IsNullOrEmpty(glbPath))
        {
            Debug.LogError("[ServirCity] GLB não encontrado para bake em batch.");
            EditorApplication.Exit(1);
            return;
        }

        if (IsUnityGlbImporterPath(glbPath))
            ServirCityGlbQuarantine.QuarantineAndMirrorToStreaming(glbPath);

        glbPath = FindCityGlbSourcePath();
        var finished = false;
        var exitCode = 1;

        ServirCityGlbDirectBake.BeginBake(glbPath, (ok, source) =>
        {
            try
            {
                if (ok && source != null)
                {
                    SavePrefabFromBake(glbPath, source);
                    exitCode = 0;
                }
                else
                {
                    Debug.LogError("[ServirCity] Bake em batch falhou.");
                }
            }
            finally
            {
                finished = true;
            }
        });

        EditorApplication.update += PumpBatchBake;

        void PumpBatchBake()
        {
            if (!finished)
                return;

            EditorApplication.update -= PumpBatchBake;
            EditorApplication.Exit(exitCode);
        }
    }

    static bool IsUnityGlbImporterPath(string path)
    {
        if (string.IsNullOrEmpty(path) || ServirCityGlbQuarantine.IsQuarantined(path))
            return false;

        return path.EndsWith(".glb", System.StringComparison.OrdinalIgnoreCase);
    }

    static Bounds CalculateRendererBounds(Transform root)
    {
        var renderers = root.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            return new Bounds(root.position, Vector3.one);

        var bounds = renderers[0].bounds;
        for (var i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        return bounds;
    }
}
#endif
