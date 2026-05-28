using UnityEngine;

/// <summary>
/// Sala showcase colorida para validar Cardboard em primeira pessoa (spawn em Start_Area).
/// </summary>
public static class PremiumShowcaseBuilder
{
    const float RoomSize = 6f;
    const float FloorY = 0f;
    const float FloorThickness = 0.04f;
    const float WallHeight = 3.2f;
    const float WallThickness = 0.08f;
    const float Half = RoomSize * 0.5f;
    const float StartZ = -1.35f;
    const float PedestalZ = 1.35f;
    static readonly float[] PedestalX = { -1.35f, 0f, 1.35f };

    public const int MinVisibleMeshCount = 18;

    public static int CountMeshRenderersUnder(Transform root) =>
        TrainingRoomProceduralBuilder.CountMeshRenderersUnder(root);

    public static Bounds ComputeWorldBounds(Transform root) =>
        TrainingRoomProceduralBuilder.ComputeWorldBounds(root);

    public static void RebuildUnder(Transform environmentRoot)
    {
        if (environmentRoot == null)
            return;

        ClearChildren(environmentRoot);
        PremiumShowcaseLighting.ApplyAmbient();

        BuildSkyDome(environmentRoot);
        BuildRoomShell(environmentRoot);
        BuildCeilingLights(environmentRoot);
        BuildStartArea(environmentRoot);
        BuildPedestalsAndInteractables(environmentRoot);
        BuildDecor(environmentRoot);
    }

    static void BuildSkyDome(Transform root)
    {
        var dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        dome.name = "Sky_Dome";
        dome.transform.SetParent(root, false);
        dome.transform.localPosition = new Vector3(0f, 2.5f, 0.5f);
        dome.transform.localScale = Vector3.one * 14f;
        ApplyMat(dome, PremiumShowcaseMaterials.SkyDome);
        DestroyCollider(dome);
    }

    static void BuildRoomShell(Transform root)
    {
        var halfT = FloorThickness * 0.5f;
        CreateBox(root, "Room_Floor", PremiumShowcaseMaterials.Floor,
            new Vector3(0f, FloorY - halfT, 0f), new Vector3(RoomSize, FloorThickness, RoomSize));

        CreateBox(root, "Room_Wall_Back", PremiumShowcaseMaterials.WallNorth,
            new Vector3(0f, WallHeight * 0.5f, -Half),
            new Vector3(RoomSize + WallThickness, WallHeight, WallThickness));

        CreateBox(root, "Room_Wall_Front", PremiumShowcaseMaterials.WallSide,
            new Vector3(0f, WallHeight * 0.5f, Half),
            new Vector3(RoomSize + WallThickness, WallHeight, WallThickness));

        CreateBox(root, "Room_Wall_Left", PremiumShowcaseMaterials.WallSide,
            new Vector3(-Half, WallHeight * 0.5f, 0f),
            new Vector3(WallThickness, WallHeight, RoomSize));

        CreateBox(root, "Room_Wall_Right", PremiumShowcaseMaterials.WallNorth,
            new Vector3(Half, WallHeight * 0.5f, 0f),
            new Vector3(WallThickness, WallHeight, RoomSize));

        CreateBox(root, "Room_Ceiling", PremiumShowcaseMaterials.Ceiling,
            new Vector3(0f, WallHeight, 0f),
            new Vector3(RoomSize, 0.06f, RoomSize));
    }

    static void BuildCeilingLights(Transform root)
    {
        var stripY = WallHeight - 0.08f;
        for (var i = 0; i < 3; i++)
        {
            var x = PedestalX[i];
            CreateBox(root, $"Ceiling_Light_{i + 1}", PremiumShowcaseMaterials.EmissiveStrip,
                new Vector3(x, stripY, PedestalZ), new Vector3(0.9f, 0.04f, 0.12f));
        }

        CreateBox(root, "Ceiling_Light_Center", PremiumShowcaseMaterials.EmissiveStrip,
            new Vector3(0f, stripY, StartZ + 0.4f), new Vector3(1.4f, 0.04f, 0.12f));
    }

