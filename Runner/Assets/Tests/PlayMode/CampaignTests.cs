using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Runner.PlayModeTests
{
    public class CampaignTests
    {
        private string _original;
        private float _speed;
        private bool _started;

        [UnitySetUp]
        public IEnumerator StartGame()
        {
            Assert.That(GameObject.Find("GameBootstrapper"), Is.Null);
            _started = true;
            _speed = Time.timeScale;
            _original = PlayerPrefs.HasKey("Progress") ? PlayerPrefs.GetString("Progress") : null;
            PlayerPrefs.DeleteKey("Progress");
            yield return SceneManager.LoadSceneAsync("Initial");
            yield return WaitFor("Main menu");
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (!_started) yield break;
            _started = false;
            Time.timeScale = _speed;
            if (_original == null) PlayerPrefs.DeleteKey("Progress");
            else PlayerPrefs.SetString("Progress",_original);
            PlayerPrefs.Save();
            var scene = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterCampaign"));
            yield return SceneManager.UnloadSceneAsync(scene);
            Object.Destroy(GameObject.Find("GameBootstrapper"));
            Object.Destroy(GameObject.Find("ProjectContext(Clone)"));
            yield return null;
        }

        private static IEnumerator WaitFor(string name)
        {
            float end = Time.realtimeSinceStartup+20;
            while (GameObject.Find(name) == null)
            {
                Assert.Less(Time.realtimeSinceStartup,end,name);
                yield return null;
            }
        }

        private static Button Key(string name)
        {
            var button = GameObject.Find(name);
            Assert.IsNotNull(button,name);
            return button.GetComponent<Button>();
        }

        private static void Tap(string name)
        {
            var button = Key(name);
            Assert.IsTrue(button.interactable,name);
            ExecuteEvents.Execute(button.gameObject,new PointerEventData(EventSystem.current),ExecuteEvents.pointerClickHandler);
        }

        [UnityTest]
        public IEnumerator MainMenuArtLeavesAllFourButtonsTappable()
        {
            yield return null;
            Canvas.ForceUpdateCanvases();
            var menu = GameObject.Find("Main menu");
            var images = menu.GetComponentsInChildren<RawImage>();
            foreach (string art in new[] { "SpringDrive", "RunnerTitle", "TravelIcons" })
                Assert.IsTrue(images.Any(i => i.texture != null && i.texture.name == art),art);

            foreach (string name in new[] { "Play", "Levels", "Garage", "Story" })
            {
                var key = Key(name);
                var rect = key.GetComponent<RectTransform>();
                var pointer = new PointerEventData(EventSystem.current)
                {
                    position = RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center))
                };
                Assert.IsTrue(Screen.safeArea.Contains(pointer.position),name);
                var hits = new System.Collections.Generic.List<RaycastResult>();
                EventSystem.current.RaycastAll(pointer,hits);
                Assert.IsNotEmpty(hits,name);
                Assert.AreSame(key.gameObject,hits[0].gameObject,name);
            }
        }

        [UnityTest]
        public IEnumerator GarageHonorsLocksAndSavesOnlySelectedCars()
        {
            Tap("Story");
            for (int level=1; level<=16; level++)
                Assert.IsFalse(Key($"Scene {level:00}").interactable);
            Tap("Back");
            Tap("Garage");
            Tap("Next car");
            Tap("Select car");
            Tap("Next car");
            Assert.IsFalse(Key("Select car").interactable);
            StringAssert.Contains("\"SelectedCar\":2",PlayerPrefs.GetString("Progress"));
            Tap("Back");
            Tap("Play");
            yield return WaitFor("Road course");
            Assert.IsNotNull(GameObject.Find("PlayerCar_02_Pickup(Clone)"));
            Tap("Exit level");
            yield return WaitFor("Main menu");
            Tap("Garage");
            Assert.IsFalse(Key("Select car").interactable);
            Tap("Previous car");
            Assert.IsTrue(Key("Select car").interactable);
        }

        [UnityTest, Timeout(480000)]
        public IEnumerator StarterCollectsAllStarsAndUnlocksEveryScene()
        {
            Tap("Play");
            for (int level=1; level<=16; level++)
            {
                yield return Drive(level);
                string earned = string.Join(",",Enumerable.Repeat("7",level));
                StringAssert.Contains("\"Awards\":["+earned,PlayerPrefs.GetString("Progress"));
                Tap("Continue");
                Assert.IsNotNull(GameObject.Find("Journal"));
                Tap("Skip");
                if (level == 16) break;
                Tap("Next level");
            }
            Assert.IsNotNull(GameObject.Find("Credits"));
            Tap("Credits/Home");
            yield return WaitFor("Main menu");
            Tap("Story");
            for (int level=1; level<=16; level++)
                Assert.IsTrue(Key($"Scene {level:00}").interactable);
            Tap("Scene 01");
            Tap("Skip");
            Tap("Back");
            Tap("Garage");
            for (int car=2; car<=5; car++)
            {
                Tap("Next car");
                Assert.IsTrue(Key("Select car").interactable);
            }
            Tap("Back");
            Tap("Levels");
            Tap("Level 01");
            var full = PlayerPrefs.GetString("Progress");
            yield return Drive(1);
            Assert.IsNull(GameObject.Find("Journal"),"Replay should keep the story optional.");
            Assert.AreEqual(full,PlayerPrefs.GetString("Progress"));
            Tap("Replay story");
            Tap("Skip");
        }

        private static IEnumerator Drive(int level)
        {
            yield return WaitFor("Hud(Clone)/Level/Value");
            float deadline = Time.realtimeSinceStartup+35;
            while (GameObject.Find("Victory") || !GameObject.Find("Road course"))
            {
                Assert.Less(Time.realtimeSinceStartup,deadline,"Scene transition");
                yield return null;
            }
            Assert.AreEqual($"LEVEL  {level:00}",GameObject.Find("Hud(Clone)/Level/Value").GetComponent<Text>().text);
            var hero = GameObject.Find("Hero(Clone)");
            var body = hero.GetComponent<Rigidbody>();
            var course = GameObject.Find("Road course").transform;
            Time.timeScale = 16;
            float lane = 0;
            foreach (Transform item in course)
            {
                if (item.name != "Coin" || Mathf.Approximately(item.position.x,lane)) continue;
                while (body.position.z < item.position.z-24)
                {
                    Assert.Less(Time.realtimeSinceStartup,deadline,$"Level {level}, stopped at {body.position.z}");
                    yield return new WaitForFixedUpdate();
                }
                hero.SendMessage(item.position.x < lane ? "MoveLeft" : "MoveRight");
                lane = item.position.x;
            }
            yield return WaitFor("Victory");
            Time.timeScale = 1;
            var text = GameObject.Find("Hud(Clone)/Coins/Value").GetComponent<Text>().text.Substring(7).Split('/');
            Assert.AreEqual(text[0].Trim(),text[1].Trim(),$"Level {level} coin count");
        }
    }
}
