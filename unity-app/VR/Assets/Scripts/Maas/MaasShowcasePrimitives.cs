using UnityEngine;

/// <summary>
/// Sala VR comum e primitivas para os showcases MAAS.
/// </summary>
public static class MaasShowcasePrimitives
{
    public const float RoomSize = 10f;
    public const float WallHeight = 3.6f;
    public const float FloorY = 0f;
    public const float FocusZ = 2.1f;
    public const float StartZ = -1.4f;
    public const string FocusRootName = "MaasFocus";
    public const string InteractableFocusName = "Interactable_MaasFocus";

    public const int MinVisibleMeshCount = 12;

    public static int CountMeshRenderersUnder(Transform root) =>
        TrainingRoomProceduralBuilder.CountMeshRenderersUnder(root);

    public static void ClearChildren(Transform parent)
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

    public static void BuildShell(Transform root, Color accent)
    {
        var half = RoomSize * 0.5f;
        var centerZ = FocusZ * 0.35f;
        var floor = MaasShowcaseMaterials.Floor(accent);
        var wall = MaasShowcaseMaterials.Wall(accent);
        var ceiling = MaasShowcaseMaterials.Ceiling(accent);

        CreateBox(root, "Room_Floor", floor,
            new Vector3(0f, FloorY - 0.02f, centerZ), new Vector3(RoomSize, 0.04f, RoomSize));
        CreateBox(root, "Room_Wall_Back", wall,
            new Vector3(0f, WallHeight * 0.5f, -half + centerZ), new Vector3(RoomSize, WallHeight, 0.1f));
        CreateBox(root, "Room_Wall_Front", wall,
            new Vector3(0f, WallHeight * 0.5f, half + centerZ), new Vector3(RoomSize, WallHeight, 0.1f));
        CreateBox(root, "Room_Wall_Left", wall,
            new Vector3(-half, WallHeight * 0.5f, centerZ), new Vector3(0.1f, WallHeight, RoomSize));
        CreateBox(root, "Room_Wall_Right", wall,
            new Vector3(half, WallHeight * 0.5f, centerZ), new Vector3(0.1f, WallHeight, RoomSize));
        CreateBox(root, "Room_Ceiling", ceiling,
            new Vector3(0f, WallHeight, centerZ), new Vector3(RoomSize, 0.06f, RoomSize));

        var stripY = WallHeight - 0.1f;
        var glow = MaasShowcaseMaterials.AccentGlow(accent);
        CreateBox(root, "Light_Strip_L", glow, new Vector3(-2.2f, stripY, FocusZ), new Vector3(1.4f, 0.05f, 0.1f));
        CreateBox(root, "Light_Strip_R", glow, new Vector3(2.2f, stripY, FocusZ), new Vector3(1.4f, 0.05f, 0.1f));
    }

    public static void BuildSky(Transform root)
    {
        var dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        dome.name = "Sky_Dome";
        dome.transform.SetParent(root, false);
        dome.transform.localPosition = new Vector3(0f, 2.8f, FocusZ * 0.5f);
        dome.transform.localScale = Vector3.one * 16f;
        ApplyMat(dome, FinanceiroShowcaseMaterials.SkyDome);
        DestroyCollider(dome);
    }

    public static void BuildStartPad(Transform root, Color accent, float startZ = StartZ) =>
        BuildStartPad(root, accent, new Vector3(0f, FloorY + 0.006f, startZ));

    public static void BuildStartPad(Transform root, Color accent, Vector3 localPosition)
    {
        CreateBox(root, TrainingRoomSpawn.StartAreaName, MaasShowcaseMaterials.StartPad(accent),
            localPosition, new Vector3(1.5f, 0.012f, 1.5f));
    }

    public static void BuildTitlePanel(Transform root, Color accent, string areaTitle)
    {
        CreateBox(root, "Panel_Title", MaasShowcaseMaterials.AccentGlow(accent),
            new Vector3(0f, 1.55f, -RoomSize * 0.5f + FocusZ * 0.35f + 0.55f), new Vector3(3.4f, 0.65f, 0.08f));
    }

    public static GameObject CreateFocusRoot(Transform parent, Vector3 worldPosition)
    {
        var focus = new GameObject(FocusRootName);
        focus.transform.SetParent(parent, false);
        focus.transform.position = worldPosition;
        return focus;
    }

    public static void AddGazeTarget(Transform focusRoot, Vector3 localCenter, Vector3 boxSize)
    {
        var interactable = new GameObject(InteractableFocusName);
        interactable.transform.SetParent(focusRoot, false);
        interactable.transform.localPosition = localCenter;
        var box = interactable.AddComponent<BoxCollider>();
        box.size = boxSize;
        box.center = Vector3.zero;
        interactable.AddComponent<GazeInteractable>().InteractionEnabled = true;
    }

    public static GameObject CreateBox(Transform parent, string objectName, Material mat, Vector3 localPos, Vector3 size)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = objectName;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = size;
        ApplyMat(go, mat);
        return go;
    }

    public static GameObject CreateSphere(Transform parent, string objectName, Material mat, Vector3 localPos, float diameter)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = objectName;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = Vector3.one * diameter;
        ApplyMat(go, mat);
        return go;
    }

    public static GameObject CreateCylinder(Transform parent, string objectName, Material mat,
        Vector3 localPos, float radius, float height, float rotZ = 0f)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = objectName;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.Euler(0f, 0f, rotZ);
        go.transform.localScale = new Vector3(radius * 2f, height * 0.5f, radius * 2f);
        ApplyMat(go, mat);
        return go;
    }

    public static void CreatePerson(Transform parent, float x, float y, float z, Material mat, float scale = 1f)
    {
        var headR = 0.18f * scale;
        var bodyH = 0.44f * scale;
        var bodyW = 0.32f * scale;
        CreateSphere(parent, "Head", mat, new Vector3(x, y + bodyH + headR * 1.7f, z), headR * 2f);
        CreateBox(parent, "Body", mat, new Vector3(x, y + bodyH * 0.5f, z), new Vector3(bodyW, bodyH, bodyW * 0.55f));
    }

    public static void ApplyMat(GameObject go, Material mat)
    {
        var r = go.GetComponent<Renderer>();
        if (r != null && mat != null)
            r.sharedMaterial = mat;
    }

    public static void DestroyCollider(GameObject go)
    {
        var col = go.GetComponent<Collider>();
        if (col == null)
            return;

        if (Application.isPlaying)
            Object.Destroy(col);
        else
            Object.DestroyImmediate(col);
    }
}
