using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using static Runner.PlayModeTests.MenuInput;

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
                AssertTappable(name);
        }

        [UnityTest]
        public IEnumerator NewCampaignShowsFourChaptersAndOnlyFirstRouteIsOpen()
        {
            Tap("Levels");
            yield return null;
            Canvas.ForceUpdateCanvases();
            var art = GameObject.Find("Routes").GetComponentsInChildren<RawImage>();
            var covers = art.Where(i => i.texture != null && i.texture.name == "ChapterViews");
            Assert.AreEqual(4,covers.Select(i => i.uvRect).Distinct().Count());
            Assert.AreEqual("0 / 48",GameObject.Find("Routes/Chapters/Stars/Label").GetComponent<Text>().text);
            for (int level=1; level<=16; level++)
                Assert.AreEqual(level == 1,Key($"Level {level:00}").interactable);
            AssertTappable("Level 01");
            AssertTappable("Back");
            Tap("Back");
            Assert.IsNotNull(GameObject.Find("Main menu"));
        }

        private static void CheckCompletedRoutes()
        {
            Canvas.ForceUpdateCanvases();
            Assert.AreEqual("48 / 48",GameObject.Find("Routes/Chapters/Stars/Label").GetComponent<Text>().text);
            for (int level=1; level<=16; level++)
            {
                string name = $"Level {level:00}";
                AssertTappable(name);
                Assert.IsTrue(Key(name).interactable,name);
                Assert.AreEqual(3,Key(name).GetComponentsInChildren<RawImage>().Length,name);
            }
        }

        [UnityTest]
        public IEnumerator GarageShowsRoadsterAndRestoresItAfterPreview()
        {
            Tap("Garage");
            yield return null;
            Canvas.ForceUpdateCanvases();
            Assert.IsNull(GameObject.Find("Road(Clone)"));
            Assert.IsNotNull(GameObject.Find("Podium").GetComponent<CanvasRenderer>().GetMesh());
            foreach (string name in new[] { "Next car", "Previous car", "Back" }) AssertTappable(name);
            Tap("Next car");
            yield return null;
            Assert.IsNull(GameObject.Find("Roadster"));
            AssertTappable("Select car");
            Tap("Previous car");
            foreach (string name in new[] { "Roadster", "Glazing" })
                Assert.IsNotNull(GameObject.Find(name).GetComponent<MeshFilter>().sharedMesh,name);
            Tap("Back");
            yield return null;
            Assert.IsNull(GameObject.Find("Garage stage"));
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
            var pictures = new System.Collections.Generic.HashSet<(string,Rect)>();
            for (int level=1; level<=16; level++)
            {
                yield return Drive(level);
                string earned = string.Join(",",Enumerable.Repeat("7",level));
                StringAssert.Contains("\"Awards\":["+earned,PlayerPrefs.GetString("Progress"));
                // Victory opens the journal during the physics step. Let the canvas render before raycasting.
                yield return null;
                Assert.IsTrue(pictures.Add(CheckPage("Departure")), $"Repeated first picture at {level}");
                Tap("Continue");
                Assert.IsNotNull(GameObject.Find("Journal"));
                yield return new WaitForSecondsRealtime(.4f);
                Assert.IsTrue(pictures.Add(CheckPage("Arrival")), $"Repeated second picture at {level}");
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
            Tap("Scene 01");
            var second = GameObject.Find("Journal").transform.Find("Illustration/Arrival");
            float deadline = Time.realtimeSinceStartup+9;
            while (!second.gameObject.activeInHierarchy)
            {
                Assert.Less(Time.realtimeSinceStartup,deadline,"The journal did not turn the page.");
                yield return null;
            }
            StringAssert.Contains("Finish",Key("Continue").GetComponentInChildren<Text>().text);
            Tap("Continue");
            Assert.IsNull(GameObject.Find("Journal"));
            Tap("Back");
            Tap("Garage");
            for (int car=2; car<=5; car++)
            {
                Tap("Next car");
                Assert.IsTrue(Key("Select car").interactable);
            }
            Tap("Back");
            Tap("Levels");
            yield return null;
            CheckCompletedRoutes();
            Tap("Level 01");
            var full = PlayerPrefs.GetString("Progress");
            yield return Drive(1);
            Assert.IsNull(GameObject.Find("Journal"),"Replay should keep the story optional.");
            Assert.AreEqual(full,PlayerPrefs.GetString("Progress"));
            Tap("Replay story");
            Tap("Skip");
        }

        private static (string,Rect) CheckPage(string page)
        {
            Canvas.ForceUpdateCanvases();
            var picture = GameObject.Find("Journal/Illustration/"+page).GetComponent<RawImage>();
            Assert.IsTrue(picture.isActiveAndEnabled);
            Assert.IsNotNull(picture.texture);
            Assert.AreEqual(1f,picture.color.a);
            Assert.IsTrue(picture.uvRect.width > 0 && picture.uvRect.height > 0);
            AssertTappable("Continue");
            AssertTappable("Skip");
            return (picture.texture.name,picture.uvRect);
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
