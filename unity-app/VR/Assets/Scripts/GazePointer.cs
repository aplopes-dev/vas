using UnityEngine;

/// <summary>
/// Gaze VR (Cardboard / iPhone): raycast do centro do ecrã da câmara principal.
/// </summary>
[DisallowMultipleComponent]
public class GazePointer : MonoBehaviour
{
    [SerializeField]
    Camera gazeCamera;

    [SerializeField]
    float maxDistance = 20f;

    [SerializeField]
    LayerMask raycastLayers = ~0;

    [SerializeField]
    QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;

    RaycastHit _hit;
    bool _hitValid;

    public Collider HoveredCollider { get; private set; }

    public bool HasHit => _hitValid;

    public RaycastHit LastHit => _hit;

    void Awake()
    {
        if (gazeCamera == null)
            gazeCamera = Camera.main;
    }

    void Update()
    {
        _hitValid = false;
        HoveredCollider = null;

        if (gazeCamera == null)
            return;

        var ray = gazeCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out _hit, maxDistance, raycastLayers, triggerInteraction))
        {
            _hitValid = true;
            HoveredCollider = _hit.collider;
        }
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        var cam = gazeCamera != null ? gazeCamera : Camera.main;
        if (cam == null)
            return;

        var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(ray.origin, ray.direction * maxDistance);
    }
#endif
}
