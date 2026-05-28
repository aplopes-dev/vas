using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Lista vertical de áreas MAAS (cards com ícone ilustrado).
/// </summary>
public class ScenarioSelectPanel : AppScreenBase
{
    [SerializeField]
    TextMeshProUGUI welcomeText;

    [SerializeField]
    TextMeshProUGUI subtitleText;

    [SerializeField]
    Transform listContent;

    [SerializeField]
    GameObject scenarioButtonPrefab;

    [SerializeField]
    Button logoutButton;

    public event Action<ScenarioDefinition> ScenarioChosen;
    public event Action LogoutRequested;

    void Awake()
    {
        AppShellTmpFonts.ApplyAllInChildren(gameObject);
        if (logoutButton != null)
            logoutButton.onClick.AddListener(() => LogoutRequested?.Invoke());
    }

    void OnDestroy()
    {
        if (logoutButton != null)
            logoutButton.onClick.RemoveAllListeners();
    }

    public void SetWelcome(string displayName)
    {
        if (welcomeText != null)
            welcomeText.text = string.IsNullOrEmpty(displayName)
                ? "Suas áreas MAAS"
                : $"Olá, {displayName}";

        if (subtitleText != null)
            subtitleText.text = "Toque num card ou fale o nome da área (ex.: SERVIR, SAÚDE)";
    }

    public void BindCatalog(ScenarioCatalog catalog)
    {
        if (listContent == null || scenarioButtonPrefab == null || catalog == null)
            return;

        for (var i = listContent.childCount - 1; i >= 0; i--)
            Destroy(listContent.GetChild(i).gameObject);

        foreach (var scenario in catalog.scenarios)
        {
            if (scenario == null)
                continue;

            var row = Instantiate(scenarioButtonPrefab, listContent);
            row.SetActive(true);
            AppShellTmpFonts.ApplyAllInChildren(row);

            var cardView = row.GetComponent<ScenarioAreaCardView>();
            if (cardView != null)
                cardView.Bind(scenario);
            else
                BindRowLegacy(row.transform, scenario);

            var button = row.GetComponent<Button>();
            var captured = scenario;
            if (button != null)
                button.onClick.AddListener(() => ScenarioChosen?.Invoke(captured));
        }
    }

    static void BindRowLegacy(Transform row, ScenarioDefinition scenario)
    {
        var code = row.Find("AreaCode")?.GetComponent<TextMeshProUGUI>();
        if (code != null)
            code.text = string.IsNullOrEmpty(scenario.areaCode) ? "·" : scenario.areaCode;

        var title = row.Find("Title")?.GetComponent<TextMeshProUGUI>();
        if (title != null)
            title.text = scenario.displayName;

        var desc = row.Find("Description")?.GetComponent<TextMeshProUGUI>();
        if (desc != null)
            desc.text = scenario.description;

        var accentBar = row.Find("AccentBar")?.GetComponent<Image>();
        if (accentBar != null)
            accentBar.color = scenario.accentColor;

        var thumb = row.Find("ThumbnailFrame/Thumbnail")?.GetComponent<Image>()
                    ?? row.Find("Thumbnail")?.GetComponent<Image>();
        if (thumb == null)
            return;

        var sprite = ScenarioThumbnailResolver.Resolve(scenario);
        thumb.preserveAspect = true;
        thumb.type = Image.Type.Simple;
        thumb.sprite = sprite;
        thumb.color = sprite != null ? Color.white : scenario.accentColor * 0.55f;
        thumb.enabled = true;
    }
}
