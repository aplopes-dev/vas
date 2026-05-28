#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
#if UNITY_IOS
using UnityEditor.iOS.Xcode;
#endif

/// <summary>
/// Patches no projeto Xcode exportado (iOS): sandbox de scripts, sensores, <c>DeviceSettings</c>, Cardboard.
/// </summary>
public static class IOSGameControllerMotionBuildPatch
{
    const string LegacyMotion = "if (motion.hasAttitudeAndRotationRate)";
    const string ReplacementMotion = "if (motion.hasAttitude && motion.hasRotationRate)";

    const string LegacyJoystick =
        "static void ReportJoystick(GCController* controller, int idx)\n" +
        "{\n" +
        "    if (controller.controllerPausedHandler == nil)\n" +
        "        controller.controllerPausedHandler = gControllerHandler;\n" +
        "\n" +
        "    if ([controller extendedGamepad] != nil)";

    const string ReplacementJoystick =
        "static void InstallControllerMenuPauseHandler(GCController* controller)\n" +
        "{\n" +
        "    void (^togglePauseForController)(GCController*) = ^(GCController* c)\n" +
        "    {\n" +
        "        NSArray* list = QueryControllerCollection();\n" +
        "        if (list != nil)\n" +
        "        {\n" +
        "            NSUInteger idx = [list indexOfObject: c];\n" +
        "            if (idx < MAX_JOYSTICKS)\n" +
        "                gPausedJoysticks[idx] = !gPausedJoysticks[idx];\n" +
        "        }\n" +
        "    };\n" +
        "\n" +
        "    GCExtendedGamepad* ext = [controller extendedGamepad];\n" +
        "    if (ext != nil && ext.buttonMenu != nil)\n" +
        "    {\n" +
        "        if (ext.buttonMenu.valueChangedHandler == nil)\n" +
        "        {\n" +
        "            ext.buttonMenu.valueChangedHandler = ^(GCControllerButtonInput* button, float value, BOOL pressed) {\n" +
        "                if (pressed)\n" +
        "                    togglePauseForController(controller);\n" +
        "            };\n" +
        "        }\n" +
        "        return;\n" +
        "    }\n" +
        "\n" +
        "    GCMicroGamepad* micro = [controller microGamepad];\n" +
        "    if (micro != nil && micro.buttonMenu != nil)\n" +
        "    {\n" +
        "        if (micro.buttonMenu.valueChangedHandler == nil)\n" +
        "        {\n" +
        "            micro.buttonMenu.valueChangedHandler = ^(GCControllerButtonInput* button, float value, BOOL pressed) {\n" +
        "                if (pressed)\n" +
        "                    togglePauseForController(controller);\n" +
        "            };\n" +
        "        }\n" +
        "        return;\n" +
        "    }\n" +
        "\n" +
        "#pragma clang diagnostic push\n" +
        "#pragma clang diagnostic ignored \"-Wdeprecated-declarations\"\n" +
        "    if (controller.controllerPausedHandler == nil)\n" +
        "        controller.controllerPausedHandler = gControllerHandler;\n" +
        "#pragma clang diagnostic pop\n" +
        "}\n" +
        "\n" +
        "static void ReportJoystick(GCController* controller, int idx)\n" +
        "{\n" +
        "    InstallControllerMenuPauseHandler(controller);\n" +
        "\n" +
        "    if ([controller extendedGamepad] != nil)";

    const string LegacyDeviceSettingsExtern =
        "extern \"C\" QUERY_UIDEVICE_PROPERTY(UnityDeviceName, name)\n" +
        "extern \"C\" QUERY_UIDEVICE_PROPERTY(UnitySystemName, systemName)\n" +
        "extern \"C\" QUERY_UIDEVICE_PROPERTY(UnitySystemVersion, systemVersion)";

    const string ReplacementDeviceSettingsExtern =
        "QUERY_UIDEVICE_PROPERTY(UnityDeviceName, name)\n" +
        "QUERY_UIDEVICE_PROPERTY(UnitySystemName, systemName)\n" +
        "QUERY_UIDEVICE_PROPERTY(UnitySystemVersion, systemVersion)";

    const string LegacyCardboardPluginRegister = "UnityRegisterRenderingPluginV5(UnityPluginLoad, NULL);";
    const string ReplacementCardboardPluginRegister = "UnityRegisterPlugin(UnityPluginLoad, NULL);";

