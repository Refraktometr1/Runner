#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Build;

namespace Runner.Editor
{
    internal static class MobileScenes
    {
        internal static string[] InBuildOrder()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (!scenes.SequenceEqual(new[] { "Assets/Scenes/Initial.unity", "Assets/Scenes/Main.unity" }))
                throw new BuildFailedException("Expected Initial and Main in build order.");
            return scenes;
        }
    }
}
#endif
