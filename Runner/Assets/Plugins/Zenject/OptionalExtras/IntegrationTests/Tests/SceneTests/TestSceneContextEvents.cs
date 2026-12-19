using System.Collections;
using UnityEngine;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
#endif

namespace Zenject.Tests
{
    public class TestSceneContextEvents : SceneTestFixture
#if UNITY_EDITOR
        , IPrebuildSetup, IPostBuildCleanup
#endif
    {
#if UNITY_EDITOR
        private const string AddedScene = "Zenject.Tests.TestSceneContextEvents.AddedScene";
        private const string EnabledScene = "Zenject.Tests.TestSceneContextEvents.EnabledScene";

        public void Setup()
        {
            // Unity snapshots the available scene list before entering Play Mode.
            var asset = Resources.Load<SceneTestFixtureSceneReference>(
                "SceneTestFixtureSettings/TestSceneContextEvents");
            var path = AssetDatabase.GetAssetPath(asset.Scene);
            NUnit.Framework.Assert.IsNotEmpty(path);
            var scenes = EditorBuildSettings.scenes.ToList();
            var fixture = scenes.Find(scene => scene.path == path);
            if (fixture == null)
            {
                SessionState.SetString(AddedScene, path);
                scenes.Add(new EditorBuildSettingsScene(path, true));
            }
            else if (!fixture.enabled)
            {
                SessionState.SetString(EnabledScene, path);
                fixture.enabled = true;
            }
            else return;
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        public void Cleanup()
        {
            var added = SessionState.GetString(AddedScene, "");
            var enabled = SessionState.GetString(EnabledScene, "");
            if (added == "" && enabled == "") return;
            var scenes = EditorBuildSettings.scenes.ToList();
            if (added != "") scenes.RemoveAll(scene => scene.path == added);
            if (enabled != "")
                foreach (var scene in scenes.Where(scene => scene.path == enabled)) scene.enabled = false;
            EditorBuildSettings.scenes = scenes.ToArray();
            SessionState.EraseString(AddedScene);
            SessionState.EraseString(EnabledScene);
        }
#endif

        [UnityTest]
        public IEnumerator TestScene()
        {
            yield return LoadScene("TestSceneContextEvents");
            yield return new WaitForSeconds(2.0f);
        }
    }
}
