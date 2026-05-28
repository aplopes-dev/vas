using UnityEngine;

/// <summary>
/// Fluxo em 3 etapas: Interactable_Cube → Interactable_Sphere → Interactable_Cylinder → conclusão.
/// </summary>
public class TrainingFlowManager : MonoBehaviour
{
    enum Phase
    {
        Cube = 0,
        Sphere = 1,
        Cylinder = 2,
        Completed = 3
    }

    [Header("Referências")]
    [SerializeField]
    FeedbackPanel feedbackPanel;

    [SerializeField]
    GazeInteractable interactableCube;

    [SerializeField]
    GazeInteractable interactableSphere;

    [SerializeField]
    GazeInteractable interactableCylinder;

    [Header("Textos")]
    [SerializeField]
    [TextArea(2, 4)]
    string messageCube = "Olhe para o cubo por 2 segundos para continuar.";

    [SerializeField]
    [TextArea(2, 4)]
    string messageSphere = "Agora olhe para a esfera.";

    [SerializeField]
    [TextArea(2, 4)]
    string messageCylinder = "Por fim, olhe para o cilindro.";

    [SerializeField]
    [TextArea(2, 4)]
    string messageFinal = "Concluído. Você pode remover o iPhone do visor.";

    Phase _phase = Phase.Cube;

    void Start()
    {
        RegisterListeners();
        ApplyPhase(Phase.Cube);
    }

    void OnDestroy() => UnregisterListeners();

    void RegisterListeners()
    {
        if (interactableCube != null)
            interactableCube.OnFocusCompleted.AddListener(OnCubeDone);
        if (interactableSphere != null)
            interactableSphere.OnFocusCompleted.AddListener(OnSphereDone);
        if (interactableCylinder != null)
            interactableCylinder.OnFocusCompleted.AddListener(OnCylinderDone);
    }

    void UnregisterListeners()
    {
        if (interactableCube != null)
            interactableCube.OnFocusCompleted.RemoveListener(OnCubeDone);
        if (interactableSphere != null)
            interactableSphere.OnFocusCompleted.RemoveListener(OnSphereDone);
        if (interactableCylinder != null)
            interactableCylinder.OnFocusCompleted.RemoveListener(OnCylinderDone);
    }

    void ApplyPhase(Phase phase)
    {
        _phase = phase;
        DisableAllInteractables();

        switch (phase)
        {
            case Phase.Cube:
                feedbackPanel?.ClearCompletion();
                feedbackPanel?.SetInstruction(messageCube);
                SetEnabled(interactableCube, true);
                break;
            case Phase.Sphere:
                feedbackPanel?.ClearCompletion();
                feedbackPanel?.SetInstruction(messageSphere);
                SetEnabled(interactableSphere, true);
                break;
            case Phase.Cylinder:
                feedbackPanel?.ClearCompletion();
                feedbackPanel?.SetInstruction(messageCylinder);
                SetEnabled(interactableCylinder, true);
                break;
            case Phase.Completed:
                feedbackPanel?.SetInstruction(string.Empty);
                feedbackPanel?.SetCompletion(messageFinal);
                break;
        }
    }

    static void SetEnabled(GazeInteractable g, bool on)
    {
        if (g == null)
            return;
        g.ResetInteraction();
        g.InteractionEnabled = on;
    }

    void DisableAllInteractables()
    {
        SetEnabled(interactableCube, false);
        SetEnabled(interactableSphere, false);
        SetEnabled(interactableCylinder, false);
    }

    void OnCubeDone()
    {
        if (_phase != Phase.Cube)
            return;
        ApplyPhase(Phase.Sphere);
    }

    void OnSphereDone()
    {
        if (_phase != Phase.Sphere)
            return;
        ApplyPhase(Phase.Cylinder);
    }

    void OnCylinderDone()
    {
        if (_phase != Phase.Cylinder)
            return;
        ApplyPhase(Phase.Completed);
    }

    [ContextMenu("Restart Flow")]
    public void RestartFlow()
    {
        UnregisterListeners();
        RegisterListeners();
        ApplyPhase(Phase.Cube);
    }
}
