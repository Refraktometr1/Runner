#if UNITY_EDITOR && UNITY_ANDROID
using System.IO;
using UnityEditor.Android;
using UnityEngine;

namespace Runner.Editor
{
    // Unity 6.7 still copies its template icon for tools that read the legacy mdpi resource.
    public sealed class AndroidLauncherIcon : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 1002;

        public void OnPostGenerateGradleAndroidProject(string unityLibrary)
        {
            var project = Directory.GetParent(unityLibrary).FullName;
            var path = Path.Combine(project, "launcher", "src", "main", "res", "mipmap-mdpi", "app_icon.png");
            if (File.Exists(path))
                File.Copy(Path.Combine(Application.dataPath, "Branding", "LauncherDefault.png"), path, true);
        }
    }
}
#endif
