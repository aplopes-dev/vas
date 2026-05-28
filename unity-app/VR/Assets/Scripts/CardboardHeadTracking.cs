using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.Management;

/// <summary>
/// Rotação em primeira pessoa: <see cref="TrackedPoseDriver"/> do Input System
/// (como no sample Hello Cardboard) + fallback por giroscópio se o XRHMD ainda não existir.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public class CardboardHeadTracking : MonoBehaviour
{
    const float DefaultEyeHeightMeters = 1.6f;

    TrackedPoseDriver _poseDriver;
    InputAction _centerEyeRotation;
    bool _gyroFallback;

    void Awake()
    {
        EnsureXROrigin(transform, DefaultEyeHeightMeters);
        if (!Application.isPlaying)
            return;

        RemoveLegacyPoseDriver();
        SetupInputSystemPoseDriver();
    }

    void OnEnable()
    {
        if (!Application.isPlaying)
            return;

        _centerEyeRotation?.Enable();
        EnableGyroIfNeeded();
        StartCoroutine(BindWhenXrDeviceAppears());
    }

    void OnDisable()
    {
        _centerEyeRotation?.Disable();
        if (SystemInfo.supportsGyroscope)
            Input.gyro.enabled = false;
    }

    void LateUpdate()
    {
#if UNITY_EDITOR
        if (DesktopPlaySimulator.IsDrivingLook)
            return;
#endif

        if (!_gyroFallback || !SystemInfo.supportsGyroscope || !Input.gyro.enabled)
            return;

        if (_centerEyeRotation != null && _centerEyeRotation.activeControl != null)
            return;

        transform.localRotation = GyroRotationForScreenOrientation();
    }

    /// <summary>Configura XROrigin + tracking na câmara principal.</summary>
    public static void EnsureOnMainCamera(float eyeHeightMeters = DefaultEyeHeightMeters)
    {
        var cam = Camera.main;
        if (cam == null)
            cam = Object.FindAnyObjectByType<Camera>();

        if (cam == null)
            cam = CreateFallbackCamera();

        if (cam == null)
            return;

        EnsureXROrigin(cam.transform, eyeHeightMeters);

        var head = cam.GetComponent<CardboardHeadTracking>();
        if (head == null)
            head = cam.gameObject.AddComponent<CardboardHeadTracking>();

        if (Application.isPlaying)
        {
            head.RemoveLegacyPoseDriver();
            head.SetupInputSystemPoseDriver();
            head._centerEyeRotation?.Enable();
            head.EnableGyroIfNeeded();
        }
#if UNITY_EDITOR
        else
            head.EnsureComponentsForEditor();
#endif
    }

    IEnumerator BindWhenXrDeviceAppears()
    {
        for (var i = 0; i < 180; i++)
        {
            SetupInputSystemPoseDriver();
            _centerEyeRotation?.Enable();

            if (_centerEyeRotation != null && _centerEyeRotation.activeControl != null)
            {
                _gyroFallback = false;
                yield break;
            }

            yield return null;
        }

        _gyroFallback = SystemInfo.supportsGyroscope;
    }

    /// <summary>Chamar depois do XR Cardboard estar ativo (evita rotação/URP errados no arranque).</summary>
    public void RefreshTrackingAfterXrStart()
    {
        SetupInputSystemPoseDriver();
        _centerEyeRotation?.Enable();
        EnableGyroIfNeeded();
    }

    void SetupInputSystemPoseDriver()
    {
        RemoveLegacyPoseDriver();
        RemoveDuplicateTrackedPoseDrivers();

        _poseDriver = GetComponent<TrackedPoseDriver>();
        if (_poseDriver == null)
            _poseDriver = gameObject.AddComponent<TrackedPoseDriver>();

        if (_centerEyeRotation == null)
        {
            _centerEyeRotation = new InputAction(
                "Cardboard Center Eye Rotation",
                InputActionType.Value,
                expectedControlType: "Quaternion");
            _centerEyeRotation.AddBinding("<XRHMD>/centerEyeRotation");
        }

        // Posição fica no XROrigin (Start_Area); só rotação na câmara — como Hello Cardboard sem mover o rig.
        _poseDriver.trackingType = TrackedPoseDriver.TrackingType.RotationOnly;
        _poseDriver.updateType = TrackedPoseDriver.UpdateType.UpdateAndBeforeRender;
        _poseDriver.ignoreTrackingState = true;
        _poseDriver.rotationInput = new InputActionProperty(_centerEyeRotation);
        _poseDriver.positionInput = new InputActionProperty();
    }

    void RemoveDuplicateTrackedPoseDrivers()
    {
        var drivers = GetComponents<TrackedPoseDriver>();
        for (var i = 1; i < drivers.Length; i++)
        {
            if (Application.isPlaying)
                Destroy(drivers[i]);
            else
                DestroyImmediate(drivers[i]);
        }
    }

    void EnableGyroIfNeeded()
    {
        if (!SystemInfo.supportsGyroscope)
            return;

        Input.gyro.enabled = true;
        _gyroFallback = _centerEyeRotation == null || _centerEyeRotation.activeControl == null;
    }

    void RemoveLegacyPoseDriver()
    {
        var legacy = GetComponent<UnityEngine.SpatialTracking.TrackedPoseDriver>();
        if (legacy == null)
            return;

        if (Application.isPlaying)
            Destroy(legacy);
#if UNITY_EDITOR
        else
            UnityEditor.Undo.DestroyObjectImmediate(legacy);
#endif
    }

#if UNITY_EDITOR
    /// <summary>Só hierarquia/componentes na cena; bindings XR correm em Play/Device.</summary>
    void EnsureComponentsForEditor()
    {
        RemoveLegacyPoseDriver();

        if (GetComponent<TrackedPoseDriver>() == null)
            UnityEditor.Undo.AddComponent<TrackedPoseDriver>(gameObject);

        UnityEditor.EditorUtility.SetDirty(gameObject);
    }
#endif

    static void EnsureXROrigin(Transform camera, float eyeHeightMeters)
    {
        var origin = GameObject.Find("XROrigin");
        var created = origin == null;
        if (created)
            origin = new GameObject("XROrigin");

        if (created || IsLegacyWorldCenterSpawn(origin.transform, eyeHeightMeters))
            TrainingRoomSpawn.ApplyToPlayerRig(origin.transform);

        if (camera.parent != origin.transform)
        {
            camera.SetParent(origin.transform, false);
            camera.localPosition = Vector3.zero;
            camera.localRotation = Quaternion.identity;
        }
    }

    static Camera CreateFallbackCamera()
    {
        var origin = GameObject.Find("XROrigin");
        if (origin == null)
            origin = new GameObject("XROrigin");

        var go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        var cam = go.AddComponent<Camera>();
        if (Object.FindAnyObjectByType<AudioListener>() == null)
            go.AddComponent<AudioListener>();

        go.transform.SetParent(origin.transform, false);
        go.transform.localPosition = Vector3.zero;
        go.transform.localRotation = Quaternion.identity;
        TrainingRoomSpawn.ApplyToPlayerRig(origin.transform);
        CardboardRenderingSetup.ApplyForCardboard(cam);
        return cam;
    }

    static bool IsLegacyWorldCenterSpawn(Transform origin, float eyeHeightMeters)
    {
        var p = origin.position;
        return Mathf.Abs(p.x) < 0.05f
               && Mathf.Abs(p.z) < 0.05f
               && Mathf.Abs(p.y - eyeHeightMeters) < 0.15f;
    }

    static Quaternion GyroRotationForScreenOrientation()
    {
        var q = Input.gyro.attitude;
        var unity = new Quaternion(q.x, q.y, -q.z, -q.w);

        return Screen.orientation switch
        {
            ScreenOrientation.LandscapeLeft => Quaternion.Euler(0f, 0f, 90f) * unity,
            ScreenOrientation.LandscapeRight => Quaternion.Euler(0f, 0f, -90f) * unity,
            _ => unity
        };
    }
}
