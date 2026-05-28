using UnityEngine;

/// <summary>
/// Monta o ambiente VR temático para cada área MAAS (primitivas URP).
/// </summary>
public static class MaasAreaShowcaseBuilder
{
    public static string FocusRootName => MaasShowcasePrimitives.FocusRootName;

    public static int CountMeshRenderersUnder(Transform root) =>
        MaasShowcasePrimitives.CountMeshRenderersUnder(root);

    public static void RebuildUnder(Transform environmentRoot, string areaId)
    {
        if (environmentRoot == null || string.IsNullOrEmpty(areaId))
            return;

        MaasShowcasePrimitives.ClearChildren(environmentRoot);
        if (areaId == "maas_financeiro")
            FinanceiroShowroomLighting.ApplyAmbient();
        else if (areaId == "maas_servir")
            ServirCityLighting.ApplyAmbient();
        else
            PremiumShowcaseLighting.ApplyAmbient();

        var accent = GetAccent(areaId);
        if (areaId is "maas_financeiro" or "maas_servir")
        {
            // Cenário = GLB importado (sem sala procedural).
        }
        else
        {
            MaasShowcasePrimitives.BuildSky(environmentRoot);
            MaasShowcasePrimitives.BuildShell(environmentRoot, accent);
            MaasShowcasePrimitives.BuildStartPad(environmentRoot, accent);
            MaasShowcasePrimitives.BuildTitlePanel(environmentRoot, accent, GetTitle(areaId));
        }

        switch (areaId)
        {
            case "maas_espiritual": BuildEspiritual(environmentRoot, accent); break;
            case "maas_parentes": BuildParentes(environmentRoot, accent); break;
            case "maas_conjugal": BuildConjugal(environmentRoot, accent); break;
            case "maas_filhos": BuildFilhos(environmentRoot, accent); break;
            case "maas_social": BuildSocial(environmentRoot, accent); break;
            case "maas_saude": BuildSaude(environmentRoot, accent); break;
            case "maas_servir": BuildServir(environmentRoot, accent); break;
            case "maas_intelectual": BuildIntelectual(environmentRoot, accent); break;
            case "maas_financeiro": BuildFinanceiro(environmentRoot, accent); break;
            case "maas_profissional": BuildProfissional(environmentRoot, accent); break;
            case "maas_emocional": BuildEmocional(environmentRoot, accent); break;
            default: BuildFinanceiro(environmentRoot, accent); break;
        }
    }

    public static bool IsMaasAreaId(string id) =>
        !string.IsNullOrEmpty(id) && id.StartsWith("maas_");

    public static string ResolveActiveAreaId()
    {
        var scenario = AppSession.SelectedScenario;
        if (scenario != null && IsMaasAreaId(scenario.scenarioId))
            return scenario.scenarioId;

        return null;
    }

    static Color GetAccent(string areaId)
    {
        foreach (var area in MaasAreaDefinitions.All)
        {
            if (area.Id == areaId)
                return area.Accent;
        }

        return AppShellTheme.Accent;
    }

    static string GetTitle(string areaId)
    {
        foreach (var area in MaasAreaDefinitions.All)
        {
            if (area.Id == areaId)
                return area.Title;
        }

        return "MAAS VR";
    }

    static void BuildEspiritual(Transform root, Color accent)
    {
        var focus = MaasShowcasePrimitives.CreateFocusRoot(root, new Vector3(0f, 0f, MaasShowcasePrimitives.FocusZ));
        var glow = MaasShowcaseMaterials.AccentGlow(accent);
        var stone = MaasShowcaseMaterials.Solid(accent * 0.55f, 0.35f, 0.05f);

        MaasShowcasePrimitives.CreateBox(focus.transform, "Altar", stone,
            new Vector3(0f, 0.22f, 0f), new Vector3(1.4f, 0.44f, 0.7f));
        MaasShowcasePrimitives.CreateSphere(focus.transform, "Light_Orb", glow,
            new Vector3(0f, 0.85f, 0f), 0.55f);
        for (var i = 0; i < 6; i++)
        {
            var a = i * Mathf.PI * 2f / 6f;
            MaasShowcasePrimitives.CreateBox(focus.transform, $"Ray_{i}", glow,
                new Vector3(Mathf.Sin(a) * 0.9f, 1.1f, Mathf.Cos(a) * 0.35f), new Vector3(0.08f, 0.5f, 0.08f));
        }

        MaasShowcasePrimitives.AddGazeTarget(focus.transform, new Vector3(0f, 0.45f, 0f), new Vector3(1.6f, 1.2f, 1f));
    }

