#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Constrói UI premium do Bootstrap (TMP, cartões, gradiente, orbes).
/// </summary>
public static class AppBootstrapUIBuilder
{
    static Sprite _rounded;
    static Sprite _glow;

    public static void BuildAll(Transform screensRoot, ScenarioCatalog catalog, out AppFlowController flow)
    {
        AppUIAssetsGenerator.EnsureGenerated();
        MaasAreaIconGenerator.EnsureGenerated();
        _rounded = AppUIAssetsGenerator.LoadRoundedSprite();
        _glow = AppUIAssetsGenerator.LoadGlowSprite();

        var bg = CreateBackground(screensRoot.parent);
        bg.transform.SetAsFirstSibling();

        var splash = BuildSplash(screensRoot);
        var login = BuildLogin(screensRoot);
        var select = BuildScenarioSelect(screensRoot);
        var loading = BuildLoading(screensRoot);

        var flowGo = new GameObject("AppFlow");
        flow = flowGo.AddComponent<AppFlowController>();
        var so = new SerializedObject(flow);
        so.FindProperty("scenarioCatalog").objectReferenceValue = catalog;
        so.FindProperty("splashScreen").objectReferenceValue = splash;
        so.FindProperty("loginScreen").objectReferenceValue = login;
        so.FindProperty("scenarioSelectScreen").objectReferenceValue = select;
        so.FindProperty("loadingScreen").objectReferenceValue = loading;
        so.ApplyModifiedPropertiesWithoutUndo();

        splash.gameObject.SetActive(true);
        login.gameObject.SetActive(false);
        select.gameObject.SetActive(false);
        loading.gameObject.SetActive(false);

        AppBootstrapTmpFontFix.FixAllTmpInScene();
    }

