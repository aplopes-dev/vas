using System.Collections;
using UnityEngine;
using UnityEngine.XR.Management;

/// <summary>
/// Arranque/paragem manual do Cardboard XR (InitManagerOnStart desligado — evita estéreo na Bootstrap).
/// </summary>
public static class CardboardXRLifecycle
{
    public static bool IsRunning => CardboardRuntime.IsCardboardXrActive();

    public static IEnumerator StartXR()
    {
        var settings = XRGeneralSettings.Instance;
        if (settings == null || settings.Manager == null)
        {
            Debug.LogWarning("[CardboardXR] XRGeneralSettings em falta.");
            yield break;
        }

        if (settings.Manager.activeLoader != null)
            yield break;

        yield return settings.Manager.InitializeLoader();

        if (settings.Manager.activeLoader == null)
        {
            Debug.LogError("[CardboardXR] InitializeLoader falhou.");
            yield break;
        }

        settings.Manager.StartSubsystems();
    }

    public static void StopXR()
    {
        var settings = XRGeneralSettings.Instance;
        if (settings == null || settings.Manager == null)
            return;

        if (settings.Manager.activeLoader == null && !settings.Manager.isInitializationComplete)
            return;

        settings.Manager.StopSubsystems();
        settings.Manager.DeinitializeLoader();

        var cam = Camera.main;
        if (cam != null)
            cam.ResetAspect();
    }
}