    static void BuildParentes(Transform root, Color accent)
    {
        var focus = MaasShowcasePrimitives.CreateFocusRoot(root, new Vector3(0f, 0f, MaasShowcasePrimitives.FocusZ));
        var wall = MaasShowcaseMaterials.Solid(new Color(0.95f, 0.9f, 0.82f), 0.3f, 0.02f);
        var roof = MaasShowcaseMaterials.Solid(accent, 0.4f, 0.08f);
        var ink = MaasShowcaseMaterials.Solid(new Color(0.15f, 0.16f, 0.2f));

        MaasShowcasePrimitives.CreateBox(focus.transform, "House", wall,
            new Vector3(0f, 0.55f, 0f), new Vector3(2.2f, 1.1f, 1.6f));
        MaasShowcasePrimitives.CreateBox(focus.transform, "Roof", roof,
            new Vector3(0f, 1.25f, 0f), new Vector3(2.5f, 0.2f, 1.9f));
        MaasShowcasePrimitives.CreateBox(focus.transform, "Door", ink,
            new Vector3(0f, 0.35f, 0.82f), new Vector3(0.45f, 0.65f, 0.08f));
        MaasShowcasePrimitives.CreatePerson(focus.transform, -0.55f, 0f, 0.5f, ink, 0.95f);
        MaasShowcasePrimitives.CreatePerson(focus.transform, 0f, 0f, 0.55f, MaasShowcaseMaterials.Solid(accent), 1.05f);
        MaasShowcasePrimitives.CreatePerson(focus.transform, 0.55f, 0f, 0.5f, ink, 0.95f);

        MaasShowcasePrimitives.AddGazeTarget(focus.transform, new Vector3(0f, 0.65f, 0.2f), new Vector3(2.6f, 1.5f, 1.8f));
    }

    static void BuildConjugal(Transform root, Color accent)
    {
        var focus = MaasShowcasePrimitives.CreateFocusRoot(root, new Vector3(0f, 0f, MaasShowcasePrimitives.FocusZ));
        var pink = MaasShowcaseMaterials.Solid(accent);
        var ink = MaasShowcaseMaterials.Solid(new Color(0.18f, 0.18f, 0.22f));

        MaasShowcasePrimitives.CreatePerson(focus.transform, -0.45f, 0f, 0f, ink, 1.05f);
        MaasShowcasePrimitives.CreatePerson(focus.transform, 0.45f, 0f, 0f, pink, 1.05f);
        MaasShowcasePrimitives.CreateSphere(focus.transform, "Heart_L", pink, new Vector3(-0.2f, 1.15f, 0.15f), 0.35f);
        MaasShowcasePrimitives.CreateSphere(focus.transform, "Heart_R", pink, new Vector3(0.2f, 1.15f, 0.15f), 0.35f);
        MaasShowcasePrimitives.CreateBox(focus.transform, "Bench", MaasShowcaseMaterials.Solid(accent * 0.6f),
            new Vector3(0f, 0.12f, 0.35f), new Vector3(1.8f, 0.24f, 0.5f));

        MaasShowcasePrimitives.AddGazeTarget(focus.transform, new Vector3(0f, 0.55f, 0f), new Vector3(1.8f, 1.3f, 1.2f));
    }

    static void BuildFilhos(Transform root, Color accent)
    {
        var focus = MaasShowcasePrimitives.CreateFocusRoot(root, new Vector3(0f, 0f, MaasShowcasePrimitives.FocusZ));
        var kid = MaasShowcaseMaterials.Solid(new Color(0.98f, 0.78f, 0.35f));
        var parent = MaasShowcaseMaterials.Solid(accent);

        MaasShowcasePrimitives.CreatePerson(focus.transform, 0f, 0f, 0.2f, parent, 1.15f);
        MaasShowcasePrimitives.CreatePerson(focus.transform, -0.55f, 0f, -0.35f, kid, 0.72f);
        MaasShowcasePrimitives.CreatePerson(focus.transform, 0.55f, 0f, -0.35f, kid, 0.72f);
        MaasShowcasePrimitives.CreateSphere(focus.transform, "Ball", MaasShowcaseMaterials.Solid(new Color(0.95f, 0.35f, 0.3f)),
            new Vector3(0f, 0.18f, -0.9f), 0.35f);
        MaasShowcasePrimitives.CreateBox(focus.transform, "Slide", parent,
            new Vector3(0.9f, 0.25f, -0.2f), new Vector3(0.5f, 0.5f, 1.2f));

        MaasShowcasePrimitives.AddGazeTarget(focus.transform, new Vector3(0f, 0.45f, 0f), new Vector3(2f, 1.2f, 1.6f));
    }

