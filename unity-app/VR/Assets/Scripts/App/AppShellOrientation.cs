using UnityEngine;

/// <summary>
/// Orientação do ecrã: retrato no Bootstrap (login/cenários), landscape na cena VR.
/// </summary>
public static class AppShellOrientation
{
    public static bool IsShellSceneActive { get; private set; }

    public static void EnterShellMode()
    {
        IsShellSceneActive = true;
        ApplyPortraitLocked();
    }

    public static void LeaveShellMode()
    {
        IsShellSceneActive = false;
    }

    public static void ApplyPortraitLocked()
    {
        Screen.autorotateToPortrait = true;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToLandscapeLeft = false;
        Screen.autorotateToLandscapeRight = false;
        Screen.orientation = ScreenOrientation.Portrait;
    }
}
