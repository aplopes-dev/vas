using UnityEngine;

/// <summary>
/// Pulso suave no emblema da splash.
/// </summary>
public class AppShellLogoPulse : MonoBehaviour
{
    [SerializeField]
    RectTransform target;

    [SerializeField]
    float amplitude = 0.04f;

    [SerializeField]
    float speed = 1.2f;

    Vector3 _baseScale;

    void Awake()
    {
        if (target == null)
            target = transform as RectTransform;
        if (target != null)
            _baseScale = target.localScale;
    }

    void Update()
    {
        if (target == null)
            return;
        var s = 1f + Mathf.Sin(Time.unscaledTime * speed) * amplitude;
        target.localScale = _baseScale * s;
    }
}