    static void BuildSocial(Transform root, Color accent)
    {
        var focus = MaasShowcasePrimitives.CreateFocusRoot(root, new Vector3(0f, 0f, MaasShowcasePrimitives.FocusZ));
        var table = MaasShowcaseMaterials.Solid(new Color(0.45f, 0.28f, 0.16f));
        var ink = MaasShowcaseMaterials.Solid(new Color(0.2f, 0.22f, 0.28f));

        MaasShowcasePrimitives.CreateBox(focus.transform, "Table", table,
            new Vector3(0f, 0.42f, 0f), new Vector3(2f, 0.08f, 1f));
        MaasShowcasePrimitives.CreatePerson(focus.transform, -0.7f, 0f, 0.55f, ink, 0.9f);
        MaasShowcasePrimitives.CreatePerson(focus.transform, 0f, 0f, 0.6f, MaasShowcaseMaterials.Solid(accent), 0.9f);
        MaasShowcasePrimitives.CreatePerson(focus.transform, 0.7f, 0f, 0.55f, MaasShowcaseMaterials.Solid(new Color(0.4f, 0.85f, 0.5f)), 0.9f);
        MaasShowcasePrimitives.CreateCylinder(focus.transform, "Cup_L", MaasShowcaseMaterials.Solid(accent),
            new Vector3(-0.35f, 0.5f, 0.1f), 0.08f, 0.12f);
        MaasShowcasePrimitives.CreateCylinder(focus.transform, "Cup_R", MaasShowcaseMaterials.Solid(accent),
            new Vector3(0.35f, 0.5f, -0.05f), 0.08f, 0.12f);

        MaasShowcasePrimitives.AddGazeTarget(focus.transform, new Vector3(0f, 0.5f, 0.15f), new Vector3(2.2f, 1.1f, 1.4f));
    }

    static void BuildSaude(Transform root, Color accent)
    {
        var focus = MaasShowcasePrimitives.CreateFocusRoot(root, new Vector3(0f, 0f, MaasShowcasePrimitives.FocusZ));
        var equip = MaasShowcaseMaterials.Solid(accent);
        var mat = MaasShowcaseMaterials.Solid(new Color(0.2f, 0.22f, 0.28f));

        MaasShowcasePrimitives.CreateBox(focus.transform, "Treadmill_Base", mat,
            new Vector3(0f, 0.15f, 0f), new Vector3(1.4f, 0.3f, 2.4f));
        MaasShowcasePrimitives.CreateBox(focus.transform, "Treadmill_Belt", equip,
            new Vector3(0f, 0.32f, 0f), new Vector3(1.1f, 0.06f, 2f));
        MaasShowcasePrimitives.CreateSphere(focus.transform, "Apple", MaasShowcaseMaterials.Solid(new Color(0.9f, 0.2f, 0.22f)),
            new Vector3(0.75f, 0.75f, 0.6f), 0.28f);
        MaasShowcasePrimitives.CreateBox(focus.transform, "Heart_Pulse", MaasShowcaseMaterials.Solid(new Color(0.95f, 0.25f, 0.3f)),
            new Vector3(-0.7f, 1f, 0.2f), new Vector3(0.9f, 0.9f, 0.08f));

        MaasShowcasePrimitives.AddGazeTarget(focus.transform, new Vector3(0f, 0.45f, 0f), new Vector3(1.8f, 1.1f, 2.5f));
    }

    static void BuildServir(Transform root, Color accent)
    {
        var hasCity = ServirImportedCity.TrySpawn(root, out var cityBounds);
        ServirSceneLayout.BuildStartPad(root, accent, cityBounds, hasCity);

        var focusPos = ServirSceneLayout.ResolveFocusPosition(cityBounds, hasCity);
        var focus = MaasShowcasePrimitives.CreateFocusRoot(root, focusPos);

        if (hasCity)
        {
            ServirSceneLayout.ResolveGazeFromCity(focus.transform, cityBounds, out var gazeCenter, out var gazeSize);
            MaasShowcasePrimitives.AddGazeTarget(focus.transform, gazeCenter, gazeSize);
            return;
        }

        BuildServirProceduralFallback(focus.transform, accent);
    }

