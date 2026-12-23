#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace Runner.Editor
{
    public static class IosExport
    {
        public static void Build()
        {
            var folder = Environment.GetEnvironmentVariable("RUNNER_BUILD_DIR");
            if (string.IsNullOrWhiteSpace(folder) || !Path.IsPathRooted(folder))
                throw new BuildFailedException("Expected an absolute RUNNER_BUILD_DIR.");
            var destination = Path.Combine(folder, "Xcode");
            if (Directory.Exists(destination))
                throw new BuildFailedException("Use a fresh Xcode export folder.");

            // Set the export identifier in the staged copy. Apple signing stays in Xcode.
            var target = NamedBuildTarget.iOS;
            var id = PlayerSettings.GetApplicationIdentifier(target);
            if (string.IsNullOrEmpty(id) || id.StartsWith("com.DefaultCompany.", StringComparison.OrdinalIgnoreCase))
                PlayerSettings.SetApplicationIdentifier(target, PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = MobileScenes.InBuildOrder(),
                locationPathName = destination,
                target = BuildTarget.iOS,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Xcode export failed with {report.summary.totalErrors} errors.");
        }
    }
}
#endif
