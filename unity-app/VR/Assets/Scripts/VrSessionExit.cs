using System.Collections;
using Google.XR.Cardboard;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Sai da sessão VR: para o XR e volta à cena Bootstrap (mantém login mock em AppSession).
/// Ativa por gaze no alvo configurado ou botão fechar do Cardboard no dispositivo.
/// </summary>
public class VrSessionExit : MonoBehaviour
{
    [SerializeField]
    string menuSceneName = AppSceneNames.Bootstrap;

    [SerializeField]
    bool listenForCardboardCloseButton = true;

    bool _exiting;

    [SerializeField]
    VrExitWorldButton worldExitButton;

    void Start()
    {
        EnsureExitControls();
    }

    void EnsureExitControls()
    {
        var cam = Camera.main;
        if (cam == null)
            return;

        var gaze = cam.GetComponent<GazePointer>();
        if (gaze == null)
            return;

        var canvas = GameObject.Find(VrHudBuilder.CanvasObjectName);
        if (canvas != null)
        {
            VrHudBuilder.PlaceCanvasInFrontOfSpawn(canvas.transform);
            VrHudBuilder.EnsureMinimalExitLabel(canvas.transform);
        }

        worldExitButton = VrExitWorldButton.Ensure(this, gaze);

        var voice = MaasVoiceCommandListener.EnsureInstance();
        voice?.RegisterVrExit(this);
        var entry = FindAnyObjectByType<GameSceneEntry>();
        if (entry != null)
            voice?.BindCatalog(entry.ScenarioCatalog);
        voice?.RefreshModeForActiveScene();
    }

    void OnDestroy()
    {
    }

    void Update()
    {
        if (_exiting || !listenForCardboardCloseButton)
            return;

#if !UNITY_EDITOR
        if (CardboardXRLifecycle.IsRunning && Api.IsCloseButtonPressed)
            ExitToMenu();
#endif
    }

    public void ExitToMenu()
    {
        if (_exiting)
            return;

        _exiting = true;
        StartCoroutine(ExitRoutine());
    }

    IEnumerator ExitRoutine()
    {
        CardboardXRLifecycle.StopXR();
        AppSession.SelectedScenario = null;
        AppShellOrientation.EnterShellMode();

        var op = SceneManager.LoadSceneAsync(menuSceneName, LoadSceneMode.Single);
        if (op == null)
        {
            Debug.LogError($"[VrSessionExit] Cena não encontrada: {menuSceneName}");
            _exiting = false;
            yield break;
        }

        while (!op.isDone)
            yield return null;
    }
}