    [PostProcessBuild(999)]
    public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
    {
        if (target != BuildTarget.iOS)
            return;

        var changedAny = false;

        var mm = Path.Combine(pathToBuiltProject, "Classes", "iPhone_Sensors.mm");
        if (File.Exists(mm))
        {
            var text = File.ReadAllText(mm).Replace("\r\n", "\n");
            var before = text;
            if (text.Contains(LegacyMotion))
                text = text.Replace(LegacyMotion, ReplacementMotion);
            if (text.Contains(LegacyJoystick))
                text = text.Replace(LegacyJoystick, ReplacementJoystick);
            if (before != text)
            {
                File.WriteAllText(mm, text);
                changedAny = true;
            }
        }
        else
            Debug.LogWarning("[IOSGameControllerMotionBuildPatch] iPhone_Sensors.mm não encontrado: " + mm);

        var deviceSettings = Path.Combine(pathToBuiltProject, "Classes", "Unity", "DeviceSettings.mm");
        if (File.Exists(deviceSettings))
        {
            var t = File.ReadAllText(deviceSettings).Replace("\r\n", "\n");
            if (t.Contains(LegacyDeviceSettingsExtern))
            {
                File.WriteAllText(deviceSettings, t.Replace(LegacyDeviceSettingsExtern, ReplacementDeviceSettingsExtern));
                changedAny = true;
            }
        }

        var cardboardGfx = Path.Combine(pathToBuiltProject, "Libraries", "com.google.xr.cardboard", "Runtime", "iOS", "GfxPluginCardboard.m");
        if (File.Exists(cardboardGfx))
        {
            var t = File.ReadAllText(cardboardGfx).Replace("\r\n", "\n");
            if (t.Contains(LegacyCardboardPluginRegister))
            {
                File.WriteAllText(cardboardGfx, t.Replace(LegacyCardboardPluginRegister, ReplacementCardboardPluginRegister));
                changedAny = true;
            }
        }

#if UNITY_IOS
        if (PatchInfoPlistIos(pathToBuiltProject))
            changedAny = true;

        if (DisableUserScriptSandboxing(pathToBuiltProject))
            changedAny = true;

        if (StripStaleAiInferenceFromXcodeProject(pathToBuiltProject))
            changedAny = true;
#endif

        if (changedAny)
            Debug.Log("[IOSGameControllerMotionBuildPatch] Patches nativos iOS aplicados em " + pathToBuiltProject);
    }

#if UNITY_IOS
    /// <summary>
    /// Xcode 15+ com sandbox bloqueia <c>process_symbols.sh</c> e ferramentas em <c>$PROJECT_DIR</c>.
    /// </summary>
    /// <summary>
    /// Export antigo ou recompilar Xcode sem reexportar Unity pode deixar referências a
    /// <c>com.unity.ai.inference</c> depois de remover o pacote Sentis.
    /// </summary>
    static bool StripStaleAiInferenceFromXcodeProject(string buildPath)
    {
        var projPath = Path.Combine(buildPath, "Unity-iPhone.xcodeproj", "project.pbxproj");
        if (!File.Exists(projPath))
            return false;

        var text = File.ReadAllText(projPath);
        if (!text.Contains("com.unity.ai.inference") && !text.Contains("Unity.InferenceEngine") && !text.Contains("iOSBLAS.mm"))
            return false;

        text = Regex.Replace(
            text,
            @"\t\t[A-F0-9]+ /\* com\.unity\.ai\.inference \*/ = \{.*?\n\t\t\};\n",
            "",
            RegexOptions.Singleline);

        var markers = new[] { "com.unity.ai.inference", "Unity.InferenceEngine", "iOSBLAS.mm", "Unity.AI.Assistant" };
        var kept = new List<string>();
        var removed = 0;
        foreach (var line in text.Split('\n'))
        {
            var drop = false;
            foreach (var marker in markers)
            {
                if (line.Contains(marker))
                {
                    drop = true;
                    break;
                }
            }

            if (drop)
                removed++;
            else
                kept.Add(line);
        }

        if (removed == 0)
            return false;

        File.WriteAllText(projPath, string.Join("\n", kept));
        Debug.Log($"[IOSGameControllerMotionBuildPatch] Removidas {removed} referências obsoletas a Sentis/AI no Xcode.");
        return true;
    }

    static bool DisableUserScriptSandboxing(string buildPath)
    {
        var projPath = Path.Combine(buildPath, "Unity-iPhone.xcodeproj", "project.pbxproj");
        if (!File.Exists(projPath))
            return false;

        var text = File.ReadAllText(projPath);
        const string enabled = "ENABLE_USER_SCRIPT_SANDBOXING = YES";
        if (!text.Contains(enabled))
            return false;

        File.WriteAllText(projPath, text.Replace(enabled, "ENABLE_USER_SCRIPT_SANDBOXING = NO"));
        return true;
    }

    static bool PatchInfoPlistIos(string buildPath)
    {
        var plistPath = Path.Combine(buildPath, "Info.plist");
        if (!File.Exists(plistPath))
            return false;

        var plist = new PlistDocument();
        plist.ReadFromFile(plistPath);
        var root = plist.root;

        root.SetString("NSCameraUsageDescription", ConfigureCardboardXREditor.IosCameraUsageDescription);

        root.values.Remove("UISupportedInterfaceOrientations");
        var phone = root.CreateArray("UISupportedInterfaceOrientations");
        phone.AddString("UIInterfaceOrientationPortrait");
        phone.AddString("UIInterfaceOrientationLandscapeLeft");
        phone.AddString("UIInterfaceOrientationLandscapeRight");

        root.values.Remove("UISupportedInterfaceOrientations~ipad");
        var ipad = root.CreateArray("UISupportedInterfaceOrientations~ipad");
        ipad.AddString("UIInterfaceOrientationPortrait");
        ipad.AddString("UIInterfaceOrientationLandscapeLeft");
        ipad.AddString("UIInterfaceOrientationLandscapeRight");

        plist.WriteToFile(plistPath);
        return true;
    }
#endif
}
#endif
