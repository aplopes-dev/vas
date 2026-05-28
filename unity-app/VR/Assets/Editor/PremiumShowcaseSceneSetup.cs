#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Reconstrói MainScene com showcase premium colorido para testar Cardboard em primeira pessoa.
/// </summary>
public static class PremiumShowcaseSceneSetup
{
    const string MainScenePath = "Assets/Scenes/MainScene.unity";

    [MenuItem("Tools/VR/Build Premium Showcase Scene")]
    public static void BuildPremiumShowcaseScene()
    {
        if (!System.IO.File.Exists(System.IO.Path.Combine(Application.dataPath, "Scenes/MainScene.unity")))
        {
            Debug.LogWarning("[PremiumShowcase] MainScene não existe. Execute Setup Mobile VR Scene primeiro.");
            return;
        }

        EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
        TrainingRoomSceneFix.RebuildPremiumShowcase();
        VRCameraSceneRestore.RestoreMainCamera(alignSpawn: true);
        SetupVRSceneEditor.AlignPlayerToTrainingRoom();
        VrSessionExitEditor.EnsureVrSessionExit();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[PremiumShowcase] Cena premium criada. Play na MainScene ou build iOS para testar Cardboard.");
    }
}
#endif
