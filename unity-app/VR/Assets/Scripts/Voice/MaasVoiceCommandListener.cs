using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Escuta comandos de voz: «SAIR» volta ao menu; nome da área (ex. «SERVIR») abre o cenário.
/// </summary>
[DisallowMultipleComponent]
public class MaasVoiceCommandListener : MonoBehaviour
{
    public const string DefaultObjectName = "MaasVoiceCommandListener";

    [SerializeField]
    ScenarioCatalog scenarioCatalog;

    [SerializeField]
    float commandCooldownSeconds = 1.4f;

    [SerializeField]
    bool logRecognizedPhrases = true;

    VrSessionExit _vrExit;
    float _lastCommandTime;
    VoiceListenMode _mode = VoiceListenMode.Off;

    enum VoiceListenMode
    {
        Off,
        ScenarioSelect,
        VrGame
    }

    public static MaasVoiceCommandListener EnsureInstance()
    {
        var existing = FindAnyObjectByType<MaasVoiceCommandListener>();
        if (existing != null)
            return existing;

        var go = new GameObject(DefaultObjectName);
        DontDestroyOnLoad(go);
        return go.AddComponent<MaasVoiceCommandListener>();
    }

    void Awake()
    {
        foreach (var other in FindObjectsByType<MaasVoiceCommandListener>())
        {
            if (other != null && other != this)
            {
                Destroy(gameObject);
                return;
            }
        }

        DontDestroyOnLoad(gameObject);
        name = DefaultObjectName;
        VrSpeechRecognizer.SetListenerObjectName(name);
        VrSpeechRecognizer.PhraseRecognized += OnPhraseRecognized;
        SceneManager.sceneLoaded += OnSceneLoaded;
        RefreshModeForActiveScene();
    }

    void OnDestroy()
    {
        VrSpeechRecognizer.PhraseRecognized -= OnPhraseRecognized;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        VrSpeechRecognizer.StopListening();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode) => RefreshModeForActiveScene();

    public void BindCatalog(ScenarioCatalog catalog) => scenarioCatalog = catalog;

    public void RegisterVrExit(VrSessionExit exit) => _vrExit = exit;

    public void RefreshModeForActiveScene()
    {
        var scene = SceneManager.GetActiveScene().name;
        if (scene == AppSceneNames.Bootstrap)
        {
            _mode = VoiceListenMode.ScenarioSelect;
            _vrExit = null;
        }
        else if (scene == AppSceneNames.MaasVrScene || scene == "FinanceiroScene" || scene == AppSceneNames.MainScene)
        {
            _mode = VoiceListenMode.VrGame;
            if (_vrExit == null)
                _vrExit = FindAnyObjectByType<VrSessionExit>();
        }
        else
        {
            _mode = VoiceListenMode.Off;
        }

        if (_mode == VoiceListenMode.Off)
            VrSpeechRecognizer.StopListening();
        else
            VrSpeechRecognizer.RestartListening();
    }

    /// <summary>Chamar quando a lista de cenários ficar visível (Bootstrap).</summary>
    public void RestartListeningForScenarioSelect()
    {
        _mode = VoiceListenMode.ScenarioSelect;
        _vrExit = null;
        VrSpeechRecognizer.RestartListening();
    }

    void OnPhraseRecognized(string phrase)
    {
        if (_mode == VoiceListenMode.Off || MaasScenarioLoader.IsLoading)
            return;

        if (Time.unscaledTime - _lastCommandTime < commandCooldownSeconds)
            return;

        var catalog = ResolveCatalog();
        if (catalog == null)
        {
            if (logRecognizedPhrases)
                Debug.LogWarning($"[MaasVoice] Catálogo em falta; ignorou «{phrase}».");
            return;
        }

        var allowExit = _mode == VoiceListenMode.VrGame;
        var command = MaasVoiceCommandResolver.Resolve(phrase, catalog, allowExit);
        if (command.Kind == MaasVoiceCommandResolver.CommandKind.None)
            return;

        if (logRecognizedPhrases)
            Debug.Log($"[MaasVoice] «{phrase}» → {command.Kind}" +
                      (command.Scenario != null ? $" ({command.Scenario.displayName})" : string.Empty));

        _lastCommandTime = Time.unscaledTime;

        switch (command.Kind)
        {
            case MaasVoiceCommandResolver.CommandKind.ExitToScenarioSelect:
                if (_mode == VoiceListenMode.VrGame && _vrExit != null)
                    _vrExit.ExitToMenu();
                break;

            case MaasVoiceCommandResolver.CommandKind.OpenScenario:
                if (command.Scenario == null)
                    break;

                if (_mode == VoiceListenMode.ScenarioSelect)
                {
                    var flow = Object.FindAnyObjectByType<AppFlowController>();
                    if (flow == null || !flow.IsOnScenarioSelectScreen)
                        return;

                    MaasScenarioLoader.Load(command.Scenario);
                }
                else if (_mode == VoiceListenMode.VrGame)
                {
                    MaasScenarioLoader.Load(command.Scenario);
                }

                break;
        }
    }

    ScenarioCatalog ResolveCatalog()
    {
        if (scenarioCatalog != null)
            return scenarioCatalog;

#if UNITY_EDITOR
        scenarioCatalog = UnityEditor.AssetDatabase.LoadAssetAtPath<ScenarioCatalog>(
            "Assets/AppData/ScenarioCatalog.asset");
#endif
        return scenarioCatalog;
    }

    /// <summary>Chamado pelo plugin iOS via UnitySendMessage.</summary>
    public void OnNativeSpeechResult(string phrase) => VrSpeechRecognizer.DispatchPhrase(phrase);

#if UNITY_EDITOR
    /// <summary>Simula voz no Editor (menu de debug ou testes).</summary>
    public void SimulatePhrase(string phrase) => OnPhraseRecognized(phrase);

    void Update()
    {
        if (_mode == VoiceListenMode.Off)
            return;

        var keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.escapeKey.wasPressedThisFrame)
            OnPhraseRecognized("SAIR");

        if (keyboard.digit1Key.wasPressedThisFrame)
            OnPhraseRecognized("ESPIRITUAL");
        if (keyboard.digit7Key.wasPressedThisFrame)
            OnPhraseRecognized("SERVIR");
        if (keyboard.digit9Key.wasPressedThisFrame)
            OnPhraseRecognized("FINANCEIRO");
    }
#endif
}
