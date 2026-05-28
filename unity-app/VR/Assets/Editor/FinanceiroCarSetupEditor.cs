#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Importa um .glb para o cenário Financeiro (prefab em Resources + ajuste de escala).
/// Requer o pacote com.unity.cloud.gltfast para importar .glb.
/// </summary>
public static class FinanceiroCarSetupEditor
{
    const string ImportedModelsFolder = "Assets/ImportedModels";
    const string DefaultCarGlbName = "car-bmw.glb";
    const string DefaultHouseGlbName = "house-modern.glb";
    const string PrefabsFolder = "Assets/Prefabs";
    const string ResourcesFolder = "Assets/Resources";
    const string CarPrefabFileName = "FinanceiroSportsCar.prefab";
    const string HousePrefabFileName = "FinanceiroModernHouse.prefab";

    [MenuItem("Tools/VR/Setup Financeiro GLB Car…")]
    public static void SetupFinanceiroGlbCarMenu()
    {
        var glbPath = FindCarGlbPath();
        if (string.IsNullOrEmpty(glbPath))
        {
            var picked = EditorUtility.OpenFilePanel(
                "Escolher carro (.glb)",
                Path.GetFullPath(ImportedModelsFolder),
                "glb");

            if (string.IsNullOrEmpty(picked))
                return;

            EnsureImportedModelsFolder();

            var dest = Path.Combine(ImportedModelsFolder, Path.GetFileName(picked));
            File.Copy(picked, dest, true);
            glbPath = dest.Replace('\\', '/');
        }

        SetupCarFromGlb(glbPath);
    }

    [MenuItem("Tools/VR/Setup Financeiro GLB House…")]
    public static void SetupFinanceiroGlbHouseMenu()
    {
        var glbPath = FindHouseGlbPath();
        if (string.IsNullOrEmpty(glbPath))
        {
            var picked = EditorUtility.OpenFilePanel(
                "Escolher casa (.glb)",
                Path.GetFullPath(ImportedModelsFolder),
                "glb");

            if (string.IsNullOrEmpty(picked))
                return;

            EnsureImportedModelsFolder();
            var dest = Path.Combine(ImportedModelsFolder, Path.GetFileName(picked));
            File.Copy(picked, dest, true);
            glbPath = dest.Replace('\\', '/');
        }

        SetupHouseFromGlb(glbPath);
    }

    [MenuItem("Tools/VR/Setup Financeiro Scene (House + Car)…")]
    public static void SetupFinanceiroSceneMenu()
    {
        var housePath = FindHouseGlbPath();
        if (string.IsNullOrEmpty(housePath))
        {
            Debug.LogError("[Financeiro] Coloque house-modern.glb em Assets/ImportedModels/");
            return;
        }

        SetupHouseFromGlb(housePath);

        var carPath = FindCarGlbPath();
        if (string.IsNullOrEmpty(carPath))
        {
            Debug.LogWarning("[Financeiro] Carro GLB não encontrado; só a casa foi configurada.");
            return;
        }

        SetupCarFromGlb(carPath);
        Debug.Log("[Financeiro] Casa + carro configurados. Teste: Bootstrap → Financeiro.");
    }

    public static string FindCarGlbPath() => FindGlbByName(DefaultCarGlbName);

    public static string FindHouseGlbPath() => FindGlbByName(DefaultHouseGlbName);

    static string FindGlbByName(string fileName)
    {
        var preferred = $"{ImportedModelsFolder}/{fileName}";
        if (File.Exists(preferred))
            return preferred;

        return null;
    }

    static void EnsureImportedModelsFolder()
    {
        if (!AssetDatabase.IsValidFolder(ImportedModelsFolder))
            AssetDatabase.CreateFolder("Assets", "ImportedModels");
    }

