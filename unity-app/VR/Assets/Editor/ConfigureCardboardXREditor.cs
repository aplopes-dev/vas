#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.Management;

/// <summary>
/// Garante XR Plug-in Management com Cardboard para iOS/Android (vista estereoscópica no dispositivo).
/// O asset <c>XRGeneralSettingsPerBuildTarget</c> no repositório pode ficar com <c>Keys/Values</c> vazios;
/// nesse caso o loader nunca corre no telemóvel (ecrã único em vez de estéreo).
/// </summary>
public static class ConfigureCardboardXREditor
{
    const string CardboardLoaderTypeName = "Google.XR.Cardboard.XRLoader";
    const string DefaultSettingsAssetPath = "Assets/XR/XRGeneralSettingsPerBuildTarget.asset";

    /// <summary>Texto para NSCameraUsageDescription (scan QR do Cardboard).</summary>
    public const string IosCameraUsageDescription =
        "A câmara lê o código QR do Google Cardboard para ajustar as lentes do viewer VR.";

    /// <summary>GetOrCreate() do pacote XR é internal; carregamos o asset de forma pública.</summary>
    static XRGeneralSettingsPerBuildTarget LoadOrCreateSettingsAsset()
    {
        if (EditorBuildSettings.TryGetConfigObject<XRGeneralSettingsPerBuildTarget>(XRGeneralSettings.k_SettingsKey, out var per) && per != null)
            return per;

        var guids = AssetDatabase.FindAssets("t:XRGeneralSettingsPerBuildTarget");
        if (guids.Length > 0)
        {
            var path = AssetDatabase.GUIDToAssetPath(guids[0]);
            per = AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(path);
            if (per != null)
            {
                EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, per, true);
                return per;
            }
        }

