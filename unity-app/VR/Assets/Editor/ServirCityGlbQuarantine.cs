#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Impede o Unity de importar .glb grandes via AssetImportWorker (que crasha).
/// </summary>
public static class ServirCityGlbQuarantine
{
    public const string StreamingGlbRelative = "Assets/StreamingAssets/Maas/new_york_city.glb";
    public const string QuarantinedSuffix = ".glb.off";

    public static bool IsQuarantined(string projectRelativeGlbPath)
    {
        return projectRelativeGlbPath != null && projectRelativeGlbPath.EndsWith(QuarantinedSuffix);
    }

    /// <summary>
    /// Renomeia o .glb para .glb.off e copia cópia de trabalho para StreamingAssets.
    /// </summary>
    public static bool QuarantineAndMirrorToStreaming(string glbAssetPath)
    {
        glbAssetPath = glbAssetPath.Replace('\\', '/');
        var projectRoot = Path.GetDirectoryName(Application.dataPath) ?? "";

        string sourceRelative;
        if (IsQuarantined(glbAssetPath))
        {
            sourceRelative = glbAssetPath;
        }
        else
        {
            var fullGlb = Path.Combine(projectRoot, glbAssetPath);
            if (!File.Exists(fullGlb))
                return false;

            var offRelative = glbAssetPath + ".off";
            var fullOff = fullGlb + ".off";
            if (File.Exists(fullOff))
                File.Delete(fullOff);

            File.Move(fullGlb, fullOff);
            RemoveImporterMeta(fullGlb);
            sourceRelative = offRelative;
            AssetDatabase.Refresh();
        }

        var sourceFull = Path.Combine(projectRoot, sourceRelative);
        if (!File.Exists(sourceFull))
            return false;

        return MirrorToStreamingIfNeeded(sourceRelative);
    }

    static bool MirrorToStreamingIfNeeded(string sourceProjectRelative)
    {
        var projectRoot = Path.GetDirectoryName(Application.dataPath) ?? "";
        var sourceFull = Path.Combine(projectRoot, sourceProjectRelative);
        if (!File.Exists(sourceFull))
            return false;

        var streamFolder = Path.Combine(Application.dataPath, "StreamingAssets", "Maas");
        if (!Directory.Exists(streamFolder))
            Directory.CreateDirectory(streamFolder);

        var destFull = Path.Combine(projectRoot, StreamingGlbRelative.Replace('/', Path.DirectorySeparatorChar));
        if (PathsEqual(sourceFull, destFull))
            return true;

        File.Copy(sourceFull, destFull, true);
        AssetDatabase.Refresh();
        Debug.Log($"[ServirCity] Cópia em {StreamingGlbRelative} (build/runtime).");
        return true;
    }

    static void RemoveImporterMeta(string fullGlbPath)
    {
        var meta = fullGlbPath + ".meta";
        if (File.Exists(meta))
            File.Delete(meta);
    }

    static bool PathsEqual(string a, string b) =>
        string.Equals(Path.GetFullPath(a), Path.GetFullPath(b));
}
#endif
