using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Liga um card da lista de cenários aos dados de <see cref="ScenarioDefinition"/>.
/// </summary>
public class ScenarioAreaCardView : MonoBehaviour
{
    [SerializeField]
    Image thumbnailImage;

    [SerializeField]
    Image accentBarImage;

    [SerializeField]
    TextMeshProUGUI areaCodeText;

    [SerializeField]
    TextMeshProUGUI titleText;

    [SerializeField]
    TextMeshProUGUI descriptionText;

    public void Bind(ScenarioDefinition scenario)
    {
        if (scenario == null)
            return;

        if (areaCodeText != null)
            areaCodeText.text = string.IsNullOrEmpty(scenario.areaCode) ? "·" : scenario.areaCode;

        if (titleText != null)
            titleText.text = scenario.displayName;

        if (descriptionText != null)
            descriptionText.text = scenario.description;

        if (accentBarImage != null)
            accentBarImage.color = scenario.accentColor;

        ApplyThumbnail(scenario);
    }

    void ApplyThumbnail(ScenarioDefinition scenario)
    {
        if (thumbnailImage == null)
            return;

        var sprite = ScenarioThumbnailResolver.Resolve(scenario);
        thumbnailImage.preserveAspect = true;
        thumbnailImage.type = Image.Type.Simple;
        thumbnailImage.raycastTarget = false;

        if (sprite != null)
        {
            thumbnailImage.sprite = sprite;
            thumbnailImage.color = Color.white;
            thumbnailImage.enabled = true;
            return;
        }

        thumbnailImage.sprite = null;
        thumbnailImage.color = scenario.accentColor * 0.55f;
        thumbnailImage.enabled = true;
    }
}
