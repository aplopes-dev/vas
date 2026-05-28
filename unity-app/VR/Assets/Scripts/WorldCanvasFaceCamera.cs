using UnityEngine;

/// <summary>
/// Mantém um Canvas World Space legível na VR (evita texto espelhado).
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class WorldCanvasFaceCamera : MonoBehaviour
{
    [SerializeField]
    bool lockYawOnly = true;

    [Tooltip("Correção Y em graus; 180 corrige texto invertido em muitos setups Cardboard.")]
    [SerializeField]
    float yawCorrectionDegrees = 180f;

    void LateUpdate() => FaceMainCamera();

    public void FaceMainCamera()
    {
        var cam = Camera.main;
        if (cam == null)
            return;

        var toCamera = cam.transform.position - transform.position;
        if (lockYawOnly)
            toCamera.y = 0f;

        if (toCamera.sqrMagnitude < 0.0001f)
            return;

        var look = Quaternion.LookRotation(toCamera.normalized, Vector3.up);
        if (Mathf.Abs(yawCorrectionDegrees) > 0.01f)
            look *= Quaternion.Euler(0f, yawCorrectionDegrees, 0f);

        transform.rotation = look;

        var scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x);
        transform.localScale = scale;
    }
}
