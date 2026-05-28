using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Texto de feedback em uGUI (Canvas World Space recomendado para VR mobile).
/// </summary>
public class FeedbackPanel : MonoBehaviour
{
    [SerializeField]
    Text instructionText;

    [SerializeField]
    Text completionText;

    [SerializeField]
    GameObject completionGroup;

    void Awake()
    {
        if (instructionText == null)
            instructionText = GetComponentInChildren<Text>(true);

        if (completionGroup != null)
            completionGroup.SetActive(false);
        else if (completionText != null)
            completionText.gameObject.SetActive(false);
    }

    public void SetInstruction(string message)
    {
        if (instructionText != null)
            instructionText.text = message ?? string.Empty;

        if (completionGroup != null)
            completionGroup.SetActive(false);
        else if (completionText != null)
            completionText.gameObject.SetActive(false);
    }

    public void SetCompletion(string message)
    {
        if (completionText != null)
        {
            completionText.text = message ?? string.Empty;
            completionText.gameObject.SetActive(true);
        }

        if (completionGroup != null)
            completionGroup.SetActive(true);
    }

    public void ClearCompletion()
    {
        if (completionGroup != null)
            completionGroup.SetActive(false);
        else if (completionText != null)
            completionText.gameObject.SetActive(false);
    }
}
