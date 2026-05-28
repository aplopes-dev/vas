using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Simula olhar em volta no Mac/Editor (Play): botão direito do rato + arrastar.
/// Não substitui teste no iPhone (estéreo Cardboard, giroscópio, QR).
/// </summary>
[DisallowMultipleComponent]
public class DesktopPlaySimulator : MonoBehaviour
{
    [SerializeField]
    Transform lookRig;

    [SerializeField]
    float lookSensitivity = 2.5f;

    [SerializeField]
    bool invertVertical;

    float _pitch;
    float _yaw;

    public static bool IsDrivingLook { get; private set; }

    void Awake()
    {
        if (lookRig == null)
        {
            var origin = GameObject.Find("XROrigin");
            lookRig = origin != null ? origin.transform : transform;
        }

        var e = lookRig.eulerAngles;
        _yaw = e.y;
        _pitch = e.x > 180f ? e.x - 360f : e.x;
    }

    void LateUpdate()
    {
        var mouse = Mouse.current;
        if (mouse == null)
        {
            IsDrivingLook = false;
            return;
        }

        if (!mouse.enabled)
            InputSystem.EnableDevice(mouse);

        IsDrivingLook = ShouldSimulate() && mouse.rightButton.isPressed;
        if (!IsDrivingLook)
            return;

        var delta = mouse.delta.ReadValue();
        var scale = lookSensitivity * 0.1f;
        _yaw += delta.x * scale;
        var pitchDelta = delta.y * scale * (invertVertical ? 1f : -1f);
        _pitch = Mathf.Clamp(_pitch + pitchDelta, -80f, 80f);
        lookRig.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
    }

    static bool ShouldSimulate()
    {
        if (!Application.isPlaying)
            return false;

        if (Application.isMobilePlatform)
            return false;

        if (CardboardRuntime.IsCardboardXrActive())
            return false;

        return true;
    }
}
