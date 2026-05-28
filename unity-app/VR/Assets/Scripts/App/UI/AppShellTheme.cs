using UnityEngine;

/// <summary>
/// Paleta e métricas do shell Bootstrap (splash, login, cenários).
/// </summary>
public static class AppShellTheme
{
    public static readonly Color BgDeep = new(0.04f, 0.06f, 0.11f, 1f);
    public static readonly Color Surface = new(0.09f, 0.12f, 0.18f, 0.92f);
    public static readonly Color Card = new(0.11f, 0.14f, 0.22f, 0.96f);
    public static readonly Color CardBorder = new(0.28f, 0.38f, 0.55f, 0.35f);
    public static readonly Color Accent = new(0.36f, 0.88f, 1f, 1f);
    public static readonly Color AccentSoft = new(0.55f, 0.45f, 1f, 0.9f);
    public static readonly Color TextPrimary = new(0.96f, 0.98f, 1f, 1f);
    public static readonly Color TextMuted = new(0.58f, 0.66f, 0.78f, 1f);
    public static readonly Color TextDim = new(0.42f, 0.5f, 0.62f, 1f);
    public static readonly Color Error = new(1f, 0.42f, 0.45f, 1f);
    public static readonly Color CtaText = new(0.04f, 0.08f, 0.14f, 1f);
    public static readonly Color GhostButton = new(0.16f, 0.2f, 0.3f, 0.85f);
    public static readonly Color InputBg = new(0.05f, 0.07f, 0.12f, 1f);
    public static readonly Color InputBorder = new(0.2f, 0.28f, 0.42f, 0.65f);
    public static readonly Color InputBorderFocus = new(0.36f, 0.88f, 1f, 0.95f);
    public static readonly Color InputAccentIdle = new(0.26f, 0.42f, 0.58f, 0.75f);
    public static readonly Color ButtonTop = new(0.48f, 0.94f, 1f, 1f);
    public static readonly Color ButtonBottom = new(0.22f, 0.62f, 0.92f, 1f);
    public static readonly Color ButtonShadow = new(0f, 0.05f, 0.12f, 0.5f);
    public static readonly Color HintPillBg = new(0.07f, 0.1f, 0.16f, 0.92f);

    public const float CardMaxWidth = 520f;
    public const float CardPadding = 40f;
    public const float FieldHeight = 72f;
    public const float ButtonHeight = 68f;
    public const float ScenarioCardHeight = 220f;
    public const float CornerRadius = 20f;
}