    static void BuildServirProceduralFallback(Transform focus, Color accent)
    {
        var box = MaasShowcaseMaterials.Solid(new Color(0.92f, 0.55f, 0.22f));
        var skin = MaasShowcaseMaterials.Solid(new Color(0.96f, 0.78f, 0.62f));

        MaasShowcasePrimitives.CreateBox(focus, "Donation_Box", box,
            new Vector3(0f, 0.35f, 0f), new Vector3(1.2f, 0.7f, 0.9f));
        MaasShowcasePrimitives.CreateBox(focus, "Lid", MaasShowcaseMaterials.Solid(accent),
            new Vector3(0f, 0.72f, 0f), new Vector3(1.25f, 0.08f, 0.95f));
        MaasShowcasePrimitives.CreateSphere(focus, "Hand_L", skin, new Vector3(-0.55f, 0.55f, 0.45f), 0.32f);
        MaasShowcasePrimitives.CreateSphere(focus, "Hand_R", skin, new Vector3(0.55f, 0.55f, 0.45f), 0.32f);

        MaasShowcasePrimitives.AddGazeTarget(focus, new Vector3(0f, 0.45f, 0f), new Vector3(1.5f, 1f, 1.2f));
    }

    static void BuildIntelectual(Transform root, Color accent)
    {
        var focus = MaasShowcasePrimitives.CreateFocusRoot(root, new Vector3(0f, 0f, MaasShowcasePrimitives.FocusZ));
        var blue = MaasShowcaseMaterials.Solid(accent);
        var orange = MaasShowcaseMaterials.Solid(new Color(0.92f, 0.42f, 0.32f));
        var green = MaasShowcaseMaterials.Solid(new Color(0.35f, 0.78f, 0.48f));

        MaasShowcasePrimitives.CreateBox(focus.transform, "Book_1", blue, new Vector3(-0.35f, 0.35f, 0f), new Vector3(0.45f, 0.55f, 0.12f));
        MaasShowcasePrimitives.CreateBox(focus.transform, "Book_2", orange, new Vector3(0f, 0.42f, 0.05f), new Vector3(0.45f, 0.62f, 0.12f));
        MaasShowcasePrimitives.CreateBox(focus.transform, "Book_3", green, new Vector3(0.35f, 0.48f, 0f), new Vector3(0.45f, 0.68f, 0.12f));
        MaasShowcasePrimitives.CreateBox(focus.transform, "Desk", MaasShowcaseMaterials.Solid(new Color(0.35f, 0.25f, 0.18f)),
            new Vector3(0f, 0.18f, 0.35f), new Vector3(1.8f, 0.36f, 0.9f));
        MaasShowcasePrimitives.CreateBox(focus.transform, "Lamp", MaasShowcaseMaterials.AccentGlow(accent),
            new Vector3(0.75f, 0.75f, 0.35f), new Vector3(0.25f, 0.35f, 0.25f));

        MaasShowcasePrimitives.AddGazeTarget(focus.transform, new Vector3(0f, 0.45f, 0f), new Vector3(1.6f, 1f, 1.2f));
    }

    static void BuildFinanceiro(Transform root, Color accent)
    {
        const float bodyY = 0.42f;

        var hasHouse = FinanceiroImportedHouse.TrySpawn(root, out var houseBounds);
        var focusPos = FinanceiroSceneLayout.ResolveCarFocusPosition(root, hasHouse, houseBounds);
        var focus = MaasShowcasePrimitives.CreateFocusRoot(root, focusPos);
        FinanceiroSceneLayout.BuildStartPadUnderFocus(focus.transform, accent);

        if (FinanceiroImportedCar.TrySpawn(focus.transform, out var gazeCenter, out var gazeSize))
        {
            MaasShowcasePrimitives.AddGazeTarget(focus.transform, gazeCenter, gazeSize);
            return;
        }

        if (!hasHouse)
            BuildFinanceiroProceduralCar(focus.transform, bodyY);
    }

