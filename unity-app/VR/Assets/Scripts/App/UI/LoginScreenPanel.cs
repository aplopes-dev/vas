using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Formulário de login mockado (TMP).
/// </summary>
public class LoginScreenPanel : AppScreenBase
{
    [SerializeField]
    TMP_InputField emailField;

    [SerializeField]
    TMP_InputField passwordField;

    [SerializeField]
    TextMeshProUGUI errorText;

    [SerializeField]
    Button submitButton;

    [SerializeField]
    TextMeshProUGUI hintText;

    public event System.Action<string, string> SubmitRequested;

    void Awake()
    {
        if (emailField != null)
            AppShellTmpFonts.Apply(emailField);
        if (passwordField != null)
            AppShellTmpFonts.Apply(passwordField);
        if (errorText != null)
            AppShellTmpFonts.Apply(errorText);
        if (hintText != null)
            AppShellTmpFonts.Apply(hintText);

        if (submitButton != null)
            submitButton.onClick.AddListener(OnSubmitClicked);

        if (hintText != null)
            hintText.text = "Demo · demo@vr.app · demo";
    }

    void OnDestroy()
    {
        if (submitButton != null)
            submitButton.onClick.RemoveListener(OnSubmitClicked);
    }

    void OnSubmitClicked()
    {
        SubmitRequested?.Invoke(
            emailField != null ? emailField.text : string.Empty,
            passwordField != null ? passwordField.text : string.Empty);
    }

    public void SetBusy(bool busy)
    {
        if (submitButton != null)
            submitButton.interactable = !busy;
    }

    public void SetError(string message)
    {
        if (errorText == null)
            return;
        errorText.text = message ?? string.Empty;
        errorText.gameObject.SetActive(!string.IsNullOrEmpty(message));
    }

    public void ClearError() => SetError(null);
}
