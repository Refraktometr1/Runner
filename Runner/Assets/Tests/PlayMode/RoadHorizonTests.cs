using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;

namespace Runner.PlayModeTests
{
    public class RoadHorizonTests
    {
        private readonly GameStartupTests _game = new GameStartupTests();

        [UnitySetUp]
        public IEnumerator Load() => _game.LoadGame();

        [UnityTearDown]
        public IEnumerator Unload() => _game.UnloadTestGame();

        [UnityTest]
        public IEnumerator RecycledTileIsHiddenBehindTheCrestEvenWithoutFog()
        {
            var road = GameObject.Find("Road(Clone)").transform;
            var tile = road.GetChild(0);
            var bounds = tile.GetComponent<MeshCollider>().bounds;
            Assert.That(bounds.size.x, Is.EqualTo(11f).Within(.001f));
            Assert.That(bounds.size.z, Is.EqualTo(10f).Within(.001f));
            float start = tile.position.z;
            float deadline = Time.realtimeSinceStartup + 3f;
            while (tile.position.z == start)
            {
                Assert.Less(Time.realtimeSinceStartup, deadline, "Tile was not recycled.");
                yield return null;
            }

            Assert.That(tile.position.z - start, Is.EqualTo(road.childCount * bounds.size.z).Within(.001f));
            Assert.IsTrue(RenderSettings.fog);
            Assert.AreEqual(FogMode.Linear, RenderSettings.fogMode);
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
                Assert.Inconclusive("A graphics device is required to check the crest.");
            CheckCrest(Camera.main, tile.GetComponentsInChildren<MeshRenderer>());
        }

        private static void CheckCrest(Camera camera, MeshRenderer[] tile)
        {
            float curve = Shader.GetGlobalFloat("_CurveStrength");
            Assert.Greater(curve, 0f);
            var previous = camera.targetTexture;
            var active = RenderTexture.active;
            var frame = RenderTexture.GetTemporary(1280, 720, 24, RenderTextureFormat.ARGB32);
            var image = new Texture2D(256, 256, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = frame;
                RenderSettings.fog = false;
                int visible = TilePixels(camera, image, tile);
                Shader.SetGlobalFloat("_CurveStrength", 0f);
                Assert.Greater(TilePixels(camera, image, tile), 0, "The flat road must expose the added tile.");
                Assert.Zero(visible, "The new tile appeared above the crest.");
            }
            finally
            {
                foreach (var renderer in tile) renderer.forceRenderingOff = false;
                Shader.SetGlobalFloat("_CurveStrength", curve);
                RenderSettings.fog = true;
                camera.targetTexture = previous;
                RenderTexture.active = active;
                RenderTexture.ReleaseTemporary(frame);
                Object.Destroy(image);
            }
        }

        private static int TilePixels(Camera camera, Texture2D image, MeshRenderer[] tile)
        {
            Color32[] Capture(bool hide)
            {
                foreach (var renderer in tile) renderer.forceRenderingOff = hide;
                camera.Render();
                RenderTexture.active = camera.targetTexture;
                image.ReadPixels(new Rect(512, 360, 256, 256), 0, 0, false);
                return image.GetPixels32();
            }

            var withTile = Capture(false);
            var without = Capture(true);
            int changed = 0;
            for (int i = 0; i < withTile.Length; i++)
            {
                var a = withTile[i];
                var b = without[i];
                if (Mathf.Abs(a.r-b.r) + Mathf.Abs(a.g-b.g) + Mathf.Abs(a.b-b.b) > 8) changed++;
            }
            return changed;
        }
    }
}