    static void BuildFinanceiroProceduralCar(Transform focus, float bodyY)
    {
        var paint = FinanceiroShowcaseMaterials.CarPaint;
        var glass = FinanceiroShowcaseMaterials.CarGlass;
        var trim = FinanceiroShowcaseMaterials.Trim;
        var wheel = FinanceiroShowcaseMaterials.Wheel;

        MaasShowcasePrimitives.CreateBox(focus, "Car_Body", paint,
            new Vector3(0f, bodyY, 0f), new Vector3(1.85f, 0.42f, 4.2f));
        MaasShowcasePrimitives.CreateBox(focus, "Car_Cabin", glass,
            new Vector3(0f, bodyY + 0.38f, -0.15f), new Vector3(1.45f, 0.32f, 1.55f));
        MaasShowcasePrimitives.CreateBox(focus, "Car_Spoiler", trim,
            new Vector3(0f, bodyY + 0.28f, -2.05f), new Vector3(1.9f, 0.08f, 0.18f));

        var trackX = 0.92f;
        foreach (var z in new[] { 1.35f, -1.35f })
        {
            MaasShowcasePrimitives.CreateCylinder(focus, $"Wheel_L_{z}", wheel,
                new Vector3(-trackX, 0.22f, z), 0.36f, 0.28f, 90f);
            MaasShowcasePrimitives.CreateCylinder(focus, $"Wheel_R_{z}", wheel,
                new Vector3(trackX, 0.22f, z), 0.36f, 0.28f, 90f);
        }

        MaasShowcasePrimitives.CreateSphere(focus, "Coin_Stack", MaasShowcaseMaterials.Solid(new Color(0.98f, 0.82f, 0.28f), 0.9f, 0.6f),
            new Vector3(1.35f, 0.35f, 1.2f), 0.4f);

        MaasShowcasePrimitives.AddGazeTarget(focus, new Vector3(0f, bodyY, 0f), new Vector3(2f, 0.9f, 4.4f));
    }

    static void BuildProfissional(Transform root, Color accent)
    {
        var focus = MaasShowcasePrimitives.CreateFocusRoot(root, new Vector3(0f, 0f, MaasShowcasePrimitives.FocusZ));
        var building = MaasShowcaseMaterials.Solid(accent * 0.75f, 0.25f, 0.05f);
        var glass = MaasShowcaseMaterials.Solid(new Color(0.75f, 0.88f, 0.98f, 0.9f));
        var car = FinanceiroShowcaseMaterials.CarPaint;

        MaasShowcasePrimitives.CreateBox(focus.transform, "Office_Tower", building,
            new Vector3(1.1f, 0.9f, -0.3f), new Vector3(1.2f, 1.8f, 1.1f));
        for (var row = 0; row < 4; row++)
        for (var col = 0; col < 2; col++)
            MaasShowcasePrimitives.CreateBox(focus.transform, $"Win_{row}_{col}", glass,
                new Vector3(0.75f + col * 0.35f, 0.45f + row * 0.35f, -0.75f), new Vector3(0.22f, 0.18f, 0.06f));

        MaasShowcasePrimitives.CreateBox(focus.transform, "Car_Body", car,
            new Vector3(-0.5f, 0.38f, 0.6f), new Vector3(1.5f, 0.38f, 3.2f));
        MaasShowcasePrimitives.CreateBox(focus.transform, "Briefcase", MaasShowcaseMaterials.Solid(new Color(0.42f, 0.28f, 0.14f)),
            new Vector3(-1.1f, 0.22f, 0.8f), new Vector3(0.55f, 0.35f, 0.2f));

        MaasShowcasePrimitives.AddGazeTarget(focus.transform, new Vector3(0.2f, 0.55f, 0.2f), new Vector3(3f, 1.4f, 3.5f));
    }

    static void BuildEmocional(Transform root, Color accent)
    {
        var focus = MaasShowcasePrimitives.CreateFocusRoot(root, new Vector3(0f, 0f, MaasShowcasePrimitives.FocusZ));
        var heart = MaasShowcaseMaterials.Solid(new Color(0.95f, 0.35f, 0.38f));
        var brain = MaasShowcaseMaterials.Solid(accent);

        MaasShowcasePrimitives.CreateSphere(focus.transform, "Heart", heart, new Vector3(-0.55f, 0.65f, 0f), 0.65f);
        MaasShowcasePrimitives.CreateBox(focus.transform, "Brain", brain,
            new Vector3(0.55f, 0.65f, 0f), new Vector3(1f, 0.75f, 0.85f));
        for (var i = 0; i < 3; i++)
            MaasShowcasePrimitives.CreateBox(focus.transform, $"Brain_Line_{i}", MaasShowcaseMaterials.Solid(Color.white, 0.2f, 0f),
                new Vector3(0.55f, 0.48f + i * 0.18f, 0.42f), new Vector3(0.65f, 0.06f, 0.04f));

        MaasShowcasePrimitives.AddGazeTarget(focus.transform, new Vector3(0f, 0.65f, 0f), new Vector3(2f, 1f, 1.2f));
    }
}
