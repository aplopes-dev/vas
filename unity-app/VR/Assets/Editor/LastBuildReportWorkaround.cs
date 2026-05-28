#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Evita FileNotFoundException do Project Auditor quando Library/LastBuild.buildreport
/// ainda não existe (build cancelado, falhou ou cópia atrasada após Build and Run).
/// </summary>
static class LastBuildReportWorkaround
{
    const string ReportFileName = "LastBuild.buildreport";
    const string CleanReportFileName = "LastCleanBuild.buildreport";

    [InitializeOnLoadMethod]
    static void RegisterBuildHandler()
    {
        BuildPlayerWindow.RegisterBuildPlayerHandler(OnBuildPlayer);
    }

    static void OnBuildPlayer(BuildPlayerOptions options)
    {
        BuildReport report = null;
        try
        {
            report = BuildPipeline.BuildPlayer(options);
        }
        finally
        {
            EnsureReportFileExists();
            ScheduleDelayedEnsure();
        }

        if (report != null && report.summary.result != BuildResult.Succeeded)
            Debug.LogWarning(
                $"[VR Build] Build terminou com {report.summary.result}. " +
                "Corrija erros no Console antes de testar no dispositivo.");
    }

    static void ScheduleDelayedEnsure()
    {
        EditorApplication.delayCall += EnsureReportFileExists;
        EditorApplication.delayCall += () => EditorApplication.delayCall += EnsureReportFileExists;
    }

    static string LibraryDirectory =>
        Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Library"));

    internal static void EnsureReportFileExists()
    {
        var targetPath = Path.Combine(LibraryDirectory, ReportFileName);
        if (File.Exists(targetPath))
            return;

        var fallbackPath = Path.Combine(LibraryDirectory, CleanReportFileName);
        if (!File.Exists(fallbackPath))
            return;

        try
        {
            File.Copy(fallbackPath, targetPath, overwrite: false);
        }
        catch (IOException ex)
        {
            Debug.LogWarning($"[VR Build] Não foi possível criar {ReportFileName}: {ex.Message}");
        }
    }
}

/// <summary>
/// Garante o relatório após builds que não passam pelo handler customizado.
/// </summary>
sealed class LastBuildReportPostprocessor : IPostprocessBuildWithReport
{
    public int callbackOrder => 10_000;

    public void OnPostprocessBuild(BuildReport report)
    {
        LastBuildReportWorkaround.EnsureReportFileExists();
        EditorApplication.delayCall += LastBuildReportWorkaround.EnsureReportFileExists;
    }
}
#endif