        var dataPath = Path.Combine(Application.dataPath, "XR/XRGeneralSettingsPerBuildTarget.asset");
        if (File.Exists(dataPath))
        {
            per = AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(DefaultSettingsAssetPath);
            if (per != null)
            {
                EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, per, true);
                return per;
            }
        }

        if (!AssetDatabase.IsValidFolder("Assets/XR"))
            AssetDatabase.CreateFolder("Assets", "XR");

        per = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
        AssetDatabase.CreateAsset(per, DefaultSettingsAssetPath);
        EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, per, true);
        AssetDatabase.SaveAssets();
        return per;
    }

    [MenuItem("Tools/VR/Ensure Cardboard XR (iOS & Android)")]
    public static void EnsureCardboardFromMenu()
    {
        EnsureCardboardLoadersAndCamera();
        EnsureCardboardSceneSetup();
    }

    /// <summary>Batch/CI: abre o projeto com <c>-executeMethod ConfigureCardboardXREditor.BatchEnsureCardboardAndQuit</c>.</summary>
    public static void BatchEnsureCardboardAndQuit()
    {
        try
        {
            EnsureCardboardLoadersAndCamera();
        }
        finally
        {
            EditorApplication.Exit(0);
        }
    }

    /// <summary>Após reload do domínio, corrige asset XR vazio antes de o utilizador exportar.</summary>
    [InitializeOnLoadMethod]
    static void ScheduleCardboardXrSanityCheck()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;
            if (!NeedsCardboardXrRepair())
                return;
            Debug.Log("[ConfigureCardboardXR] A corrigir XR (loader Cardboard / entradas iOS e Android)…");
            EnsureCardboardLoadersAndCamera();
        };
    }

    /// <summary>Permite retrato (Bootstrap) e landscape (VR Cardboard).</summary>
    public static void ApplyPlayerOrientationSettings()
    {
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.allowedAutorotateToPortrait = true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
    }

    /// <summary>Chamado ao entrar na cena VR (runtime).</summary>
    public static void ApplyLandscapeOnlyPlayerSettings()
    {
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
    }

    /// <summary>NSCameraUsageDescription — obrigatório para <c>Api.ScanDeviceParams()</c> no iOS.</summary>
    public static void ApplyIOSPrivacyDescriptions()
    {
        if (string.IsNullOrWhiteSpace(PlayerSettings.iOS.cameraUsageDescription))
            PlayerSettings.iOS.cameraUsageDescription = IosCameraUsageDescription;
    }

    static void EnsureCardboardRuntimeInScene()
    {
        if (Object.FindAnyObjectByType<CardboardRuntime>(FindObjectsInactive.Include) != null)
            return;

        var managers = GameObject.Find("Managers");
        if (managers != null)
        {
            managers.AddComponent<CardboardRuntime>();
            EditorSceneManager.MarkSceneDirty(managers.scene);
            return;
        }

        var go = new GameObject("CardboardRuntime");
        go.AddComponent<CardboardRuntime>();
        EditorSceneManager.MarkSceneDirty(go.scene);
    }

    static bool NeedsCardboardXrRepair()
    {
        if (!EditorBuildSettings.TryGetConfigObject<XRGeneralSettingsPerBuildTarget>(XRGeneralSettings.k_SettingsKey, out var per) || per == null)
            return true;

        foreach (var group in new[] { BuildTargetGroup.iOS, BuildTargetGroup.Android })
        {
            if (!per.HasSettingsForBuildTarget(group))
                return true;
            if (!per.HasManagerSettingsForBuildTarget(group))
                return true;
            var general = per.SettingsForBuildTarget(group);
            if (general == null || general.InitManagerOnStart)
                return true;
            if (!XRPackageMetadataStore.IsLoaderAssigned(CardboardLoaderTypeName, group))
                return true;
        }

        return false;
    }

    /// <summary>Chamado também por SetupVRSceneEditor após montar a cena.</summary>
    public static void EnsureCardboardLoadersAndCamera()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("[ConfigureCardboardXR] Ignorado em Play Mode.");
            return;
        }

        ApplyPlayerOrientationSettings();
        ApplyIOSPrivacyDescriptions();

        var per = LoadOrCreateSettingsAsset();

        foreach (var group in new[] { BuildTargetGroup.iOS, BuildTargetGroup.Android })
        {
            if (!per.HasSettingsForBuildTarget(group))
                per.CreateDefaultSettingsForBuildTarget(group);

            var general = per.SettingsForBuildTarget(group);
            if (general != null)
                general.InitManagerOnStart = false;

            if (!per.HasManagerSettingsForBuildTarget(group))
                per.CreateDefaultManagerSettingsForBuildTarget(group);

            var mgr = per.ManagerSettingsForBuildTarget(group);
            if (mgr == null)
            {
                Debug.LogError("[ConfigureCardboardXR] XRManagerSettings em falta para " + group);
                continue;
            }

            if (!XRPackageMetadataStore.IsLoaderAssigned(CardboardLoaderTypeName, group))
            {
                if (!XRPackageMetadataStore.AssignLoader(mgr, CardboardLoaderTypeName, group))
                    Debug.LogError("[ConfigureCardboardXR] Falha ao atribuir loader Cardboard para " + group);
            }
        }

        EditorUtility.SetDirty(per);
        AssetDatabase.SaveAssets();

        // URP: permitir render XR nas câmaras (necessário para o pipeline estéreo)
        foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include))
        {
            var uacd = cam.GetComponent<UniversalAdditionalCameraData>();
            if (uacd != null)
                uacd.allowXRRendering = true;
        }

        Debug.Log(
            "[ConfigureCardboardXR] Cardboard XR verificado (InitManagerOnStart=false; XR arranca na MainScene). "
            + "Reexporte o Xcode se já tinha gerado build.");
    }

    /// <summary>Câmara, sala e spawn — só no Editor (não durante Build iOS).</summary>
    public static void EnsureCardboardSceneSetup()
    {
        if (EditorApplication.isPlaying)
            return;

        EnsureCardboardRuntimeInScene();
        TrainingRoomSceneFix.RebuildTrainingRoomGeometryIfNeeded();
        VRCameraSceneRestore.RestoreMainCamera(alignSpawn: true);
        SetupVRSceneEditor.AlignPlayerToTrainingRoom();
    }
}

/// <summary>Garante XR antes de cada build iOS/Android (evita export com asset vazio).</summary>
class ConfigureCardboardXrPreprocessBuild : IPreprocessBuildWithReport
{
    public int callbackOrder => -200;

    public void OnPreprocessBuild(BuildReport report)
    {
        var t = report.summary.platform;
        if (t != BuildTarget.iOS && t != BuildTarget.Android)
            return;
        if (EditorApplication.isPlaying)
            return;
        ConfigureCardboardXREditor.EnsureCardboardLoadersAndCamera();
    }
}
#endif