    static GameObject CreateBackground(Transform canvasRoot)
    {
        var root = CreateRect(canvasRoot, "Background", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var grad = AppUIAssetsGenerator.LoadGradientSprite();
        if (grad != null)
        {
            var img = root.gameObject.AddComponent<Image>();
            img.sprite = grad;
            img.type = Image.Type.Simple;
            img.color = Color.white;
        }
        else
        {
            root.gameObject.AddComponent<Image>().color = AppShellTheme.BgDeep;
        }

        var orbCyan = CreateGlowOrb(root.transform, "OrbCyan",
            new Vector2(0.12f, 0.62f), new Vector2(0.34f, 0.88f), AppShellTheme.Accent, 0.35f);
        var orbViolet = CreateGlowOrb(root.transform, "OrbViolet",
            new Vector2(0.68f, 0.08f), new Vector2(0.95f, 0.42f), AppShellTheme.AccentSoft, 0.28f);

        var fx = root.gameObject.AddComponent<AppShellBackgroundEffect>();
        var fxSo = new SerializedObject(fx);
        fxSo.FindProperty("orbCyan").objectReferenceValue = orbCyan;
        fxSo.FindProperty("orbViolet").objectReferenceValue = orbViolet;
        fxSo.ApplyModifiedPropertiesWithoutUndo();
        return root.gameObject;
    }

    static RectTransform CreateGlowOrb(Transform parent, string name, Vector2 min, Vector2 max, Color tint, float alpha)
    {
        var go = CreateRect(parent, name, min, max, Vector2.zero, Vector2.zero);
        var img = go.gameObject.AddComponent<Image>();
        img.sprite = _glow;
        img.color = new Color(tint.r, tint.g, tint.b, alpha);
        img.raycastTarget = false;
        return go;
    }

    static SplashScreenPanel BuildSplash(Transform parent)
    {
        var panel = CreateScreenPanel(parent, "SplashScreen");
        var splash = panel.AddComponent<SplashScreenPanel>();

        var card = CreatePortraitCard(panel.transform, 0.08f, 0.22f, 0.92f, 0.88f);

        var emblem = CreateRect(card, "Emblem", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(-80f, 8f), new Vector2(80f, 168f));
        var emblemImg = emblem.gameObject.AddComponent<Image>();
        emblemImg.sprite = _rounded;
        emblemImg.type = Image.Type.Sliced;
        emblemImg.color = AppShellTheme.Accent;
        emblem.gameObject.AddComponent<AppShellLogoPulse>();

        var mark = CreateTmp(emblem, "VR", 52, FontStyles.Bold, TextAlignmentOptions.Center,
            Vector2.zero, Vector2.one, AppShellTheme.CtaText);

        var title = CreateTmp(card, "Title", 76, FontStyles.Bold, TextAlignmentOptions.Center,
            new Vector2(0.06f, 0.36f), new Vector2(0.94f, 0.58f), AppShellTheme.TextPrimary);
        title.text = "MAAS VR";

        var subtitle = CreateTmp(card, "Subtitle", 28, FontStyles.Normal, TextAlignmentOptions.Center,
            new Vector2(0.08f, 0.22f), new Vector2(0.92f, 0.36f), AppShellTheme.TextMuted);
        subtitle.text = "Experiência imersiva com Cardboard";

        var tap = CreatePrimaryButton(card, "TapToContinue", "Continuar",
            new Vector2(0.08f, 0.05f), new Vector2(0.92f, 0.16f), 28);
        tap.onClick.AddListener(splash.OnTapAdvance);

        var badge = CreateTmp(panel.transform, "Badge", 18, FontStyles.Normal, TextAlignmentOptions.Bottom,
            new Vector2(0f, 0f), new Vector2(1f, 0.06f), AppShellTheme.TextDim);
        badge.text = "Toque na tela ou aguarde para continuar";
        badge.raycastTarget = false;

        var splashSo = new SerializedObject(splash);
        splashSo.FindProperty("subtitleText").objectReferenceValue = subtitle;
        splashSo.FindProperty("autoAdvanceSeconds").floatValue = 4f;
        splashSo.ApplyModifiedPropertiesWithoutUndo();
        return splash;
    }

    static LoginScreenPanel BuildLogin(Transform parent)
    {
        var panel = CreateScreenPanel(parent, "LoginScreen");
        var login = panel.AddComponent<LoginScreenPanel>();

        var card = CreatePortraitCard(panel.transform, 0.07f, 0.12f, 0.93f, 0.92f);

        var brand = CreateTmp(card, "Brand", 52, FontStyles.Bold, TextAlignmentOptions.Top,
            new Vector2(0.08f, 0.84f), new Vector2(0.92f, 0.97f), AppShellTheme.TextPrimary);
        brand.text = "MaaS VR";

        var header = CreateTmp(card, "Header", 36, FontStyles.Bold, TextAlignmentOptions.Top,
            new Vector2(0.08f, 0.74f), new Vector2(0.92f, 0.84f), AppShellTheme.TextPrimary);
        header.text = "Entrar";

        var sub = CreateTmp(card, "Subheader", 22, FontStyles.Normal, TextAlignmentOptions.Top,
            new Vector2(0.08f, 0.64f), new Vector2(0.92f, 0.74f), AppShellTheme.TextMuted);
        sub.text = "Acesso às onze áreas MAAS de equilíbrio de vida";

        var email = CreateStyledLoginField(card, "EmailField", "E-mail", "seu@email.com",
            new Vector2(0.08f, 0.47f), new Vector2(0.92f, 0.61f));
        var pass = CreateStyledLoginField(card, "PasswordField", "Senha", "sua senha",
            new Vector2(0.08f, 0.31f), new Vector2(0.92f, 0.45f), password: true);

        var error = CreateTmp(card, "ErrorText", 18, FontStyles.Normal, TextAlignmentOptions.Center,
            new Vector2(0.08f, 0.24f), new Vector2(0.92f, 0.3f), AppShellTheme.Error);
        error.gameObject.SetActive(false);

        var hintPill = CreateRect(card, "HintPill", new Vector2(0.12f, 0.16f), new Vector2(0.88f, 0.23f),
            Vector2.zero, Vector2.zero);
        var hintPillImg = hintPill.gameObject.AddComponent<Image>();
        hintPillImg.sprite = _rounded;
        hintPillImg.type = Image.Type.Sliced;
        hintPillImg.color = AppShellTheme.HintPillBg;
        hintPillImg.raycastTarget = false;

        var hint = CreateTmp(hintPill, "Hint", 16, FontStyles.Normal, TextAlignmentOptions.Center,
            new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.92f), AppShellTheme.TextMuted);
        hint.text = "Conta demo · demo@vr.app · senha demo";
        hint.raycastTarget = false;

        var submit = CreateLoginCtaButton(card, "SubmitButton", "Entrar",
            new Vector2(0.08f, 0.04f), new Vector2(0.92f, 0.14f));

        var loginSo = new SerializedObject(login);
        loginSo.FindProperty("emailField").objectReferenceValue = email;
        loginSo.FindProperty("passwordField").objectReferenceValue = pass;
        loginSo.FindProperty("errorText").objectReferenceValue = error;
        loginSo.FindProperty("submitButton").objectReferenceValue = submit;
        loginSo.FindProperty("hintText").objectReferenceValue = hint;
        loginSo.ApplyModifiedPropertiesWithoutUndo();
        return login;
    }

