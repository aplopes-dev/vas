using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Orbes de luz suaves no fundo (movimento lento, sensação premium).
/// </summary>
public class AppShellBackgroundEffect : MonoBehaviour
{
    [SerializeField]
    RectTransform orbCyan;

    [SerializeField]
    RectTransform orbViolet;

    [SerializeField]
    float speed = 0.35f;

    Vector2 _cyanBase;
    Vector2 _violetBase;

    void Awake()
    {
        if (orbCyan != null)
            _cyanBase = orbCyan.anchoredPosition;
        if (orbViolet != null)
            _violetBase = orbViolet.anchoredPosition;
    }

    void Update()
    {
        var t = Time.unscaledTime * speed;
        if (orbCyan != null)
            orbCyan.anchoredPosition = _cyanBase + new Vector2(Mathf.Sin(t) * 28f, Mathf.Cos(t * 0.85f) * 22f);
        if (orbViolet != null)
            orbViolet.anchoredPosition = _violetBase + new Vector2(Mathf.Cos(t * 0.7f) * 32f, Mathf.Sin(t * 1.1f) * 18f);
    }
}
