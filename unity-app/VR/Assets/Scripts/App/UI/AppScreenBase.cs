using UnityEngine;

/// <summary>
/// Painel de tela cheia do fluxo de arranque (uGUI).
/// </summary>
public abstract class AppScreenBase : MonoBehaviour
{
    protected virtual void OnEnable() => AppShellTmpFonts.ApplyAllInChildren(gameObject);

    public void SetVisible(bool visible) => gameObject.SetActive(visible);
}