    static ScenarioSelectPanel BuildScenarioSelect(Transform parent)
    {
        var panel = CreateScreenPanel(parent, "ScenarioSelectScreen");
        var select = panel.AddComponent<ScenarioSelectPanel>();

        var welcome = CreateTmp(panel.transform, "Welcome", 42, FontStyles.Bold, TextAlignmentOptions.Top,
            new Vector2(0.06f, 0.9f), new Vector2(0.94f, 0.97f), AppShellTheme.TextPrimary);
        welcome.text = "Suas áreas MAAS";

        var sub = CreateTmp(panel.transform, "WelcomeSub", 22, FontStyles.Normal, TextAlignmentOptions.Top,
            new Vector2(0.06f, 0.83f), new Vector2(0.94f, 0.9f), AppShellTheme.TextMuted);
        sub.text = "Onze dimensões para explorar em VR";

        var scrollGo = CreateRect(panel.transform, "ScrollView", new Vector2(0.05f, 0.13f), new Vector2(0.95f, 0.81f),
            Vector2.zero, Vector2.zero);
        var scroll = scrollGo.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = false;

        var viewport = CreateRect(scrollGo, "Viewport", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        viewport.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.12f);
        var mask = viewport.gameObject.AddComponent<Mask>();
        mask.showMaskGraphic = false;
        scroll.viewport = viewport;

        var content = CreateRect(viewport, "Content", new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(0, 0), new Vector2(0, 0));
        content.pivot = new Vector2(0.5f, 1f);
        var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 16;
        vlg.padding = new RectOffset(6, 6, 10, 20);
        vlg.childControlHeight = true;
        vlg.childForceExpandHeight = false;
        vlg.childControlWidth = true;
        vlg.childForceExpandWidth = true;
        content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.content = content;

        var prefab = BuildScenarioRowPrefab();
        prefab.SetActive(false);

        var logout = CreateGhostButton(panel.transform, "LogoutButton", "Sair da conta",
            new Vector2(0.18f, 0.025f), new Vector2(0.82f, 0.095f), 20);

        var selectSo = new SerializedObject(select);
        selectSo.FindProperty("welcomeText").objectReferenceValue = welcome;
        selectSo.FindProperty("subtitleText").objectReferenceValue = sub;
        selectSo.FindProperty("listContent").objectReferenceValue = content;
        selectSo.FindProperty("scenarioButtonPrefab").objectReferenceValue = prefab;
        selectSo.FindProperty("logoutButton").objectReferenceValue = logout;
        selectSo.ApplyModifiedPropertiesWithoutUndo();

        prefab.transform.SetParent(panel.transform, false);
        return select;
    }

