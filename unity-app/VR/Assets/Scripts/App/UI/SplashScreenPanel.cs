using TMPro;
using UnityEngine;

/// <summary>
/// Splash com marca e avanço automático ou por toque.
/// </summary>
public class SplashScreenPanel : AppScreenBase
{
    [SerializeField]
    float autoAdvanceSeconds = 4f;

    [SerializeField]
    TextMeshProUGUI subtitleText;

    float _elapsed;
    bool _advanceRequested;
    bool _fired;

    public event System.Action AdvanceRequested;

    void Update()
    {
        if (!gameObject.activeInHierarchy || _fired)
            return;

        _elapsed += Time.unscaledDeltaTime;
        if (_advanceRequested || _elapsed >= autoAdvanceSeconds)
        {
            _fired = true;
            AdvanceRequested?.Invoke();
        }
    }

    public void ResetTimer()
    {
        _elapsed = 0f;
        _advanceRequested = false;
        _fired = false;
    }

    public void OnTapAdvance() => _advanceRequested = true;

    public void SetSubtitle(string text)
    {
        if (subtitleText != null)
            subtitleText.text = text;
    }
}
