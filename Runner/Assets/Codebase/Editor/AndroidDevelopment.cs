#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Runner.Editor
{
    public static class AndroidDevelopment
    {
        [MenuItem("Build/Android development APK")]
        public static void Build()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (!scenes.SequenceEqual(new[] { "Assets/Scenes/Initial.unity", "Assets/Scenes/Main.unity" }))
                throw new BuildFailedException("Expected Initial and Main in build order.");

            var folder = Environment.GetEnvironmentVariable("RUNNER_BUILD_DIR") ??
                         Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Builds");
            Directory.CreateDirectory(folder);
            EditorUserBuildSettings.buildAppBundle = false;
            var target = NamedBuildTarget.Android;
            PlayerSettings.SetScriptingBackend(target, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = Path.Combine(folder, "Runner-dev.apk"),
                target = BuildTarget.Android,
                options = BuildOptions.Development
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Android build failed with {report.summary.totalErrors} errors.");
            Debug.Log($"APK built at {report.summary.outputPath}");
        }
    }
}
#endif