    static GameObject BuildScenarioRowPrefab()
    {
        const float cardH = AppShellTheme.ScenarioCardHeight;
        var row = CreateRect(null, "ScenarioRowPrefab", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        row.sizeDelta = new Vector2(0, cardH);
        var le = row.gameObject.AddComponent<LayoutElement>();
        le.minHeight = cardH;
        le.preferredHeight = cardH;

        var img = row.gameObject.AddComponent<Image>();
        img.sprite = _rounded;
        img.type = Image.Type.Sliced;
        img.color = new Color(0.11f, 0.14f, 0.22f, 0.98f);

        var outline = row.gameObject.AddComponent<Outline>();
        outline.effectColor = AppShellTheme.CardBorder;
        outline.effectDistance = new Vector2(2f, -2f);

        var button = row.gameObject.AddComponent<Button>();
        ApplyButtonColors(button, new Color(0.12f, 0.16f, 0.24f), new Color(0.18f, 0.24f, 0.34f));

        var accentBar = CreateRect(row, "AccentBar", new Vector2(0f, 0.08f), new Vector2(0f, 0.92f),
            new Vector2(12f, 0f), new Vector2(22f, 0f));
        accentBar.gameObject.AddComponent<Image>().color = AppShellTheme.Accent;

        var thumbFrame = CreateRect(row, "ThumbnailFrame", new Vector2(0.03f, 0.1f), new Vector2(0.34f, 0.9f),
            Vector2.zero, Vector2.zero);
        var thumbFrameImg = thumbFrame.gameObject.AddComponent<Image>();
        thumbFrameImg.sprite = _rounded;
        thumbFrameImg.type = Image.Type.Sliced;
        thumbFrameImg.color = new Color(0.06f, 0.08f, 0.12f, 0.9f);

        var thumb = CreateRect(thumbFrame, "Thumbnail", new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.94f),
            Vector2.zero, Vector2.zero);
        var thumbImg = thumb.gameObject.AddComponent<Image>();
        thumbImg.sprite = _rounded;
        thumbImg.preserveAspect = true;
        thumbImg.color = Color.white;

        var codeBg = CreateRect(row, "CodeBg", new Vector2(0.36f, 0.72f), new Vector2(0.52f, 0.9f),
            Vector2.zero, Vector2.zero);
        codeBg.gameObject.AddComponent<Image>().sprite = _rounded;
        codeBg.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.14f);

        CreateTmp(codeBg, "AreaCode", 24, FontStyles.Bold, TextAlignmentOptions.Center,
            Vector2.zero, Vector2.one, AppShellTheme.Accent).text = "01";

        CreateTmp(row, "Title", 30, FontStyles.Bold, TextAlignmentOptions.TopLeft,
            new Vector2(0.36f, 0.52f), new Vector2(0.88f, 0.72f), AppShellTheme.TextPrimary).text = "Área";
        CreateTmp(row, "Description", 20, FontStyles.Normal, TextAlignmentOptions.TopLeft,
            new Vector2(0.36f, 0.12f), new Vector2(0.88f, 0.52f), AppShellTheme.TextMuted).text = "Descrição";
        CreateTmp(row, "Chevron", 36, FontStyles.Bold, TextAlignmentOptions.MidlineRight,
            new Vector2(0.9f, 0.2f), new Vector2(0.98f, 0.8f), AppShellTheme.TextMuted).text = "›";

        var cardView = row.gameObject.AddComponent<ScenarioAreaCardView>();
        var cardSo = new SerializedObject(cardView);
        cardSo.FindProperty("thumbnailImage").objectReferenceValue = thumbImg;
        cardSo.FindProperty("accentBarImage").objectReferenceValue = accentBar.GetComponent<Image>();
        cardSo.FindProperty("areaCodeText").objectReferenceValue =
            codeBg.Find("AreaCode")?.GetComponent<TextMeshProUGUI>();
        cardSo.FindProperty("titleText").objectReferenceValue =
            row.Find("Title")?.GetComponent<TextMeshProUGUI>();
        cardSo.FindProperty("descriptionText").objectReferenceValue =
            row.Find("Description")?.GetComponent<TextMeshProUGUI>();
        cardSo.ApplyModifiedPropertiesWithoutUndo();

