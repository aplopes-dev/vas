using UnityEngine;

/// <summary>
/// Mantém o Bootstrap em retrato (bloqueado).
/// </summary>
public class AppShellOrientationGuard : MonoBehaviour
{
    void OnEnable() => AppShellOrientation.EnterShellMode();

    void Update()
    {
        if (!AppShellOrientation.IsShellSceneActive)
            return;

        if (Screen.width > Screen.height)
            AppShellOrientation.ApplyPortraitLocked();
    }
}
