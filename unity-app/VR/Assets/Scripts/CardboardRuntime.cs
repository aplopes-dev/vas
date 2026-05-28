using System.Collections;
using Google.XR.Cardboard;
using UnityEngine;
using UnityEngine.XR.Management;

/// <summary>
/// Cardboard em landscape: bloqueia retrato e chama <see cref="Api.UpdateScreenParams"/> por frame.
/// </summary>
[DisallowMultipleComponent]
public class CardboardRuntime : MonoBehaviour
{
    void Awake()
    {
        ApplyLandscapeOnly();
        CardboardHeadTracking.EnsureOnMainCamera();

#if UNITY_EDITOR
        if (GetComponent<DesktopPlaySimulator>() == null)
            gameObject.AddComponent<DesktopPlaySimulator>();
#endif
    }

    void Start()
    {
        AppShellOrientation.LeaveShellMode();
        ApplyLandscapeOnly();
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Screen.brightness = 1f;

        TrainingRoomRuntimeEnsure.EnsureVisibleEnvironment();
        MaasVoiceCommandListener.EnsureInstance()?.RefreshModeForActiveScene();

#if !UNITY_EDITOR
        if (!Api.HasDeviceParams())
            Api.ScanDeviceParams();
#endif

        StartCoroutine(StartupRoutine());
#if UNITY_EDITOR
        StartCoroutine(EditorSpawnAndApproachWhenNoXr());
#endif
    }

#if UNITY_EDITOR
    static IEnumerator EditorSpawnAndApproachWhenNoXr()
    {
        yield return null;
        yield return null;
        TrainingRoomRuntimeEnsure.EnsureVisibleEnvironment();
        if (IsCardboardActive())
            yield break;

        ApplyPlayerSpawnAndFinanceiroApproach();
    }
#endif

    static void ApplyPlayerSpawnAndFinanceiroApproach()
    {
        var originGo = GameObject.Find("XROrigin");
        if (originGo == null)
            return;

        var origin = originGo.transform;
        TrainingRoomSpawn.ApplyToPlayerRig(origin);
        FinanceiroApproachDriver.TryBegin(origin);
    }

    IEnumerator StartupRoutine()
    {
#if !UNITY_EDITOR
        if (!IsCardboardActive())
            yield return CardboardXRLifecycle.StartXR();
#endif
        yield return ApplyWhenCardboardXrReady();
    }

    static IEnumerator ApplyWhenCardboardXrReady()
    {
        for (var i = 0; i < 180 && !IsCardboardActive(); i++)
            yield return null;

        if (!IsCardboardActive())
            yield break;

        var cam = Camera.main;
        if (cam == null)
        {
            CardboardHeadTracking.EnsureOnMainCamera();
            cam = Camera.main;
        }

        if (cam == null)
            yield break;

        TrainingRoomRuntimeEnsure.EnsureVisibleEnvironment();

        var origin = cam.transform.parent != null ? cam.transform.parent : null;
        if (origin == null)
        {
            var originGo = GameObject.Find("XROrigin");
            origin = originGo != null ? originGo.transform : null;
        }

        if (origin != null)
            ApplyPlayerSpawnAndFinanceiroApproach();

        CardboardRenderingSetup.ApplyForCardboard(cam);

        var head = cam.GetComponent<CardboardHeadTracking>();
        if (head != null)
            head.RefreshTrackingAfterXrStart();
        else
            CardboardHeadTracking.EnsureOnMainCamera();

        yield return null;
        Api.Recenter();
    }

    void Update()
    {
        if (!IsCardboardActive())
            return;

        if (Api.IsGearButtonPressed)
            Api.ScanDeviceParams();

        if (Api.HasNewDeviceParams())
            Api.ReloadDeviceParams();

        Api.UpdateScreenParams();
    }

    public static bool IsCardboardXrActive()
    {
        var settings = XRGeneralSettings.Instance;
        return settings != null && settings.Manager != null && settings.Manager.activeLoader != null;
    }

    static bool IsCardboardActive() => IsCardboardXrActive();

    /// <summary>Só horizontal: landscape esquerda/direita; sem retrato.</summary>
    public static void ApplyLandscapeOnly()
    {
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
        Screen.orientation = ScreenOrientation.AutoRotation;
    }
}
