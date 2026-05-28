using UnityEngine;

/// <summary>
/// Sala de treino em primitivas (metros), equivalente ao layout do Blender.
/// Usado quando o FBX não está importado ou o prefab está partido.
/// </summary>
public static class TrainingRoomProceduralBuilder
{
    const float FloorSize = 4f;
    const float FloorThickness = 0.03f;
    const float WallHeight = 2.8f;
    const float WallThickness = 0.06f;
    const float Half = FloorSize * 0.5f;
    const float StartAreaZ = -1.15f;
    const float PedestalZ = 1.15f;
    static readonly float[] PedestalX = { -1.05f, 0f, 1.05f };

    public static int CountMeshRenderersUnder(Transform root)
    {
        if (root == null)
            return 0;

        var count = 0;
        foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
        {
            if (r.enabled && r.gameObject.activeInHierarchy)
                count++;
        }

        return count;
    }

    public static Bounds ComputeWorldBounds(Transform root)
    {
        var bounds = new Bounds(root.position, Vector3.zero);
        var any = false;
        foreach (var r in root.GetComponentsInChildren<Renderer>(true))
        {
            if (!r.enabled)
                continue;

            if (!any)
            {
                bounds = r.bounds;
                any = true;
            }
            else
                bounds.Encapsulate(r.bounds);
        }

        return bounds;
    }

    /// <summary>Reconstrói filhos de <paramref name="environmentRoot"/> (mantém o nome Environment).</summary>
    public static void RebuildUnder(Transform environmentRoot)
    {
        if (environmentRoot == null)
            return;

        ClearChildren(environmentRoot);

        var floorMat = CreateLitMaterial("TR_Floor", new Color(0.35f, 0.36f, 0.38f));
        var wallMat = CreateLitMaterial("TR_Wall", new Color(0.82f, 0.84f, 0.88f));
        var panelMat = CreateLitMaterial("TR_Panel", new Color(0.2f, 0.45f, 0.65f));
        var pedMat = CreateLitMaterial("TR_Pedestal", new Color(0.5f, 0.48f, 0.45f));
        var startMat = CreateLitMaterial("TR_Start", new Color(0.25f, 0.55f, 0.35f));
        var cubeMat = CreateLitMaterial("TR_Cube", new Color(0.85f, 0.35f, 0.25f));
        var sphereMat = CreateLitMaterial("TR_Sphere", new Color(0.3f, 0.65f, 0.4f));
        var cylMat = CreateLitMaterial("TR_Cylinder", new Color(0.45f, 0.4f, 0.75f));

        CreateBox(environmentRoot, "Room_Floor", floorMat,
            new Vector3(0f, -FloorThickness * 0.5f, 0f),
            new Vector3(FloorSize, FloorThickness, FloorSize));

        CreateBox(environmentRoot, "Room_Wall_Back", wallMat,
            new Vector3(0f, WallHeight * 0.5f, -Half - WallThickness * 0.5f),
            new Vector3(FloorSize + WallThickness * 2f, WallHeight, WallThickness));

        CreateBox(environmentRoot, "Room_Wall_Left", wallMat,
            new Vector3(-Half - WallThickness * 0.5f, WallHeight * 0.5f, 0f),
            new Vector3(WallThickness, WallHeight, FloorSize));

        CreateBox(environmentRoot, "Room_Wall_Right", wallMat,
            new Vector3(Half + WallThickness * 0.5f, WallHeight * 0.5f, 0f),
            new Vector3(WallThickness, WallHeight, FloorSize));

        CreateBox(environmentRoot, "Panel_Instructions", panelMat,
            new Vector3(0f, 1.1f * 0.5f, -Half + 0.08f),
            new Vector3(1.8f, 1.1f, 0.04f));

        CreateBox(environmentRoot, "Start_Area", startMat,
            new Vector3(0f, 0.002f, StartAreaZ),
            new Vector3(1f, 0.004f, 1f));

        var interactableMats = new[] { cubeMat, sphereMat, cylMat };
        var interactableNames = new[] { "Interactable_Cube", "Interactable_Sphere", "Interactable_Cylinder" };
        const float pedRadius = 0.12f;
        const float pedHeight = 0.5f;
        const float propScale = 0.14f;

        for (var i = 0; i < 3; i++)
        {
            var px = PedestalX[i];
            CreateCylinder(environmentRoot, $"Pedestal_{i + 1:00}", pedMat,
                new Vector3(px, pedHeight * 0.5f, PedestalZ), pedRadius, pedHeight);

            var topY = pedHeight + propScale * 0.5f;
            if (i == 1)
            {
                CreateSphere(environmentRoot, interactableNames[i], interactableMats[i],
                    new Vector3(px, pedHeight + propScale * 0.55f, PedestalZ), propScale * 0.55f);
            }
            else if (i == 2)
            {
                CreateCylinder(environmentRoot, interactableNames[i], interactableMats[i],
                    new Vector3(px, pedHeight + propScale * 0.55f, PedestalZ), propScale * 0.45f, propScale * 1.1f);
            }
            else
            {
                CreateBox(environmentRoot, interactableNames[i], interactableMats[i],
                    new Vector3(px, topY, PedestalZ),
                    Vector3.one * propScale);
            }
        }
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

    static Material CreateLitMaterial(string name, Color color)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");

        var mat = new Material(shader) { name = name, color = color };
        return mat;
    }

    static GameObject CreateBox(Transform parent, string objectName, Material mat, Vector3 pos, Vector3 size)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = objectName;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = size;
        ApplyMaterial(go, mat);
        return go;
    }

    static GameObject CreateCylinder(Transform parent, string objectName, Material mat, Vector3 pos, float radius, float height)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = objectName;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = new Vector3(radius * 2f, height * 0.5f, radius * 2f);
        ApplyMaterial(go, mat);
        return go;
    }

    static GameObject CreateSphere(Transform parent, string objectName, Material mat, Vector3 pos, float radius)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = objectName;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one * (radius * 2f);
        ApplyMaterial(go, mat);
        return go;
    }

    static void ApplyMaterial(GameObject go, Material mat)
    {
        var r = go.GetComponent<Renderer>();
        if (r != null)
            r.sharedMaterial = mat;
    }
}
