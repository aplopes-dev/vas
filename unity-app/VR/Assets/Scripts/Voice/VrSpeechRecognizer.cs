using System;
using System.Runtime.InteropServices;
using UnityEngine;

/// <summary>
/// Reconhecimento de voz (iOS Speech) com simulação no Editor.
/// </summary>
public static class VrSpeechRecognizer
{
    public static event Action<string> PhraseRecognized;

    static bool _listening;
    static string _listenerObjectName = MaasVoiceCommandListener.DefaultObjectName;

#if UNITY_IOS && !UNITY_EDITOR
    [DllImport("__Internal")]
    static extern void VrSpeech_SetListenerObject(string objectName);

    [DllImport("__Internal")]
    static extern void VrSpeech_RequestAuthorization();

    [DllImport("__Internal")]
    static extern bool VrSpeech_IsSupported();

    [DllImport("__Internal")]
    static extern void VrSpeech_StartListening();

    [DllImport("__Internal")]
    static extern void VrSpeech_StopListening();
#endif

    public static bool IsSupported
    {
        get
        {
#if UNITY_IOS && !UNITY_EDITOR
            return VrSpeech_IsSupported();
#else
            return Application.isEditor;
#endif
        }
    }

    public static bool IsListening => _listening;

    public static void SetListenerObjectName(string objectName)
    {
        _listenerObjectName = string.IsNullOrEmpty(objectName)
            ? MaasVoiceCommandListener.DefaultObjectName
            : objectName;
    }

    public static void StartListening()
    {
#if UNITY_IOS && !UNITY_EDITOR
        if (!VrSpeech_IsSupported())
        {
            Debug.LogWarning("[VrSpeech] Speech não suportado neste dispositivo.");
            return;
        }

        VrSpeech_SetListenerObject(_listenerObjectName);
        VrSpeech_RequestAuthorization();
        VrSpeech_StartListening();
        _listening = true;
#else
        _listening = Application.isEditor;
        if (_listening)
            Debug.Log("[VrSpeech] Editor: use SimulatePhrase() ou teclas de debug no MaasVoiceCommandListener.");
#endif
    }

    /// <summary>Reinicia o motor nativo (necessário após sair da VR / mudar de tela).</summary>
    public static void RestartListening()
    {
        StopListening();
        StartListening();
    }

    public static void StopListening()
    {
        if (!_listening)
            return;

#if UNITY_IOS && !UNITY_EDITOR
        VrSpeech_StopListening();
#endif
        _listening = false;
    }

    public static void DispatchPhrase(string phrase)
    {
        if (string.IsNullOrWhiteSpace(phrase))
            return;

        PhraseRecognized?.Invoke(phrase);
    }

#if UNITY_IOS && !UNITY_EDITOR
    public static void NotifyFromNative(string phrase) => DispatchPhrase(phrase);
#endif
}
