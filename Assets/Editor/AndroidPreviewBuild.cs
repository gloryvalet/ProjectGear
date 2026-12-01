using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

internal static class AndroidPreviewBuild
{
    private const string PreviewPackage = "com.projectgear.game.preview";
    private const string PreviewFileName = "ProjectGear-1.1.0-Android-arm64-Preview.apk";

    [MenuItem("ProjectGear/Build Android Preview")]
    private static void BuildFromMenu()
    {
        string output = EditorUtility.SaveFilePanel("Build Android Preview", "", PreviewFileName, "apk");
        if (!string.IsNullOrEmpty(output))
            BuildPreview(output);
    }

    public static void Run()
    {
        string output = Environment.GetEnvironmentVariable("PROJECTGEAR_PREVIEW_OUTPUT");
        if (string.IsNullOrWhiteSpace(output))
            throw new BuildFailedException("Set PROJECTGEAR_PREVIEW_OUTPUT to the destination APK path.");

        BuildPreview(output);
    }

    private static void BuildPreview(string output)
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            throw new BuildFailedException("Switch the active platform to Android before building the preview.");
        if (!string.Equals(Path.GetExtension(output), ".apk", StringComparison.OrdinalIgnoreCase))
            throw new BuildFailedException("The preview output must have an .apk extension.");

        output = Path.GetFullPath(output);
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        var target = NamedBuildTarget.Android;
        string originalPackage = PlayerSettings.GetApplicationIdentifier(target);
        bool originalBundleSetting = EditorUserBuildSettings.buildAppBundle;
        try
        {
            PlayerSettings.SetApplicationIdentifier(target, PreviewPackage);
            EditorUserBuildSettings.buildAppBundle = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                target = BuildTarget.Android,
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = output,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Android preview build {report.summary.result}.");

            Debug.Log($"GEAR_PREVIEW_BUILD_OK {report.summary.totalSize} {output}");
        }
        finally
        {
            EditorUserBuildSettings.buildAppBundle = originalBundleSetting;
            PlayerSettings.SetApplicationIdentifier(target, originalPackage);
            AssetDatabase.SaveAssets();
        }
    }
}