        return row.gameObject;
    }

    static LoadingPanel BuildLoading(Transform parent)
    {
        var panel = CreateScreenPanel(parent, "LoadingScreen");
        var loading = panel.AddComponent<LoadingPanel>();

        var card = CreatePortraitCard(panel.transform, 0.12f, 0.32f, 0.88f, 0.68f);

        var status = CreateTmp(card, "Status", 28, FontStyles.Normal, TextAlignmentOptions.Center,
            new Vector2(0.08f, 0.55f), new Vector2(0.92f, 0.72f), AppShellTheme.TextPrimary);
        status.text = "Preparando VR…";

        var barBg = CreateRect(card, "ProgressBar", new Vector2(0.1f, 0.32f), new Vector2(0.9f, 0.42f),
            Vector2.zero, Vector2.zero);
        barBg.gameObject.AddComponent<Image>().sprite = _rounded;
        barBg.GetComponent<Image>().type = Image.Type.Sliced;
        barBg.GetComponent<Image>().color = new Color(0.08f, 0.1f, 0.16f, 1f);

        var fillArea = CreateRect(barBg, "Fill Area", Vector2.zero, Vector2.one, new Vector2(6, 6), new Vector2(-6, -6));
        var fill = CreateRect(fillArea, "Fill", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        fill.gameObject.AddComponent<Image>().sprite = _rounded;
        fill.GetComponent<Image>().type = Image.Type.Sliced;
        fill.GetComponent<Image>().color = AppShellTheme.Accent;

        var slider = barBg.gameObject.AddComponent<Slider>();
        slider.fillRect = fill;
        slider.minValue = 0;
        slider.maxValue = 1;
        slider.interactable = false;

        var loadingSo = new SerializedObject(loading);
        loadingSo.FindProperty("progressBar").objectReferenceValue = slider;
        loadingSo.FindProperty("statusText").objectReferenceValue = status;
        loadingSo.ApplyModifiedPropertiesWithoutUndo();
        return loading;
    }

    static RectTransform CreatePortraitCard(Transform parent, float minX, float minY, float maxX, float maxY)
    {
        var card = CreateRect(parent, "Card", new Vector2(minX, minY), new Vector2(maxX, maxY), Vector2.zero, Vector2.zero);
        StyleCard(card.gameObject);
        return card;
    }

    static RectTransform CreateCenterCard(Transform parent, float width, float height)
    {
        var card = CreateRect(parent, "Card", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(-width * 0.5f, -height * 0.5f), new Vector2(width * 0.5f, height * 0.5f));
        StyleCard(card.gameObject);
        return card;
    }

    static void StyleCard(GameObject card)
    {
        var img = card.GetComponent<Image>() ?? card.AddComponent<Image>();
        img.sprite = _rounded;
        img.type = Image.Type.Sliced;
        img.color = AppShellTheme.Card;
        var outline = card.GetComponent<Outline>() ?? card.AddComponent<Outline>();
        outline.effectColor = AppShellTheme.CardBorder;
        outline.effectDistance = new Vector2(1.5f, -1.5f);
    }

    static GameObject CreateScreenPanel(Transform parent, string name)
    {
        var go = CreateRect(parent, name, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
        var img = go.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0);
        img.raycastTarget = false;
        return go;
    }

    static Button CreatePrimaryButton(Transform parent, string name, string label, Vector2 min, Vector2 max,
        float fontSize = 24)
    {
        var rt = CreateRect(parent, name, min, max, Vector2.zero, Vector2.zero);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = _rounded;
        img.type = Image.Type.Sliced;
        img.color = AppShellTheme.Accent;
        var btn = rt.gameObject.AddComponent<Button>();
        ApplyButtonColors(btn, AppShellTheme.Accent, new Color(0.5f, 0.95f, 1f, 1f));
        CreateTmp(rt, "Label", fontSize, FontStyles.Bold, TextAlignmentOptions.Center,
            Vector2.zero, Vector2.one, AppShellTheme.CtaText).text = label;
        return btn;
    }

    static Button CreateGhostButton(Transform parent, string name, string label, Vector2 min, Vector2 max,
        float fontSize = 18)
    {
        var rt = CreateRect(parent, name, min, max, Vector2.zero, Vector2.zero);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = _rounded;
        img.type = Image.Type.Sliced;
        img.color = AppShellTheme.GhostButton;
        var btn = rt.gameObject.AddComponent<Button>();
        ApplyButtonColors(btn, AppShellTheme.GhostButton, new Color(0.22f, 0.28f, 0.38f));
        CreateTmp(rt, "Label", fontSize, FontStyles.Normal, TextAlignmentOptions.Center,
            Vector2.zero, Vector2.one, AppShellTheme.TextMuted).text = label;
        return btn;
    }

    static void ApplyButtonColors(Button btn, Color normal, Color highlighted)
    {
        var c = btn.colors;
        c.normalColor = normal;
        c.highlightedColor = highlighted;
        c.pressedColor = highlighted * 0.85f;
        c.selectedColor = normal;
        btn.colors = c;
    }

    static TMP_InputField CreateStyledLoginField(Transform parent, string fieldName, string label,
        string placeholder, Vector2 min, Vector2 max, bool password = false)
    {
        const float fontSize = 24f;
        var group = CreateRect(parent, fieldName + "Group", min, max, Vector2.zero, Vector2.zero);

        var labelTmp = CreateTmp(group, "Label", 15, FontStyles.Bold, TextAlignmentOptions.BottomLeft,
            new Vector2(0f, 0.76f), new Vector2(1f, 1f), AppShellTheme.TextMuted);
        labelTmp.text = label.ToUpperInvariant();
        labelTmp.characterSpacing = 6f;
        labelTmp.raycastTarget = false;

        var shell = CreateRect(group, fieldName + "Shell", new Vector2(0f, 0f), new Vector2(1f, 0.72f),
            Vector2.zero, Vector2.zero);
        var shellImg = shell.gameObject.AddComponent<Image>();
        shellImg.sprite = _rounded;
        shellImg.type = Image.Type.Sliced;
        shellImg.color = AppShellTheme.InputBorder;

        var inner = CreateRect(shell, "Inner", new Vector2(0.012f, 0.14f), new Vector2(0.988f, 0.86f),
            Vector2.zero, Vector2.zero);
        var innerImg = inner.gameObject.AddComponent<Image>();
        innerImg.sprite = _rounded;
        innerImg.type = Image.Type.Sliced;
        innerImg.color = AppShellTheme.InputBg;
        innerImg.raycastTarget = true;

        var accent = CreateRect(shell, "Accent", new Vector2(0f, 0.12f), new Vector2(0f, 0.88f),
            new Vector2(14f, 0f), new Vector2(22f, 0f));
        var accentImg = accent.gameObject.AddComponent<Image>();
        accentImg.sprite = _rounded;
        accentImg.color = AppShellTheme.InputAccentIdle;
        accentImg.raycastTarget = false;

        var icon = CreateTmp(shell, "Icon", 22, FontStyles.Normal, TextAlignmentOptions.Center,
            new Vector2(0.04f, 0.18f), new Vector2(0.14f, 0.82f), AppShellTheme.Accent);
        icon.text = password ? "●" : "@";
        icon.raycastTarget = false;

        var fieldRoot = CreateRect(inner, "Input", Vector2.zero, Vector2.one,
            new Vector2(52f, 10f), new Vector2(-12f, -10f));
        var field = fieldRoot.gameObject.AddComponent<TMP_InputField>();

        var text = CreateTmp(fieldRoot, "Text", fontSize, FontStyles.Normal, TextAlignmentOptions.MidlineLeft,
            Vector2.zero, Vector2.one, AppShellTheme.TextPrimary);
        text.raycastTarget = false;

        var ph = CreateTmp(fieldRoot, "Placeholder", fontSize, FontStyles.Normal, TextAlignmentOptions.MidlineLeft,
            Vector2.zero, Vector2.one, AppShellTheme.TextDim);
        ph.text = placeholder;
        ph.fontStyle = FontStyles.Italic;
        ph.raycastTarget = false;

        field.textViewport = fieldRoot;
        field.textComponent = text;
        field.placeholder = ph;
        ApplyTmpInputFieldFont(field, fontSize);
        field.caretColor = AppShellTheme.Accent;
        field.selectionColor = new Color(AppShellTheme.Accent.r, AppShellTheme.Accent.g, AppShellTheme.Accent.b, 0.28f);
        field.pointSize = fontSize;
        if (password)
            field.contentType = TMP_InputField.ContentType.Password;

        var style = fieldRoot.gameObject.AddComponent<AppShellInputFieldStyle>();
        var styleSo = new SerializedObject(style);
        styleSo.FindProperty("borderImage").objectReferenceValue = shellImg;
        styleSo.FindProperty("accentImage").objectReferenceValue = accentImg;
        styleSo.ApplyModifiedPropertiesWithoutUndo();

        return field;
    }

    static Button CreateLoginCtaButton(Transform parent, string name, string label, Vector2 min, Vector2 max)
    {
        var wrap = CreateRect(parent, name + "Wrap", min, max, Vector2.zero, Vector2.zero);

        var shadow = CreateRect(wrap, "Shadow", new Vector2(0.02f, 0f), new Vector2(0.98f, 0.88f),
            Vector2.zero, Vector2.zero);
        var shadowImg = shadow.gameObject.AddComponent<Image>();
        shadowImg.sprite = _rounded;
        shadowImg.type = Image.Type.Sliced;
        shadowImg.color = AppShellTheme.ButtonShadow;
        shadowImg.raycastTarget = false;

        var rt = CreateRect(wrap, name, new Vector2(0f, 0.1f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = _rounded;
        img.type = Image.Type.Sliced;
        img.color = AppShellTheme.ButtonBottom;

        var shine = CreateRect(rt, "Shine", new Vector2(0.06f, 0.48f), new Vector2(0.94f, 0.92f),
            Vector2.zero, Vector2.zero);
        var shineImg = shine.gameObject.AddComponent<Image>();
        shineImg.sprite = _rounded;
        shineImg.type = Image.Type.Sliced;
        shineImg.color = AppShellTheme.ButtonTop;
        shineImg.raycastTarget = false;

        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        ApplyButtonColors(btn, AppShellTheme.ButtonBottom, AppShellTheme.ButtonTop);

        var labelTmp = CreateTmp(rt, "Label", 28, FontStyles.Bold, TextAlignmentOptions.Center,
            Vector2.zero, Vector2.one, AppShellTheme.CtaText);
        labelTmp.text = label;
        labelTmp.characterSpacing = 2f;
        return btn;
    }

    static TMP_InputField CreateTmpInput(Transform parent, string name, string placeholder, Vector2 min, Vector2 max,
        float fontSize = 22, bool password = false)
    {
        var rt = CreateRect(parent, name, min, max, Vector2.zero, Vector2.zero);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = _rounded;
        img.type = Image.Type.Sliced;
        img.color = new Color(0.06f, 0.08f, 0.13f, 1f);

        var field = rt.gameObject.AddComponent<TMP_InputField>();
        var text = CreateTmp(rt, "Text", fontSize, FontStyles.Normal, TextAlignmentOptions.MidlineLeft,
            new Vector2(0.06f, 0.1f), new Vector2(0.94f, 0.9f), AppShellTheme.TextPrimary);
        text.raycastTarget = false;
        var ph = CreateTmp(rt, "Placeholder", fontSize, FontStyles.Italic, TextAlignmentOptions.MidlineLeft,
            new Vector2(0.06f, 0.1f), new Vector2(0.94f, 0.9f), AppShellTheme.TextDim);
        ph.text = placeholder;
        ph.raycastTarget = false;

        field.textViewport = rt;
        field.textComponent = text;
        field.placeholder = ph;
        ApplyTmpInputFieldFont(field, fontSize);
        if (password)
            field.contentType = TMP_InputField.ContentType.Password;

        return field;
    }

    static void ApplyTmpInputFieldFont(TMP_InputField field, float pointSize)
    {
        var font = AppShellTmpFonts.Default;
        if (font == null)
            return;

        var so = new SerializedObject(field);
        so.FindProperty("m_GlobalFontAsset").objectReferenceValue = font;
        so.FindProperty("m_GlobalPointSize").floatValue = pointSize;
        so.ApplyModifiedPropertiesWithoutUndo();

        field.fontAsset = font;
        if (field.textComponent != null)
            AppShellTmpFonts.Apply(field.textComponent);
        if (field.placeholder is TextMeshProUGUI placeholder)
            AppShellTmpFonts.Apply(placeholder);
    }

    static TextMeshProUGUI CreateTmp(Transform parent, string name, float size, FontStyles style,
        TextAlignmentOptions align, Vector2 min, Vector2 max, Color color)
    {
        var rt = CreateRect(parent, name, min, max, Vector2.zero, Vector2.zero);
        var tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
        AppShellTmpFonts.Apply(tmp);
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.alignment = align;
        tmp.color = color;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        return tmp;
    }

    static RectTransform CreateRect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offsetMin, Vector2 offsetMax)
    {
        var go = new GameObject(name);
        if (parent != null)
            go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
        return rt;
    }
}
#endif
