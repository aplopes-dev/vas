#if UNITY_EDITOR
using System.Threading;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Avisa se o SynchronizationContext do Editor foi substituído (quebra compilação no Unity 6).
/// </summary>
[UnityEditor.InitializeOnLoad]
static class EditorCompilationGuard
{
    static EditorCompilationGuard()
    {
        EditorApplication.delayCall += CheckSynchronizationContext;
    }

    static void CheckSynchronizationContext()
    {
        var ctx = SynchronizationContext.Current;
        if (ctx == null)
            return;

        var typeName = ctx.GetType().Name;
        if (typeName.Contains("UnitySynchronizationContext"))
            return;

        Debug.LogWarning(
            $"[VR] SynchronizationContext inesperado: {typeName}. " +
            "Se a compilação falhar com InvalidCastException, reinicie o Unity Editor.");
    }

    public static bool IsEditorBusyForBake()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorUtility.DisplayDialog(
                "VR",
                "Aguarde o Unity terminar de compilar/atualizar e tente novamente.",
                "OK");
            return true;
        }

        if (ServirCityGlbDirectBake.IsBaking)
        {
            EditorUtility.DisplayDialog("VR", "Já existe um bake da cidade NYC em curso.", "OK");
            return true;
        }

        return false;
    }
}
#endif
