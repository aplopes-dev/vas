using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Orquestra Splash → Login → Seleção de cenário → carregamento assíncrono da cena VR.
/// Vive na cena Bootstrap; não inicia Cardboard até a cena de jogo carregar.
/// </summary>
public class AppFlowController : MonoBehaviour
{
    [SerializeField]
    ScenarioCatalog scenarioCatalog;

    [SerializeField]
    SplashScreenPanel splashScreen;

    [SerializeField]
    LoginScreenPanel loginScreen;

    [SerializeField]
    ScenarioSelectPanel scenarioSelectScreen;

    [SerializeField]
    LoadingPanel loadingScreen;

    AppFlowState _state = AppFlowState.Splash;
    CancellationTokenSource _flowCts;

    public bool IsOnScenarioSelectScreen => _state == AppFlowState.ScenarioSelect;

    void Awake()
    {
        AppShellOrientation.EnterShellMode();
        AppShellTmpFonts.ApplyAllLoaded();
        if (scenarioCatalog != null)
            BindVoiceCommands(scenarioCatalog);
        WireEvents();

        if (!string.IsNullOrEmpty(AppSession.UserEmail))
            GoTo(AppFlowState.ScenarioSelect);
        else
        {
            AppSession.Clear();
            GoTo(AppFlowState.Splash);
        }
    }

    void OnDestroy()
    {
        _flowCts?.Cancel();
        _flowCts?.Dispose();
        UnwireEvents();
    }

    static void BindVoiceCommands(ScenarioCatalog catalog)
    {
        var voice = MaasVoiceCommandListener.EnsureInstance();
        if (voice != null)
            voice.BindCatalog(catalog);
    }

    void WireEvents()
    {
        if (splashScreen != null)
            splashScreen.AdvanceRequested += OnSplashAdvance;

        if (loginScreen != null)
            loginScreen.SubmitRequested += OnLoginSubmit;

        if (scenarioSelectScreen != null)
        {
            scenarioSelectScreen.ScenarioChosen += OnScenarioChosen;
            scenarioSelectScreen.LogoutRequested += OnLogout;
        }
    }

    void UnwireEvents()
    {
        if (splashScreen != null)
            splashScreen.AdvanceRequested -= OnSplashAdvance;

        if (loginScreen != null)
            loginScreen.SubmitRequested -= OnLoginSubmit;

        if (scenarioSelectScreen != null)
        {
            scenarioSelectScreen.ScenarioChosen -= OnScenarioChosen;
            scenarioSelectScreen.LogoutRequested -= OnLogout;
        }
    }

    void GoTo(AppFlowState state)
    {
        _state = state;

        splashScreen?.SetVisible(state == AppFlowState.Splash);
        loginScreen?.SetVisible(state == AppFlowState.Login);
        scenarioSelectScreen?.SetVisible(state == AppFlowState.ScenarioSelect);
        loadingScreen?.SetVisible(state == AppFlowState.LoadingGame);

        if (state == AppFlowState.Splash)
        {
            splashScreen?.ResetTimer();
            splashScreen?.SetSubtitle("Experiência VR");
        }

        if (state == AppFlowState.Login)
            loginScreen?.ClearError();

        if (state == AppFlowState.ScenarioSelect)
        {
            scenarioSelectScreen?.SetWelcome(AppSession.UserDisplayName);
            if (scenarioCatalog != null)
            {
                scenarioSelectScreen?.BindCatalog(scenarioCatalog);
                BindVoiceCommands(scenarioCatalog);
            }

            MaasVoiceCommandListener.EnsureInstance()?.RestartListeningForScenarioSelect();
        }
    }

    void OnSplashAdvance() => GoTo(AppFlowState.Login);

    async void OnLoginSubmit(string email, string password)
    {
        if (_state != AppFlowState.Login)
            return;

        loginScreen?.SetBusy(true);
        loginScreen?.ClearError();

        _flowCts?.Cancel();
        _flowCts = new CancellationTokenSource();

        try
        {
            var result = await MockAuthService.SignInAsync(email, password, _flowCts.Token);
            if (!result.Success)
            {
                loginScreen?.SetError(result.ErrorMessage);
                return;
            }

            AppSession.UserDisplayName = result.DisplayName;
            AppSession.UserEmail = result.Email;
            GoTo(AppFlowState.ScenarioSelect);
        }
        catch (System.OperationCanceledException)
        {
            // ignorar
        }
        finally
        {
            loginScreen?.SetBusy(false);
        }
    }

    void OnScenarioChosen(ScenarioDefinition scenario) => LaunchScenario(scenario);

    /// <summary>Entrada por voz na tela de seleção (ou fallback sem UI).</summary>
    public void LaunchScenarioFromVoice(ScenarioDefinition scenario)
    {
        if (_state != AppFlowState.ScenarioSelect && _state != AppFlowState.LoadingGame)
            return;

        LaunchScenario(scenario);
    }

    void LaunchScenario(ScenarioDefinition scenario)
    {
        if (scenario == null || string.IsNullOrEmpty(scenario.sceneName))
        {
            Debug.LogWarning("[AppFlow] Cenário sem sceneName.");
            return;
        }

        AppSession.SelectedScenario = scenario;
        AppShellOrientation.LeaveShellMode();
        GoTo(AppFlowState.LoadingGame);
        LoadGameSceneAsync(scenario.sceneName);
    }

    void OnLogout()
    {
        _flowCts?.Cancel();
        AppSession.Clear();
        GoTo(AppFlowState.Login);
    }

    async void LoadGameSceneAsync(string sceneName)
    {
        loadingScreen?.SetProgress(0f, "Preparando VR…");

        var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
        if (op == null)
        {
            Debug.LogError($"[AppFlow] Cena não encontrada: {sceneName}. Adicione em Build Settings.");
            GoTo(AppFlowState.ScenarioSelect);
            return;
        }

        op.allowSceneActivation = false;

        while (op.progress < 0.9f)
        {
            loadingScreen?.SetProgress(op.progress / 0.9f, "Carregando experiência…");
            await Awaitable.NextFrameAsync();
        }

        loadingScreen?.SetProgress(1f, "Iniciando…");
        op.allowSceneActivation = true;

        while (!op.isDone)
            await Awaitable.NextFrameAsync();
    }
}
