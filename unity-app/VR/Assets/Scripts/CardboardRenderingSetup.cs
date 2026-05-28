using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Ajustes da Main Camera para o plugin Cardboard + URP (estéreo metade/metade no iPhone).
/// Post-processing e HDR na câmara costumam dar ecrã vazio em VR mobile.
/// </summary>
public static class CardboardRenderingSetup
{
    /// <summary>stereoTargetEye só é suportado no Built-in RP; em URP gera aviso e é ignorado.</summary>
    public static bool UsesBuiltinRenderPipeline =>
        GraphicsSettings.defaultRenderPipeline == null && GraphicsSettings.currentRenderPipeline == null;

    public static void ApplyForCardboard(Camera camera)
    {
        if (camera == null)
            return;

        if (UsesBuiltinRenderPipeline)
            camera.stereoTargetEye = StereoTargetEyeMask.Both;

        camera.allowHDR = false;
        camera.nearClipPlane = Mathf.Min(camera.nearClipPlane, 0.05f);

        var urp = camera.GetComponent<UniversalAdditionalCameraData>();
        if (urp == null)
            urp = camera.gameObject.AddComponent<UniversalAdditionalCameraData>();

        urp.allowXRRendering = true;
        urp.renderPostProcessing = false;

        foreach (var volume in Object.FindObjectsByType<Volume>(FindObjectsInactive.Include))
        {
            if (volume.isGlobal)
                volume.enabled = false;
        }
    }
}