    static void BuildStartArea(Transform root)
    {
        CreateBox(root, TrainingRoomSpawn.StartAreaName, PremiumShowcaseMaterials.StartPad,
            new Vector3(0f, FloorY + 0.006f, StartZ), new Vector3(1.35f, 0.012f, 1.35f));

        CreateBox(root, "Panel_Welcome", PremiumShowcaseMaterials.AccentDecor,
            new Vector3(0f, 1.35f, -Half + 0.06f), new Vector3(2.4f, 1.2f, 0.06f));
    }

    static void BuildPedestalsAndInteractables(Transform root)
    {
        const float pedR = 0.22f;
        const float pedH = 0.55f;
        const float propScale = 0.18f;
        var names = new[] { "Interactable_Cube", "Interactable_Sphere", "Interactable_Cylinder" };
        var mats = new[] { PremiumShowcaseMaterials.Cube, PremiumShowcaseMaterials.Sphere, PremiumShowcaseMaterials.Cylinder };

        for (var i = 0; i < 3; i++)
        {
            var px = PedestalX[i];
            CreateCylinder(root, $"Pedestal_{i + 1:00}", PremiumShowcaseMaterials.Pedestal,
                new Vector3(px, pedH * 0.5f, PedestalZ), pedR, pedH);

            var top = pedH + propScale * 0.55f;
            if (i == 1)
                CreateSphere(root, names[i], mats[i], new Vector3(px, top, PedestalZ), propScale * 0.55f);
            else if (i == 2)
                CreateCylinder(root, names[i], mats[i], new Vector3(px, top, PedestalZ), propScale * 0.5f, propScale * 1.15f);
            else
                CreateBox(root, names[i], mats[i], new Vector3(px, top, PedestalZ), Vector3.one * propScale);
        }
    }

    static void BuildDecor(Transform root)
    {
        var pillarMat = PremiumShowcaseMaterials.Pedestal;
        CreateCylinder(root, "Pillar_L", pillarMat, new Vector3(-Half + 0.25f, 1.1f, -0.5f), 0.14f, 2.2f);
        CreateCylinder(root, "Pillar_R", pillarMat, new Vector3(Half - 0.25f, 1.1f, -0.5f), 0.14f, 2.2f);

        CreateBox(root, "Accent_Block_L", PremiumShowcaseMaterials.AccentDecor,
            new Vector3(-1.8f, 0.35f, 0.2f), new Vector3(0.35f, 0.35f, 0.35f));
        CreateBox(root, "Accent_Block_R", PremiumShowcaseMaterials.AccentDecor,
            new Vector3(1.8f, 0.35f, 0.2f), new Vector3(0.35f, 0.35f, 0.35f));

        CreateTorusRing(root, "Arch_Back", new Vector3(0f, 2.05f, -Half + 0.35f), 1.1f, PremiumShowcaseMaterials.EmissiveStrip);
    }

    static void CreateTorusRing(Transform parent, string objectName, Vector3 pos, float radius, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = objectName;
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(radius * 2f, 0.05f, radius * 2f);
        ApplyMat(go, mat);
        DestroyCollider(go);
    }

    static void DestroyCollider(GameObject go)
    {
        var col = go.GetComponent<Collider>();
        if (col == null)
            return;

        if (Application.isPlaying)
            Object.Destroy(col);
        else
            Object.DestroyImmediate(col);
    }

    static void ClearChildren(Transform parent)
    {
        for (var i = parent.childCount - 1; i >= 0; i--)
        {
            var child = parent.GetChild(i);
            if (Application.isPlaying)
                Object.Destroy(child.gameObject);
            else
                Object.DestroyImmediate(child.gameObject);
        }
    }

    static GameObject CreateBox(Transform parent, string objectName, Material mat, Vector3 pos, Vector3 size)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = objectName;
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.localScale = size;
        ApplyMat(go, mat);
        return go;
    }

    static GameObject CreateCylinder(Transform parent, string objectName, Material mat, Vector3 pos, float radius, float height)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = objectName;
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(radius * 2f, height * 0.5f, radius * 2f);
        ApplyMat(go, mat);
        return go;
    }

    static GameObject CreateSphere(Transform parent, string objectName, Material mat, Vector3 pos, float radius)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = objectName;
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * (radius * 2f);
        ApplyMat(go, mat);
        return go;
    }

    static void ApplyMat(GameObject go, Material mat)
    {
        var r = go.GetComponent<Renderer>();
        if (r != null && mat != null)
            r.sharedMaterial = mat;
    }
}