    static void SetupCarFromGlb(string glbAssetPath)
    {
        glbAssetPath = glbAssetPath.Replace('\\', '/');
        EnsureGlbImporter(glbAssetPath);
        AssetDatabase.ImportAsset(glbAssetPath, ImportAssetOptions.ForceUpdate);

        var source = LoadModelRoot(glbAssetPath);
        if (source == null)
        {
            Debug.LogError(
                $"[FinanceiroCar] Não foi possível carregar modelo em {glbAssetPath}.\n" +
                "• Confirme que o pacote «com.unity.cloud.gltfast» está instalado (Package Manager).\n" +
                "• Apague o .meta do .glb, clique no ficheiro e reimporte.\n" +
                "• Alternativa: exporte o carro como .fbx para ImportedModels e use o FBX no lugar.");
            return;
        }

        if (!AssetDatabase.IsValidFolder(PrefabsFolder))
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder(ResourcesFolder))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder("Assets/AppData"))
            AssetDatabase.CreateFolder("Assets", "AppData");

        var temp = Object.Instantiate(source);
        temp.name = "FinanceiroSportsCar";
        var fitRoot = new GameObject("MaasFocus_Fit").transform;
        temp.transform.SetParent(fitRoot, false);
        try
        {
            var placement = LoadOrCreatePlacement();
            AutoFitPlacement(temp.transform, fitRoot, placement);

            var prefabPath = $"{PrefabsFolder}/{CarPrefabFileName}";
            var resourcesPath = $"{ResourcesFolder}/{CarPrefabFileName}";
            SavePrefab(temp, prefabPath);
            SavePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath), resourcesPath);

            SyncPlacementToResources(placement);

            EditorUtility.SetDirty(placement);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log(
                $"[FinanceiroCar] Carro GLB configurado.\n" +
                $"• Fonte: {glbAssetPath}\n" +
                $"• Prefab: {resourcesPath}\n" +
                $"• Escala: {placement.uniformScale:F3}\n" +
                "Teste: Bootstrap → Financeiro.");
        }
        finally
        {
            Object.DestroyImmediate(fitRoot.gameObject);
        }
    }

    /// <summary>
    /// .glb com DefaultImporter não é modelo — força reimportação após instalar glTFast.
    /// </summary>
    public static void EnsureGlbImporterPublic(string assetPath) => EnsureGlbImporter(assetPath);

    /// <summary>
    /// Reimporta .glb com glTFast (meta corrompido após crash do importador).
    /// </summary>
    public static bool RepairGlbImport(string assetPath, bool largeAsset = false)
    {
        assetPath = assetPath.Replace('\\', '/');
        if (!File.Exists(assetPath))
            return false;

        var needsRepair = !HasValidGltfMeta(assetPath);
        if (!needsRepair)
        {
            var importer = AssetImporter.GetAtPath(assetPath);
            needsRepair = importer != null && importer.GetType().Name == "DefaultImporter";
        }

        if (!needsRepair)
            return true;

        WriteGltfastMeta(assetPath, largeAsset);
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<GameObject>(assetPath) != null
               || AssetDatabase.LoadAllAssetsAtPath(assetPath).Any(o => o is GameObject);
    }

    static bool HasValidGltfMeta(string assetPath)
    {
        var metaPath = assetPath + ".meta";
        if (!File.Exists(metaPath))
            return false;

        var text = File.ReadAllText(metaPath);
        return text.Contains("ScriptedImporter:") && text.Contains("715df9372183c47e389bb6e19fbc3b52");
    }

    static void WriteGltfastMeta(string assetPath, bool largeAsset)
    {
        var metaPath = assetPath + ".meta";
        var guid = "00000000000000000000000000000000";
        if (File.Exists(metaPath))
        {
            foreach (var line in File.ReadAllLines(metaPath))
            {
                if (line.StartsWith("guid: "))
                {
                    guid = line.Substring("guid: ".Length).Trim();
                    break;
                }
            }
        }
        else
        {
            guid = GUID.Generate().ToString();
        }

        var mipMaps = largeAsset ? 0 : 1;
        var meta = $@"fileFormatVersion: 2
guid: {guid}
ScriptedImporter:
  internalIDToNameTable: []
  externalObjects: {{}}
  serializedVersion: 2
  userData: 
  assetBundleName: 
  assetBundleVariant: 
  script: {{fileID: 11500000, guid: 715df9372183c47e389bb6e19fbc3b52, type: 3}}
  editorImportSettings:
    generateSecondaryUVSet: 0
  importSettings:
    nodeNameMethod: 1
    animationMethod: 2
    generateMipMaps: {mipMaps}
    texturesReadable: 0
    defaultMinFilterMode: 9729
    defaultMagFilterMode: 9729
    anisotropicFilterLevel: 1
  instantiationSettings:
    mask: -1
    layer: 0
    skinUpdateWhenOffscreen: 1
    lightIntensityFactor: 1
    sceneObjectCreation: 2
  assetDependencies: []
  reportItems: []
";
        File.WriteAllText(metaPath, meta);
        Debug.LogWarning(
            $"[VR] Meta glTFast restaurado para {assetPath}. Reimportação em curso…");
    }

    static void EnsureGlbImporter(string assetPath)
    {
        if (RepairGlbImport(assetPath, IsLargeGlb(assetPath)))
            return;

        Debug.LogWarning(
            $"[FinanceiroCar] {assetPath} ainda não importou como modelo. " +
            "Feche outros apps pesados, aguarde o Unity terminar e use Tools/VR/Repair Servir NYC GLB Import.");
    }

    static bool IsLargeGlb(string assetPath)
    {
        try
        {
            var info = new FileInfo(assetPath);
            return info.Exists && info.Length > 50_000_000;
        }
        catch
        {
            return false;
        }
    }

    static GameObject LoadModelRoot(string assetPath)
    {
        var direct = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (direct != null)
            return direct;

        GameObject bestRoot = null;
        var bestChildCount = -1;

        foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(assetPath))
        {
            if (obj is not GameObject go || string.IsNullOrEmpty(go.name))
                continue;

            if (go.name.StartsWith("__") || go.name == "Asset")
                continue;

            var childCount = go.transform.childCount;
            if (childCount > bestChildCount)
            {
                bestChildCount = childCount;
                bestRoot = go;
            }
        }

        if (bestRoot != null)
            return bestRoot;

        var main = AssetDatabase.LoadMainAssetAtPath(assetPath);
        if (main is GameObject mainGo)
            return mainGo;

        return AssembleFromMeshes(assetPath);
    }

    static GameObject AssembleFromMeshes(string assetPath)
    {
        var meshes = AssetDatabase.LoadAllAssetsAtPath(assetPath).OfType<Mesh>().ToArray();
        if (meshes.Length == 0)
            return null;

        var root = new GameObject(Path.GetFileNameWithoutExtension(assetPath));
        foreach (var mesh in meshes)
        {
            if (mesh == null)
                continue;

            var part = new GameObject(mesh.name);
            part.transform.SetParent(root.transform, false);
            var filter = part.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            part.AddComponent<MeshRenderer>();
        }

        return root;
    }

    static FinanceiroCarPlacement LoadOrCreatePlacement()
    {
        var placement = AssetDatabase.LoadAssetAtPath<FinanceiroCarPlacement>(FinanceiroCarPlacement.DefaultAssetPath);
        if (placement != null)
            return placement;

        placement = ScriptableObject.CreateInstance<FinanceiroCarPlacement>();
        AssetDatabase.CreateAsset(placement, FinanceiroCarPlacement.DefaultAssetPath);
        return placement;
    }

    static void AutoFitPlacement(Transform car, Transform focusRoot, FinanceiroCarPlacement placement)
    {
        placement.targetLengthMeters = 2.35f;
        placement.uniformScale = 1f;
        placement.useManualOrientation = false;
        placement.localPosition = Vector3.zero;

        car.localRotation = Quaternion.identity;
        car.localScale = Vector3.one;
        car.localPosition = Vector3.zero;

        placement.localEulerAngles = FinanceiroCarOrientation.ResolveLayFlatEuler(car);
        car.localRotation = Quaternion.Euler(placement.localEulerAngles);

        var horizontal = Mathf.Max(CalculateRendererBounds(car).size.x, CalculateRendererBounds(car).size.z);
        if (horizontal > 0.001f)
            car.localScale = Vector3.one * (placement.targetLengthMeters / horizontal);

        CenterCarOnFloor(car, focusRoot);

        var bounds = CalculateRendererBounds(car);
        placement.gazeLocalCenter = focusRoot.InverseTransformPoint(bounds.center);
        placement.gazeSize = bounds.size + new Vector3(0.12f, 0.08f, 0.12f);
    }

    static void CenterCarOnFloor(Transform car, Transform focusRoot)
    {
        var bounds = CalculateRendererBounds(car);
        var centerLocal = focusRoot.InverseTransformPoint(bounds.center);
        var minLocal = focusRoot.InverseTransformPoint(bounds.min);
        car.localPosition = new Vector3(-centerLocal.x, -minLocal.y, -centerLocal.z);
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

    static void SyncPlacementToResources(FinanceiroCarPlacement placement)
    {
        var path = $"{ResourcesFolder}/FinanceiroCarPlacement.asset";
        var res = AssetDatabase.LoadAssetAtPath<FinanceiroCarPlacement>(path);
        if (res == null)
        {
            res = ScriptableObject.CreateInstance<FinanceiroCarPlacement>();
            AssetDatabase.CreateAsset(res, path);
        }

        EditorUtility.CopySerialized(placement, res);
        EditorUtility.SetDirty(res);
    }

    static void SavePrefab(GameObject source, string path) =>
        PrefabUtility.SaveAsPrefabAsset(source, path);

    static void SetupHouseFromGlb(string glbAssetPath)
    {
        glbAssetPath = glbAssetPath.Replace('\\', '/');
        EnsureGlbImporter(glbAssetPath);
        AssetDatabase.ImportAsset(glbAssetPath, ImportAssetOptions.ForceUpdate);

        var source = LoadModelRoot(glbAssetPath);
        if (source == null)
        {
            Debug.LogError($"[FinanceiroHouse] Não foi possível carregar {glbAssetPath}");
            return;
        }

        EnsureImportedModelsFolder();
        if (!AssetDatabase.IsValidFolder(PrefabsFolder))
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder(ResourcesFolder))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder("Assets/AppData"))
            AssetDatabase.CreateFolder("Assets", "AppData");

        var temp = Object.Instantiate(source);
        temp.name = "FinanceiroModernHouse";
        var fitRoot = new GameObject("Environment_Fit").transform;
        temp.transform.SetParent(fitRoot, false);
        try
        {
            var placement = LoadOrCreateHousePlacement();
            AutoFitHousePlacement(temp.transform, fitRoot, placement);

            var prefabPath = $"{PrefabsFolder}/{HousePrefabFileName}";
            var resourcesPath = $"{ResourcesFolder}/{HousePrefabFileName}";
            SavePrefab(temp, prefabPath);
            SavePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath), resourcesPath);
            SyncHousePlacementToResources(placement);

            EditorUtility.SetDirty(placement);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log(
                $"[FinanceiroHouse] Casa GLB configurada.\n" +
                $"• Fonte: {glbAssetPath}\n" +
                $"• Prefab: {resourcesPath}\n" +
                $"• Escala horizontal: {placement.targetHorizontalMeters:F2} m");
        }
        finally
        {
            Object.DestroyImmediate(fitRoot.gameObject);
        }
    }

    static FinanceiroHousePlacement LoadOrCreateHousePlacement()
    {
        var placement = AssetDatabase.LoadAssetAtPath<FinanceiroHousePlacement>(
            FinanceiroHousePlacement.DefaultAssetPath);
        if (placement != null)
            return placement;

        placement = ScriptableObject.CreateInstance<FinanceiroHousePlacement>();
        AssetDatabase.CreateAsset(placement, FinanceiroHousePlacement.DefaultAssetPath);
        return placement;
    }

    static void AutoFitHousePlacement(Transform house, Transform environmentRoot, FinanceiroHousePlacement placement)
    {
        placement.targetHorizontalMeters = 11f;
        placement.uniformScale = 1f;
        placement.useManualOrientation = false;
        placement.carGapFromApproachFaceMeters = 0.85f;
        placement.additionalYawDegrees = 90f;

        house.localRotation = Quaternion.identity;
        house.localScale = Vector3.one;
        house.localPosition = Vector3.zero;

        placement.localEulerAngles = FinanceiroCarOrientation.ResolveLayFlatEuler(house);
        placement.localEulerAngles.y += placement.additionalYawDegrees;
        house.localRotation = Quaternion.Euler(placement.localEulerAngles);

        var horizontal = Mathf.Max(CalculateRendererBounds(house).size.x, CalculateRendererBounds(house).size.z);
        if (horizontal > 0.001f)
            house.localScale = Vector3.one * (placement.targetHorizontalMeters / horizontal);

        var bounds = CalculateRendererBounds(house);
        var centerLocal = environmentRoot.InverseTransformPoint(bounds.center);
        var minLocal = environmentRoot.InverseTransformPoint(bounds.min);
        house.localPosition = new Vector3(-centerLocal.x, -minLocal.y, -centerLocal.z);
    }

    static void SyncHousePlacementToResources(FinanceiroHousePlacement placement)
    {
        var path = $"{ResourcesFolder}/FinanceiroHousePlacement.asset";
        var res = AssetDatabase.LoadAssetAtPath<FinanceiroHousePlacement>(path);
        if (res == null)
        {
            res = ScriptableObject.CreateInstance<FinanceiroHousePlacement>();
            AssetDatabase.CreateAsset(res, path);
        }

        EditorUtility.CopySerialized(placement, res);
        EditorUtility.SetDirty(res);
    }
}
#endif
