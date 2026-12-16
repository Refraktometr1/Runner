#if UNITY_EDITOR && UNITY_ANDROID
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Codebase.Data;
using UnityEditor.Android;
using UnityEditor.Build;

namespace Runner.Editor
{
    // Keep the package identifier and save location independent of the displayed title.
    public sealed class AndroidTitle : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 1001;

        public void OnPostGenerateGradleAndroidProject(string unityLibrary)
        {
            string root = Directory.GetParent(unityLibrary).FullName;
            string path = Path.Combine(root,"launcher","src","main","res","values","strings.xml");
            var strings = XDocument.Load(path);
            var label = strings.Root.Elements("string").SingleOrDefault(s => (string)s.Attribute("name") == "app_name");
            if (label == null) throw new BuildFailedException("Android app_name resource not found.");
            label.Value = TravelJournal.Title;
            strings.Save(path);
        }
    }
}
#endif
