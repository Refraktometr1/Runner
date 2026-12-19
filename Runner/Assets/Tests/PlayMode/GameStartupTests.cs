using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Runner.PlayModeTests
{
    public class GameStartupTests
    {
        private const string Initial = "Assets/Scenes/Initial.unity";
        private const string Main = "Assets/Scenes/Main.unity";
        private bool startedGame;
        private string saved;

        [UnitySetUp]
        public IEnumerator LoadGame()
        {
            int startIndex = SceneUtility.GetBuildIndexByScenePath(Initial);
            Assert.That(startIndex, Is.GreaterThanOrEqualTo(0), "Initial is missing from the build.");
            Assert.That(SceneUtility.GetBuildIndexByScenePath(Main), Is.EqualTo(startIndex + 1));

            Assert.That(GameObject.Find("GameBootstrapper"), Is.Null, "A game is already running.");
            Assert.That(GameObject.Find("ProjectContext(Clone)"), Is.Null, "A project context already exists.");
            saved = PlayerPrefs.HasKey("Progress") ? PlayerPrefs.GetString("Progress") : null;
            PlayerPrefs.DeleteKey("Progress");
            startedGame = true;
            yield return SceneManager.LoadSceneAsync(Initial);
            float deadline = Time.realtimeSinceStartup + 20f;
            while (SceneManager.GetActiveScene().path != Main || !GameObject.Find("Hero(Clone)"))
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline),
                    "Bootstrap timed out waiting for Main and the player car.");
                yield return null;
            }
            Assert.That(GameObject.Find("Main menu"), Is.Not.Null);
            GameObject.Find("Levels").GetComponent<Button>().onClick.Invoke();
            Assert.That(GameObject.Find("Level 02").GetComponent<Button>().interactable, Is.False);
            GameObject.Find("Level 01").GetComponent<Button>().onClick.Invoke();
            while (!GameObject.Find("Road course"))
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), "Level 01 did not load.");
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator InitialLoadsMainAndRendersMovingCar()
        {
            GameObject hero = GameObject.Find("Hero(Clone)");
            Assert.That(GameObject.Find("Road(Clone)"), Is.Not.Null);
            Assert.That(GameObject.Find("RoadsideEnvironment(Clone)"), Is.Not.Null);
            Assert.That(GameObject.Find("Hud(Clone)"), Is.Not.Null);
            float startZ = hero.transform.position.z;
            float deadline = Time.realtimeSinceStartup + 3f;
            while (hero.transform.position.z <= startZ)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), "The car stayed still.");
                yield return null;
            }

            // Allow CameraFollow.LateUpdate to catch up before sampling the view.
            yield return null;
            Assert.That(Camera.main, Is.Not.Null);
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
                Assert.Inconclusive("Startup passed. A graphics device is required to check rendering.");

            AssertCarVisible(Camera.main, hero);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator TouchButtonsMoveOneLanePerTapWhileDrivingForward()
        {
            yield return null;
            Canvas.ForceUpdateCanvases();
            var body = GameObject.Find("Hero(Clone)").GetComponent<Rigidbody>();
            Assert.That(body.position.x, Is.EqualTo(0f).Within(0.001f));
            yield return CheckTap(body, "Move Left", -3.3f);
            yield return CheckTap(body, "Move Right", 0f);

            // A second command on release would have carried the car into the right lane.
            yield return new WaitForSeconds(0.25f);
            Assert.That(body.position.x, Is.EqualTo(0f).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator CoinTrailLeadsOneHeartCarToVictoryAndNextLevel()
        {
            var hero = GameObject.Find("Hero(Clone)");
            hero.SendMessage("BeginAttempt", 1);
            var body = hero.GetComponent<Rigidbody>();
            var course = GameObject.Find("Road course").transform;
            var coins = GameObject.Find("Hud(Clone)/Coins/Value").GetComponent<Text>();
            Assert.That(coins.text, Is.EqualTo("COINS  0 / 45"));

            // Follow actual pickup positions, issuing one tap for each new lane.
            float targetX = body.position.x;
            float deadline = Time.time + 38f;
            foreach (Transform item in course)
            {
                if (item.name != "Coin" || Mathf.Approximately(item.position.x, targetX))
                    continue;

                while (body.position.z < item.position.z - 24f)
                {
                    Assert.That(Time.time, Is.LessThan(deadline), "Stopped before reaching a coin trail.");
                    yield return new WaitForFixedUpdate();
                }
                Assert.That(item.gameObject.activeSelf, Is.True);
                var button = GameObject.Find(item.position.x < targetX ? "Move Left" : "Move Right");
                var pointer = new PointerEventData(EventSystem.current);
                ExecuteEvents.Execute(button, pointer, ExecuteEvents.pointerDownHandler);
                ExecuteEvents.Execute(button, pointer, ExecuteEvents.pointerUpHandler);
                targetX = item.position.x;
            }

            while (!GameObject.Find("Hud(Clone)/Victory"))
            {
                Assert.That(Time.time, Is.LessThan(deadline), "The car did not finish.");
                yield return null;
            }
            Assert.That(GameObject.Find("Defeat"), Is.Null);
            Assert.That(coins.text, Is.EqualTo("COINS  45 / 45"));
            float stoppedAt = body.position.z;
            Assert.That(stoppedAt, Is.InRange(1747f, 1751f));
            yield return new WaitForFixedUpdate();
            Assert.That(body.position.z, Is.EqualTo(stoppedAt).Within(0.001f));

            Assert.That(GameObject.Find("Journal"), Is.Not.Null);
            StringAssert.Contains("\"Awards\":[7,", PlayerPrefs.GetString("Progress"));
            GameObject.Find("Skip").GetComponent<Button>().onClick.Invoke();
            Assert.That(GameObject.Find("Journal"), Is.Null);
            var next = GameObject.Find("Hud(Clone)/Victory/Next level");
            Assert.That(next, Is.Not.Null);
            ExecuteEvents.Execute(next, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
            deadline = Time.realtimeSinceStartup + 20f;
            while (hero != null || !GameObject.Find("Hero(Clone)"))
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), "Next level did not load.");
                yield return null;
            }
            Assert.That(GameObject.Find("Hud(Clone)/Level/Value").GetComponent<Text>().text, Is.EqualTo("LEVEL  02"));
            Assert.That(GameObject.Find("Hud(Clone)/Coins/Value").GetComponent<Text>().text, Is.EqualTo("COINS  0 / 65"));
        }

        [UnityTest]
        public IEnumerator ObstacleProtectionExpiresAndRetryStartsANewAttempt()
        {
            var hero = GameObject.Find("Hero(Clone)");
            var body = hero.GetComponent<Rigidbody>();
            var vehicle = hero.GetComponent("PlayerVehicle");
            Assert.That(vehicle, Is.Not.Null);
            // Exercise a two-heart car without changing the player's saved selection.
            hero.SendMessage("BeginAttempt", 3);
            var obstacleType = vehicle.GetType().Assembly.GetType("CodeBase.Logic.RoadObstacle", true);
            Assert.That(GameObject.Find("Hearts"), Is.Not.Null);

            yield return PassThrough(body, null);
            yield return new WaitForSeconds(1.55f);
            yield return PassThrough(body, obstacleType);
            yield return PassThrough(body, obstacleType);
            Assert.That(GameObject.Find("Defeat"), Is.Null, "The second obstacle bypassed protection.");

            yield return new WaitForSeconds(1.55f);
            yield return PassThrough(body, obstacleType);
            var retry = GameObject.Find("Hud(Clone)/Defeat/Retry");
            Assert.That(retry, Is.Not.Null);
            float stoppedAt = body.position.z;
            yield return new WaitForFixedUpdate();
            Assert.That(body.position.z, Is.EqualTo(stoppedAt).Within(0.001f));

            ExecuteEvents.Execute(retry, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
            float deadline = Time.realtimeSinceStartup + 20f;
            while (hero != null || !GameObject.Find("Hero(Clone)"))
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), "Retry did not reload the level.");
                yield return null;
            }
            Assert.That(GameObject.Find("Defeat"), Is.Null);
            var replacement = GameObject.Find("Hero(Clone)").GetComponent<Rigidbody>();
            float start = replacement.position.z;
            yield return new WaitForFixedUpdate();
            Assert.That(replacement.position.z, Is.GreaterThan(start));
        }

        private static IEnumerator PassThrough(Rigidbody player, System.Type marker)
        {
            var trigger = new GameObject("Test trigger");
            trigger.transform.position = player.position + Vector3.up + Vector3.forward * 4f;
            trigger.AddComponent<BoxCollider>().isTrigger = true;
            if (marker != null)
                trigger.AddComponent(marker);
            for (int i = 0; i < 8; i++)
                yield return new WaitForFixedUpdate();
            Object.Destroy(trigger);
        }

        private static IEnumerator CheckTap(Rigidbody body, string name, float destination)
        {
            var button = GameObject.Find(name);
            Assert.That(button, Is.Not.Null);
            var rect = button.GetComponent<RectTransform>();
            var pointer = new PointerEventData(EventSystem.current)
            {
                position = RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center))
            };
            Assert.That(Screen.safeArea.Contains(pointer.position), Is.True);
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointer, hits);
            Assert.That(hits, Is.Not.Empty, name);
            Assert.That(hits[0].gameObject, Is.EqualTo(button), name);

            yield return new WaitForFixedUpdate();
            Vector3 start = body.position;
            ExecuteEvents.Execute(button, pointer, ExecuteEvents.pointerDownHandler);
            float elapsed = 0f;
            while (elapsed < 0.22f - 0.0001f)
            {
                yield return new WaitForFixedUpdate();
                elapsed += Time.fixedDeltaTime;
                float t = Mathf.Clamp01(elapsed / 0.22f);
                Assert.That(body.position.x, Is.EqualTo(Mathf.SmoothStep(start.x, destination, t)).Within(0.01f));
                Assert.That(body.position.z, Is.EqualTo(start.z + 50f * elapsed).Within(0.01f));
            }
            ExecuteEvents.Execute(button, pointer, ExecuteEvents.pointerUpHandler);
            ExecuteEvents.Execute(button, pointer, ExecuteEvents.pointerClickHandler);
        }

        [UnityTearDown]
        public IEnumerator UnloadTestGame()
        {
            if (!startedGame)
                yield break;

            startedGame = false;
            if (saved == null) PlayerPrefs.DeleteKey("Progress");
            else PlayerPrefs.SetString("Progress", saved);
            PlayerPrefs.Save();
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path == Initial || scene.path == Main)
            {
                // Unity needs a loaded scene while the game scene is unloaded.
                SceneManager.SetActiveScene(SceneManager.CreateScene("AfterStartupTest"));
                yield return SceneManager.UnloadSceneAsync(scene);
            }

            // Both roots survive scene changes. Release them before another test starts.
            Object.Destroy(GameObject.Find("GameBootstrapper"));
            Object.Destroy(GameObject.Find("ProjectContext(Clone)"));
            yield return null;
        }

        private static void AssertCarVisible(Camera camera, GameObject hero)
        {
            var renderers = hero.GetComponentsInChildren<MeshRenderer>();
            Assert.That(renderers, Is.Not.Empty, "The hero has no active car model.");
            var previousTarget = camera.targetTexture;
            var previousActive = RenderTexture.active;
            var target = RenderTexture.GetTemporary(256, 144, 24, RenderTextureFormat.ARGB32);
            var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            var hidden = new bool[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
                hidden[i] = renderers[i].forceRenderingOff;

            try
            {
                camera.targetTexture = target;
                Color32[] visible = Capture(camera, target, image);
                foreach (var renderer in renderers)
                    renderer.forceRenderingOff = true;
                Color32[] background = Capture(camera, target, image);

                int changed = 0;
                for (int i = 0; i < visible.Length; i++)
                {
                    Color32 pixel = visible[i];
                    if (pixel.r > 240 && pixel.b > 240 && pixel.g < 20)
                        Assert.Fail("The camera rendered shader error pink.");
                    if (Mathf.Abs(pixel.r - background[i].r) + Mathf.Abs(pixel.g - background[i].g)
                        + Mathf.Abs(pixel.b - background[i].b) > 30)
                        changed++;
                }
                Assert.That(changed, Is.GreaterThan(20), "The car did not appear in the camera view.");
            }
            finally
            {
                for (int i = 0; i < renderers.Length; i++)
                    renderers[i].forceRenderingOff = hidden[i];
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                RenderTexture.ReleaseTemporary(target);
                Object.Destroy(image);
            }
        }

        private static Color32[] Capture(Camera camera, RenderTexture target, Texture2D image)
        {
            camera.Render();
            RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0, false);
            return image.GetPixels32();
        }
    }
}
