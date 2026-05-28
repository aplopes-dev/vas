using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Overlay de carregamento da cena VR.
/// </summary>
public class LoadingPanel : AppScreenBase
{
    [SerializeField]
    Slider progressBar;

    [SerializeField]
    TextMeshProUGUI statusText;

    public void SetProgress(float normalized, string status = null)
    {
        if (progressBar != null)
            progressBar.value = Mathf.Clamp01(normalized);

        if (statusText != null && status != null)
            statusText.text = status;
    }
}
