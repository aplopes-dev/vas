using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Realça borda e faixa lateral do campo ao focar (login Bootstrap).
/// </summary>
[RequireComponent(typeof(TMP_InputField))]
public class AppShellInputFieldStyle : MonoBehaviour
{
    [SerializeField]
    Image borderImage;

    [SerializeField]
    Image accentImage;

    TMP_InputField _field;

    void Awake()
    {
        _field = GetComponent<TMP_InputField>();
        if (_field == null)
            return;

        _field.onSelect.AddListener(_ => SetFocused(true));
        _field.onDeselect.AddListener(_ => SetFocused(false));
        SetFocused(_field.isFocused);
    }

    void OnDestroy()
    {
        if (_field == null)
            return;

        _field.onSelect.RemoveAllListeners();
        _field.onDeselect.RemoveAllListeners();
    }

    public void Configure(Image border, Image accent)
    {
        borderImage = border;
        accentImage = accent;
    }

    void SetFocused(bool focused)
    {
        if (borderImage != null)
            borderImage.color = focused ? AppShellTheme.InputBorderFocus : AppShellTheme.InputBorder;

        if (accentImage != null)
            accentImage.color = focused ? AppShellTheme.Accent : AppShellTheme.InputAccentIdle;
    }
}
