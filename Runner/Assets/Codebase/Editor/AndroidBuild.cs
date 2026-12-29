#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Runner.Editor
{
    internal static class AndroidBuild
    {
        internal static int VersionCode()
        {
            var version = Environment.GetEnvironmentVariable("RUNNER_VERSION_CODE");
            if (!int.TryParse(version, out int code) || code < 1 || code > 2100000000)
                throw new BuildFailedException("RUNNER_VERSION_CODE must be between 1 and 2100000000.");
            return code;
        }

        internal static void Run(string file, BuildOptions options)
        {
            var scenes = MobileScenes.InBuildOrder();
            var folder = Environment.GetEnvironmentVariable("RUNNER_BUILD_DIR") ??
                         Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Builds");
            Directory.CreateDirectory(folder);
            EditorUserBuildSettings.buildAppBundle = Path.GetExtension(file) == ".aab";
            var target = NamedBuildTarget.Android;
            PlayerSettings.SetScriptingBackend(target, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.useCustomKeystore = false;
            if (EditorUserBuildSettings.buildAppBundle || Environment.GetEnvironmentVariable("RUNNER_VERSION_CODE") != null)
                PlayerSettings.Android.bundleVersionCode = VersionCode();
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = Path.Combine(folder, file),
                target = BuildTarget.Android,
                options = options
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Android build failed with {report.summary.totalErrors} errors.");
            Debug.Log($"Android build succeeded at {report.summary.outputPath}");
        }
    }
}
#endif
