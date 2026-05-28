using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HUD world-space: instruções + etiqueta visual do botão sair (interação no <see cref="VrExitWorldButton"/> 3D).
/// </summary>
public static class VrHudBuilder
{
    public const string CanvasObjectName = "WorldCanvas_Feedback";
    public const string ExitLabelName = "ExitLabel_Hint";

    public static void EnsureMinimalExitLabel(Transform canvasRoot)
    {
        if (canvasRoot == null)
            return;

        EnsureCanvasFacesCamera(canvasRoot);

        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var hint = "SAIR: olhe o botão à direita ou fale «SAIR»";
        var existing = canvasRoot.Find(ExitLabelName);
        if (existing != null)
        {
            var existingLabel = existing.GetComponent<Text>();
            if (existingLabel != null)
                existingLabel.text = hint;
            RemoveLegacyExitUi(canvasRoot);
            return;
        }

        var labelGo = new GameObject(ExitLabelName);
        labelGo.transform.SetParent(canvasRoot, false);
        var rt = labelGo.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.52f, 0.7f);
        rt.anchorMax = new Vector2(0.98f, 0.9f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        var label = labelGo.AddComponent<Text>();
        label.font = font;
        label.fontSize = 20;
        label.alignment = TextAnchor.MiddleRight;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.color = new Color(0.75f, 0.85f, 0.95f, 0.8f);
        label.text = hint;
        label.raycastTarget = false;

        RemoveLegacyExitUi(canvasRoot);
    }

    public static void EnsureCanvasFacesCamera(Transform canvasRoot)
    {
        if (canvasRoot == null)
            return;

        var face = canvasRoot.GetComponent<WorldCanvasFaceCamera>();
        if (face == null)
            face = canvasRoot.gameObject.AddComponent<WorldCanvasFaceCamera>();

        face.FaceMainCamera();
    }

    public static void PlaceCanvasInFrontOfSpawn(Transform canvas)
    {
        if (canvas == null)
            return;

        var (spawnPos, spawnRot) = TrainingRoomSpawn.ResolveSpawnPose();
        var forward = spawnRot * Vector3.forward;
        canvas.position = spawnPos + forward * 2.15f + Vector3.up * 0.18f;
        EnsureCanvasFacesCamera(canvas);
    }

    static void RemoveLegacyExitUi(Transform canvasRoot)
    {
        DestroyChild(canvasRoot, "ExitLabel");
        DestroyChild(canvasRoot, "ExitButton_Cenarios");
        var legacy = canvasRoot.Find("Interactable_Exit_Sair");
        if (legacy != null)
            DestroyObject(legacy.gameObject);
    }

    static void DestroyChild(Transform parent, string childName)
    {
        var child = parent.Find(childName);
        if (child != null)
            DestroyObject(child.gameObject);
    }

    static void DestroyObject(GameObject go)
    {
        if (Application.isPlaying)
            Object.Destroy(go);
        else
            Object.DestroyImmediate(go);
    }
}
