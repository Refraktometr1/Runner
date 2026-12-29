#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;

namespace Runner.Editor
{
    public static class AndroidDevelopment
    {
        [MenuItem("Build/Android development APK")]
        public static void Build()
        {
            var android = NamedBuildTarget.Android;
            var id = PlayerSettings.GetApplicationIdentifier(android);
            try
            {
                PlayerSettings.SetApplicationIdentifier(android,id + ".dev");
                AndroidBuild.Run("Runner-dev.apk", BuildOptions.Development);
            }
            finally { PlayerSettings.SetApplicationIdentifier(android,id); }
        }
    }
}
#endif
