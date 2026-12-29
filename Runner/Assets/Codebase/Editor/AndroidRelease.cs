#if UNITY_EDITOR && UNITY_ANDROID
using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;

namespace Runner.Editor
{
    public sealed class AndroidRelease : IPostGenerateGradleAndroidProject
    {
        private static bool _building;

        public static void Build()
        {
            if (Directory.Exists(Path.Combine(Application.dataPath,"Plugins/Zenject/OptionalExtras/IntegrationTests")))
                throw new BuildFailedException("Use tools/stage-android.cjs to create a clean Android copy.");

            var id = PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android);
            if (!Regex.IsMatch(id, @"\A[a-zA-Z][a-zA-Z0-9_]*(\.[a-zA-Z][a-zA-Z0-9_]*)+\z") ||
                id.StartsWith("com.defaultcompany.",StringComparison.OrdinalIgnoreCase))
                throw new BuildFailedException("Set a valid Android package name in Player Settings.");
            if (id != Required("RUNNER_APPLICATION_ID"))
                throw new BuildFailedException("Requested package name differs from Android Player Settings.");
            var code = AndroidBuild.VersionCode();
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36;
            _building = true;
            try
            {
                AndroidBuild.Run($"{id}-{code}-unsigned.aab",BuildOptions.None);
            }
            finally { _building = false; }
        }

        public int callbackOrder => 1003;

        public void OnPostGenerateGradleAndroidProject(string unityLibrary)
        {
            if (!_building) return;
            // Unity writes custom passwords into build.gradle. Sign outside Unity with jarsigner.
            var launcher = Path.Combine(Directory.GetParent(unityLibrary).FullName,"launcher","build.gradle");
            File.AppendAllText(launcher,"\nandroid.buildTypes.release.signingConfig = null\n");
        }

        private static string Required(string name)
        {
            var value = Environment.GetEnvironmentVariable(name);
            if (string.IsNullOrWhiteSpace(value)) throw new BuildFailedException($"Set {name} before launching Unity.");
            return value;
        }
    }
}
#endif
