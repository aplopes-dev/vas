using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Dwell gaze: completa após olhar continuamente para este collider (p.ex. 2 s).
/// </summary>
[RequireComponent(typeof(Collider))]
public class GazeInteractable : MonoBehaviour
{
    [SerializeField]
    GazePointer gazePointer;

    [Tooltip("Tempo de olhar contínuo para ativar (predefinido 2 s, Cardboard mobile).")]
    [SerializeField]
    [Min(0.05f)]
    float focusDurationRequired = 2f;

    [SerializeField]
    bool interactionEnabled = true;

    [SerializeField]
    UnityEvent onFocusStarted;

    [SerializeField]
    UnityEvent onFocusCancelled;

    [SerializeField]
    UnityEvent onFocusCompleted;

    Collider _collider;
    float _elapsed;
    bool _wasFocusing;
    bool _completed;

    public bool InteractionEnabled
    {
        get => interactionEnabled;
        set => interactionEnabled = value;
    }

    public UnityEvent OnFocusCompleted => onFocusCompleted;

    void Awake()
    {
        _collider = GetComponent<Collider>();
    }

    void Update()
    {
        if (gazePointer == null || _collider == null || !interactionEnabled || _completed)
            return;

        bool aimingHere = gazePointer.HasHit && gazePointer.HoveredCollider == _collider;

        if (aimingHere)
        {
            if (!_wasFocusing)
                onFocusStarted?.Invoke();

            _wasFocusing = true;
            _elapsed += Time.deltaTime;
            if (_elapsed >= focusDurationRequired)
            {
                _completed = true;
                _elapsed = 0f;
                _wasFocusing = false;
                onFocusCompleted?.Invoke();
            }
        }
        else
        {
            if (_wasFocusing)
                onFocusCancelled?.Invoke();

            _wasFocusing = false;
            _elapsed = 0f;
        }
    }

    public void ResetInteraction()
    {
        _completed = false;
        _elapsed = 0f;
        _wasFocusing = false;
    }

    public void SetGazePointer(GazePointer pointer) => gazePointer = pointer;

    public void SetFocusDuration(float seconds) => focusDurationRequired = Mathf.Max(0.05f, seconds);
}
