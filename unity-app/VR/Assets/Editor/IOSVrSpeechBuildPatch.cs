#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
#if UNITY_IOS
using UnityEditor.iOS.Xcode;
#endif

/// <summary>
/// Permissões, Speech.framework e ligação do plugin nativo VrSpeechRecognizer no Xcode.
/// </summary>
public static class IOSVrSpeechBuildPatch
{
    const string MicrophoneUsagePt =
        "O microfone é usado para comandos de voz como SAIR ou o nome da área MAAS.";

    const string SpeechUsagePt =
        "O reconhecimento de fala permite abrir áreas MAAS e sair da experiência VR por voz.";

    const string PluginRelativePath = "Libraries/Plugins/iOS/VrSpeechRecognizer.mm";

    [PostProcessBuild(45)]
    public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
    {
#if UNITY_IOS
        if (target != BuildTarget.iOS)
            return;

        var plistPath = pathToBuiltProject + "/Info.plist";
        var plist = new PlistDocument();
        plist.ReadFromFile(plistPath);
        var root = plist.root;
        root.SetString("NSMicrophoneUsageDescription", MicrophoneUsagePt);
        root.SetString("NSSpeechRecognitionUsageDescription", SpeechUsagePt);
        plist.WriteToFile(plistPath);

        var projectPath = PBXProject.GetPBXProjectPath(pathToBuiltProject);
        var project = new PBXProject();
        project.ReadFromFile(projectPath);

        var mainTarget = project.GetUnityMainTargetGuid();
        var frameworkTarget = project.GetUnityFrameworkTargetGuid();

        project.AddFrameworkToProject(mainTarget, "Speech.framework", false);
        project.AddFrameworkToProject(frameworkTarget, "Speech.framework", false);

        EnsureNativePluginCompiled(project, frameworkTarget, pathToBuiltProject);

        project.WriteToFile(projectPath);
#endif
    }

#if UNITY_IOS
    static void EnsureNativePluginCompiled(PBXProject project, string frameworkTarget, string pathToBuiltProject)
    {
        var fullPath = Path.Combine(pathToBuiltProject, PluginRelativePath);
        if (!File.Exists(fullPath))
        {
            Debug.LogWarning(
                $"[IOSVrSpeech] {PluginRelativePath} não exportado. " +
                "O ficheiro deve estar em Assets/Plugins/iOS/VrSpeechRecognizer.mm — faça um novo Build do Unity.");
            return;
        }

        var fileGuid = project.FindFileGuidByProjectPath(PluginRelativePath);
        if (string.IsNullOrEmpty(fileGuid))
            fileGuid = project.AddFile(PluginRelativePath, PluginRelativePath, PBXSourceTree.Source);

        project.AddFileToBuild(frameworkTarget, fileGuid);
        Debug.Log("[IOSVrSpeech] VrSpeechRecognizer.mm ligado ao UnityFramework.");
    }
#endif

    [MenuItem("Tools/VR/Apply iOS Voice Permissions To Player Settings")]
    public static void ApplyPlayerSettings()
    {
        PlayerSettings.iOS.microphoneUsageDescription = MicrophoneUsagePt;
        Debug.Log("[IOSVrSpeech] Descrições de microfone/fala aplicadas em Player Settings.");
    }
}
#endif
