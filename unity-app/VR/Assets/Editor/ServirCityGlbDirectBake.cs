#if UNITY_EDITOR
using System;
using System.IO;
using System.Threading.Tasks;
using GLTFast;
using GLTFast.Logging;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Carrega GLB grande no Editor via frames (main thread), sem bloquear a compilação.
/// </summary>
public static class ServirCityGlbDirectBake
{
    static BakeState s_State;

    public static bool IsBaking => s_State != null;

    public static void BeginBake(string projectRelativePath, Action<bool, GameObject> onComplete)
    {
        if (s_State != null)
        {
            Debug.LogWarning("[ServirCity] Já existe um bake em curso.");
            onComplete?.Invoke(false, null);
            return;
        }

        projectRelativePath = projectRelativePath?.Replace('\\', '/');
        var fullPath = string.IsNullOrEmpty(projectRelativePath)
            ? null
            : Path.GetFullPath(Path.Combine(Application.dataPath, "..", projectRelativePath));

        if (string.IsNullOrEmpty(fullPath) || !File.Exists(fullPath))
        {
            Debug.LogError($"[ServirCity] Ficheiro não encontrado: {fullPath}");
            onComplete?.Invoke(false, null);
            return;
        }

        s_State = new BakeState
        {
            FullPath = fullPath,
            OnComplete = onComplete,
            Phase = BakePhase.ReadFile,
        };

        EditorApplication.update += OnEditorUpdate;
    }

    static void OnEditorUpdate()
    {
        if (s_State == null)
        {
            EditorApplication.update -= OnEditorUpdate;
            return;
        }

        try
        {
            switch (s_State.Phase)
            {
                case BakePhase.ReadFile:
                    EditorUtility.DisplayProgressBar("Servir NYC", "A ler ficheiro GLB…", 0.1f);
                    s_State.Bytes = File.ReadAllBytes(s_State.FullPath);
                    s_State.FileUri = new Uri(s_State.FullPath);
                    s_State.Logger = new CollectingLogger();
                    s_State.Gltf = new GltfImport(null, new UninterruptedDeferAgent(), null, s_State.Logger);
                    s_State.ImportSettings = new ImportSettings
                    {
                        NodeNameMethod = NameImportMethod.OriginalUnique,
                        GenerateMipMaps = false,
                        AnimationMethod = AnimationMethod.Mecanim,
                        TexturesReadable = false,
                    };
                    s_State.LoadTask = s_State.Gltf.Load(s_State.Bytes, s_State.FileUri, s_State.ImportSettings);
                    s_State.Phase = BakePhase.WaitLoad;
                    EditorUtility.DisplayProgressBar("Servir NYC", "A carregar GLB (1–3 min)…", 0.25f);
                    break;

                case BakePhase.WaitLoad:
                    if (!s_State.LoadTask.IsCompleted)
                        return;

                    if (s_State.LoadTask.IsFaulted)
                    {
                        Debug.LogException(s_State.LoadTask.Exception);
                        Finish(false, null);
                        return;
                    }

                    if (!s_State.LoadTask.Result)
                    {
                        LogImportErrors(s_State.Logger, "Load");
                        Finish(false, null);
                        return;
                    }

                    s_State.Root = new GameObject("ServirNewYorkCity");
                    var instantiationSettings = new InstantiationSettings
                    {
                        SceneObjectCreation = SceneObjectCreation.WhenMultipleRootNodes,
                    };
                    s_State.Instantiator = new GameObjectInstantiator(
                        s_State.Gltf, s_State.Root.transform, s_State.Logger, instantiationSettings);
                    s_State.InstantiateTask = s_State.Gltf.InstantiateMainSceneAsync(s_State.Instantiator);
                    s_State.Phase = BakePhase.WaitInstantiate;
                    EditorUtility.DisplayProgressBar("Servir NYC", "A instanciar geometria…", 0.6f);
                    break;

                case BakePhase.WaitInstantiate:
                    if (!s_State.InstantiateTask.IsCompleted)
                        return;

                    if (s_State.InstantiateTask.IsFaulted)
                    {
                        Debug.LogException(s_State.InstantiateTask.Exception);
                        Finish(false, null);
                        return;
                    }

                    if (!s_State.InstantiateTask.Result)
                    {
                        LogImportErrors(s_State.Logger, "InstantiateMainScene");
                        Finish(false, null);
                        return;
                    }

                    FinanceiroGlbMaterials.EnsureCompatible(s_State.Root);
                    Finish(true, s_State.Root);
                    break;
            }
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            Finish(false, null);
        }
    }

    static void Finish(bool success, GameObject root)
    {
        var callback = s_State?.OnComplete;
        if (!success && root != null)
            UnityEngine.Object.DestroyImmediate(root);

        s_State = null;
        EditorApplication.update -= OnEditorUpdate;
        EditorUtility.ClearProgressBar();
        callback?.Invoke(success, root);
    }

    static void LogImportErrors(CollectingLogger logger, string stage)
    {
        if (logger == null || logger.Count == 0)
        {
            Debug.LogError($"[ServirCity] Falha em {stage} (sem detalhes no log).");
            return;
        }

        foreach (var item in logger.Items)
            Debug.LogError($"[ServirCity] {stage}: {item}");
    }

    enum BakePhase
    {
        ReadFile,
        WaitLoad,
        WaitInstantiate,
    }

    sealed class BakeState
    {
        public string FullPath;
        public byte[] Bytes;
        public Uri FileUri;
        public CollectingLogger Logger;
        public GltfImport Gltf;
        public ImportSettings ImportSettings;
        public Task<bool> LoadTask;
        public Task<bool> InstantiateTask;
        public GameObjectInstantiator Instantiator;
        public GameObject Root;
        public BakePhase Phase;
        public Action<bool, GameObject> OnComplete;
    }
}
#endif
