using UnityEngine;

/// <summary>
/// Botão 3D no mundo (gaze) para sair da VR — ícone de saída + texto «SAIR».
/// </summary>
[DisallowMultipleComponent]
public class VrExitWorldButton : MonoBehaviour
{
    public const string ObjectName = "VrExit_WorldButton";
    public const string LabelObjectName = "Label";

    [SerializeField]
    VrSessionExit sessionExit;

    [SerializeField]
    float focusDuration = 0.55f;

    [SerializeField]
    Color idleColor = new(0.1f, 0.12f, 0.18f, 0.94f);

    [SerializeField]
    Color focusColor = new(0.35f, 0.88f, 1f, 1f);

    [SerializeField]
    Color iconColor = new(0.92f, 0.97f, 1f, 1f);

    Collider _collider;
    Renderer _panelRenderer;
    GazePointer _gaze;
    float _elapsed;
    Material _matInstance;

    public static VrExitWorldButton Ensure(VrSessionExit exit, GazePointer gaze)
    {
        if (exit == null || gaze == null)
            return null;

        var existing = GameObject.Find(ObjectName);
        if (existing != null)
        {
            var btn = existing.GetComponent<VrExitWorldButton>();
            var hasExitIcon = existing.transform.Find("Panel/ExitIcon") != null;
            if (btn != null && hasExitIcon)
            {
                btn.sessionExit = exit;
                btn._gaze = gaze;
                btn._collider = existing.GetComponent<Collider>();
                btn._panelRenderer = existing.transform.Find("Panel")?.GetComponent<Renderer>();
                btn.ApplyLabelText();
                return btn;
            }

            if (Application.isPlaying)
                Object.Destroy(existing);
            else
                Object.DestroyImmediate(existing);
        }

        var (spawnPos, spawnRot) = TrainingRoomSpawn.ResolveSpawnPose();
        var right = spawnRot * Vector3.right;
        var forward = spawnRot * Vector3.forward;
        var pos = spawnPos + forward * 1.25f + right * 0.65f + Vector3.up * 1.42f;

        var root = new GameObject(ObjectName);
        root.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(forward, Vector3.up));

        var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        panel.name = "Panel";
        panel.transform.SetParent(root.transform, false);
        panel.transform.localPosition = Vector3.zero;
        panel.transform.localScale = new Vector3(0.52f, 0.2f, 0.02f);
        Object.Destroy(panel.GetComponent<Collider>());

        var iconCol = new Color(0.92f, 0.97f, 1f, 1f);
        BuildExitIcon(panel.transform, iconCol);

        var labelAnchor = new GameObject("LabelAnchor");
        labelAnchor.transform.SetParent(root.transform, false);
        labelAnchor.transform.localPosition = new Vector3(0f, -0.14f, -0.02f);
        labelAnchor.transform.localScale = Vector3.one * 0.32f;
        var labelGo = new GameObject(LabelObjectName);
        labelGo.transform.SetParent(labelAnchor.transform, false);
        var text = labelGo.AddComponent<TextMesh>();
        text.text = "SAIR";
        text.fontSize = 52;
        text.characterSize = 0.11f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = iconCol;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        var btnComp = root.AddComponent<VrExitWorldButton>();
        btnComp.sessionExit = exit;
        btnComp._gaze = gaze;
        btnComp._collider = root.AddComponent<BoxCollider>();
        ((BoxCollider)btnComp._collider).size = new Vector3(0.52f, 0.28f, 0.06f);
        ((BoxCollider)btnComp._collider).center = new Vector3(0f, -0.02f, 0f);
        btnComp._panelRenderer = panel.GetComponent<Renderer>();
        btnComp._matInstance = PremiumShowcaseMaterials.CreateSolidMaterial("VrExitBtn", btnComp.idleColor, 0.7f, 0.05f);
        btnComp._panelRenderer.sharedMaterial = btnComp._matInstance;

        if (root.GetComponent<WorldCanvasFaceCamera>() == null)
            root.AddComponent<WorldCanvasFaceCamera>();

        return btnComp;
    }

    static void BuildExitIcon(Transform parent, Color color)
    {
        var iconRoot = new GameObject("ExitIcon");
        iconRoot.transform.SetParent(parent, false);
        iconRoot.transform.localPosition = new Vector3(0f, 0.02f, -0.55f);
        iconRoot.transform.localScale = Vector3.one * 0.85f;

        var mat = PremiumShowcaseMaterials.CreateSolidMaterial("VrExitIcon", color, 0.55f, 0.08f);

        var jamb = GameObject.CreatePrimitive(PrimitiveType.Cube);
        jamb.name = "DoorJamb";
        jamb.transform.SetParent(iconRoot.transform, false);
        jamb.transform.localPosition = new Vector3(-0.08f, 0f, 0f);
        jamb.transform.localScale = new Vector3(0.06f, 0.22f, 0.04f);
        Object.Destroy(jamb.GetComponent<Collider>());
        jamb.GetComponent<Renderer>().sharedMaterial = mat;

        var shaft = GameObject.CreatePrimitive(PrimitiveType.Cube);
        shaft.name = "ArrowShaft";
        shaft.transform.SetParent(iconRoot.transform, false);
        shaft.transform.localPosition = new Vector3(0.1f, 0f, 0f);
        shaft.transform.localScale = new Vector3(0.2f, 0.05f, 0.04f);
        Object.Destroy(shaft.GetComponent<Collider>());
        shaft.GetComponent<Renderer>().sharedMaterial = mat;

        var head = GameObject.CreatePrimitive(PrimitiveType.Cube);
        head.name = "ArrowHead";
        head.transform.SetParent(iconRoot.transform, false);
        head.transform.localPosition = new Vector3(0.22f, 0f, 0f);
        head.transform.localScale = new Vector3(0.08f, 0.12f, 0.04f);
        Object.Destroy(head.GetComponent<Collider>());
        head.GetComponent<Renderer>().sharedMaterial = mat;
    }

    void ApplyLabelText()
    {
        var label = transform.Find("LabelAnchor/" + LabelObjectName);
        if (label == null)
            label = transform.Find("LabelAnchor/Label");
        if (label == null)
            return;

        var text = label.GetComponent<TextMesh>();
        if (text != null)
            text.text = "SAIR";
    }

    void LateUpdate()
    {
        if (_gaze == null)
            _gaze = Camera.main != null ? Camera.main.GetComponent<GazePointer>() : null;

        if (_gaze == null || _collider == null || sessionExit == null)
            return;

        var aiming = _gaze.HasHit && _gaze.HoveredCollider == _collider;
        if (aiming)
        {
            _elapsed += Time.unscaledDeltaTime;
            if (_matInstance != null)
                _matInstance.color = Color.Lerp(idleColor, focusColor, Mathf.Clamp01(_elapsed / focusDuration));

            if (_elapsed >= focusDuration)
            {
                _elapsed = 0f;
                sessionExit.ExitToMenu();
            }
        }
        else
        {
            _elapsed = 0f;
            if (_matInstance != null)
                _matInstance.color = idleColor;
        }
    }
}
