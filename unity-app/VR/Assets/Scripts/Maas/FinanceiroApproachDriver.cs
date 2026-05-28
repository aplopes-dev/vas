using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Aproxima o rig VR do spawn distante até à porta do carro e depois entra no interior.
/// </summary>
[DisallowMultipleComponent]
public class FinanceiroApproachDriver : MonoBehaviour
{
    [SerializeField] float walkDuration = 5.5f;
    [SerializeField] float enterDuration = 2.2f;
    static bool _playedThisSession;

    Transform _rig;
    Coroutine _routine;

    public static void TryBegin(Transform xrOrigin)
    {
        if (!FinanceiroSpawn.IsActiveScenario() || xrOrigin == null || _playedThisSession)
            return;

        var driver = xrOrigin.GetComponent<FinanceiroApproachDriver>();
        if (driver == null)
            driver = xrOrigin.gameObject.AddComponent<FinanceiroApproachDriver>();

        driver.Begin(xrOrigin);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => _playedThisSession = false;

    void Begin(Transform xrOrigin)
    {
        _rig = xrOrigin;
        if (_routine != null)
            StopCoroutine(_routine);

        _routine = StartCoroutine(ApproachRoutine());
    }

    IEnumerator ApproachRoutine()
    {
        if (_rig == null)
            yield break;

        _playedThisSession = true;

        yield return null;
        yield return null;

        var approachEyeY = FinanceiroSpawn.ResolveApproachEyeHeight();
        var enterEyeY = FinanceiroSpawn.ResolveEnterEyeHeight();
        var walkStart = FinanceiroSpawn.ResolveSpawnWorld(approachEyeY);
        var walkEnd = FinanceiroSpawn.ResolveApproachStop(approachEyeY);
        _rig.SetPositionAndRotation(walkStart, FinanceiroSpawn.ResolveSpawnPose().rotation);

        var enterEnd = ResolveEnterWorld(approachEyeY, enterEyeY);

        var walkElapsed = 0f;
        while (walkElapsed < walkDuration)
        {
            walkElapsed += Time.deltaTime;
            var t = Smooth(Mathf.Clamp01(walkElapsed / walkDuration));
            _rig.position = Vector3.Lerp(walkStart, walkEnd, t);
            ApplyLookAtCar(walkEnd);
            yield return null;
        }

        _rig.position = walkEnd;

        var enterStart = walkEnd;
        var enterElapsed = 0f;
        while (enterElapsed < enterDuration)
        {
            enterElapsed += Time.deltaTime;
            var t = Smooth(Mathf.Clamp01(enterElapsed / enterDuration));
            var pos = Vector3.Lerp(enterStart, enterEnd, t);
            pos.y = Mathf.Lerp(approachEyeY, enterEyeY, t);
            _rig.position = pos;
            ApplyLookAtCar(pos);
            yield return null;
        }

        _rig.position = enterEnd;
        ApplyLookAtCar(enterEnd);
        _routine = null;
    }

    static Vector3 ResolveEnterWorld(float approachEyeY, float enterEyeY)
    {
        var p = FinanceiroSpawn.ResolveHorizontalPoint(
            FinanceiroSpawn.EnterCarLocalX,
            FinanceiroSpawn.EnterCarLocalZ);
        p.y = enterEyeY;

        if (FinanceiroSpawn.TryGetImportedCarTopY(out var roofY))
            p.y = Mathf.Min(p.y, roofY - 0.14f);

        p.y = Mathf.Min(p.y, approachEyeY - 0.05f);
        return p;
    }

    void ApplyLookAtCar(Vector3 fromPosition)
    {
        var look = FinanceiroSpawn.ResolveWalkLookPoint(fromPosition.y);
        var forward = look - fromPosition;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.0001f)
            return;

        _rig.rotation = Quaternion.Slerp(
            _rig.rotation,
            Quaternion.LookRotation(forward.normalized, Vector3.up),
            Time.deltaTime * 4f);
    }

    static float Smooth(float t) => t * t * (3f - 2f * t);

    [RuntimeInitializeOnLoadMethod]
    static void RegisterSceneHooks()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    static void OnSceneUnloaded(Scene scene)
    {
        if (scene.name == AppSceneNames.MaasVrScene || scene.name == "FinanceiroScene")
            _playedThisSession = false;
    }
}
