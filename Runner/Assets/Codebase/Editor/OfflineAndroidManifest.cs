#if UNITY_EDITOR && UNITY_ANDROID
using System.IO;
using System.Linq;
using System.Xml.Linq;
using UnityEditor.Android;
using UnityEditor.Build;

namespace Runner.Editor
{
    // Unity and optional packages contribute permissions even when no game code calls them.
    public sealed class OfflineAndroidManifest : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 1000;

        public void OnPostGenerateGradleAndroidProject(string unityLibrary)
        {
            var project = Directory.GetParent(unityLibrary).FullName;
            var path = Path.Combine(project,"launcher","src","main","AndroidManifest.xml");
            if (!File.Exists(path)) throw new BuildFailedException("Missing Android launcher manifest.");

            XNamespace android = "http://schemas.android.com/apk/res/android";
            XNamespace tools = "http://schemas.android.com/tools";
            var manifest = XDocument.Load(path);
            var root = manifest.Root;
            root.SetAttributeValue(XNamespace.Xmlns+"tools",tools.NamespaceName);
            foreach (var name in new[] { "android.permission.INTERNET",
                         "android.permission.ACCESS_NETWORK_STATE", "com.android.vending.BILLING" })
            {
                root.Elements("uses-permission").Where(p => (string)p.Attribute(android+"name") == name).Remove();
                root.AddFirst(new XElement("uses-permission",
                    new XAttribute(android+"name",name), new XAttribute(tools+"node","remove")));
            }
            manifest.Save(path);
        }
    }
}
#endif
