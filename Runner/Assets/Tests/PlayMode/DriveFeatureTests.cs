using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using static Runner.PlayModeTests.MenuInput;

namespace Runner.PlayModeTests
{
    public class DriveFeatureTests
    {
        private readonly CampaignTests _session = new CampaignTests();
        private readonly string[] _keys = { "Runner.Music", "Runner.Effects", "Runner.FrameRate" };
        private readonly int[] _original = new int[3];
        private bool _paused;

        [UnitySetUp]
        public IEnumerator Load()
        {
            _paused = AudioListener.pause;
            for (int i=0; i<_keys.Length; i++)
            {
                _original[i] = PlayerPrefs.GetInt(_keys[i],-1);
                PlayerPrefs.DeleteKey(_keys[i]);
            }
            yield return _session.StartGame();
        }

        [UnityTearDown]
        public IEnumerator Unload()
        {
            for (int i=0; i<_keys.Length; i++)
            {
                if (_original[i] < 0) PlayerPrefs.DeleteKey(_keys[i]);
                else PlayerPrefs.SetInt(_keys[i],_original[i]);
            }
            AudioListener.pause = _paused;
            yield return _session.Cleanup();
        }

        [UnityTest]
        public IEnumerator MusicEffectsAndInterruptionsRespectPause()
        {
            yield return null;
            Canvas.ForceUpdateCanvases();
            AssertTappable("Settings");
            Tap("Settings");
            Assert.IsNull(GameObject.Find("Exit game"));
            for (int i=0; i<3; i++) Tap("Music down");
            Tap("Effects down");
            Tap("Frame rate down");
            Tap("Close settings");
            Assert.AreEqual(0,PlayerPrefs.GetInt(_keys[0]));
            Assert.AreEqual(2,PlayerPrefs.GetInt(_keys[1]));
            int memory = SystemInfo.systemMemorySize;
            Assert.AreEqual(memory > 0 && memory <= 3072 ? 60 : 30,PlayerPrefs.GetInt(_keys[2]));
            yield return Drive();
            var audio = GameObject.Find("GameBootstrapper").GetComponents<AudioSource>();
            var music = audio.Single(a => a.clip && a.clip.name == "Suburbs");
            Assert.AreEqual(0,music.volume);
            var motor = audio.Single(a => a.clip && a.clip.name == "Engine");
            Assert.IsTrue(motor.loop);
            var hud = GameObject.Find("Hud(Clone)");
            AssertTappable("Pause");
            AssertTappable("Exit level");
            Tap("Pause");
            Assert.AreEqual(0,Time.timeScale);
            yield return null;
            Canvas.ForceUpdateCanvases();
            AssertTappable("Close settings");
            Tap("Close settings");
            hud.SendMessage("OnApplicationPause",true);
            hud.SendMessage("OnApplicationPause",false);
            Assert.AreEqual(0,Time.timeScale);
            Assert.IsTrue(AudioListener.pause);
            var body = GameObject.Find("Hero(Clone)").GetComponent<Rigidbody>();
            var position = body.position;
            yield return new WaitForSecondsRealtime(.15f);
            Assert.AreEqual(position,body.position);
            Canvas.ForceUpdateCanvases();
            AssertTappable("Music up");
            Tap("Music up");
            Tap("Close settings");
            Assert.Greater(music.volume,0);
            Assert.IsFalse(AudioListener.pause);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.Greater(body.position.z,position.z);
        }

        [UnityTest]
        public IEnumerator PauseCanCancelQuitAndReturnToTheMenu()
        {
            yield return Drive();
            Tap("Pause");
            yield return null;
            AssertTappable("Exit game");
            Tap("Exit game");
            yield return null;
            AssertTappable("Confirm quit");
            AssertTappable("Cancel quit");
            Tap("Cancel quit");
            Assert.IsNull(GameObject.Find("Confirm quit"));
            Assert.AreEqual(0, Time.timeScale);
            Assert.IsTrue(AudioListener.pause);
            AssertTappable("Leave drive");
            Tap("Leave drive");
            float deadline = Time.realtimeSinceStartup + 15f;
            while (!GameObject.Find("Main menu"))
            {
                Assert.Less(Time.realtimeSinceStartup, deadline);
                yield return null;
            }
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(AudioListener.pause);
            // Let the new HUD finish its first layout before raycasting the play button.
            yield return null;
            Canvas.ForceUpdateCanvases();
            AssertTappable("Play");
            yield return Drive();
            AssertTappable("Pause");
        }

        [UnityTest]
        public IEnumerator FirstDriveReactsToCoinsSteeringAndDamage()
        {
            yield return Drive();
            var hero = GameObject.Find("Hero(Clone)");
            hero.SendMessage("BeginAttempt",3);
            var bar = GameObject.Find("Level progress/Distance").GetComponent<RectTransform>();
            var feedback = GameObject.Find("Driving effects").GetComponent<Graphic>();
            var lesson = GameObject.Find("First drive/Label").GetComponent<Text>();
            yield return new WaitForSeconds(1.3f);
            StringAssert.Contains("70%",lesson.text);
            Assert.IsTrue(feedback.enabled);
            Assert.Greater(bar.rect.width,0);
            Canvas.ForceUpdateCanvases();
            Assert.Greater(feedback.GetComponent<CanvasRenderer>().GetMesh().vertexCount,0,"Missing coin sparks");
            hero.SendMessage("TakeDamage",1f);
            yield return new WaitForSeconds(1f);
            Assert.IsTrue(feedback.enabled);
            Canvas.ForceUpdateCanvases();
            Assert.Greater(feedback.GetComponent<CanvasRenderer>().GetMesh().vertexCount,0,"Missing shield");
            StringAssert.Contains("Tap left",lesson.text);
            Key("Move Left").onClick.Invoke();
            yield return new WaitForSeconds(.65f);
            Assert.IsFalse(feedback.enabled);
            StringAssert.Contains("Stay",lesson.text);
            hero.SendMessage("TakeDamage",1f);
            yield return null;
            AssertTappable("Retry");
            Assert.IsTrue(GameObject.Find("GameBootstrapper").GetComponents<AudioSource>()
                .Any(a => a.clip && a.clip.name == "Loss" && !a.loop));
        }

        internal static IEnumerator Drive()
        {
            Tap("Play");
            float deadline = Time.realtimeSinceStartup+20;
            while (!GameObject.Find("Road course"))
            {
                Assert.Less(Time.realtimeSinceStartup,deadline);
                yield return null;
            }
            yield return null;
        }

        [Test]
        public void OfflineAudioBankHasDistinctPlayableClips()
        {
            var clips = new System.Collections.Generic.HashSet<AudioClip>();
            foreach (var name in new[] { "Suburbs", "Countryside", "Highway", "Sunset",
                         "Engine", "Tap", "Coin", "Impact", "Win", "Loss" })
            {
                var clip = Resources.Load<AudioClip>("Audio/"+name);
                Assert.IsNotNull(clip,name);
                Assert.IsTrue(clips.Add(clip),name);
                Assert.Greater(clip.length,clips.Count <= 4 ? 25f : .1f,name);
            }
        }

        [TestCase(1,0,1)]
        [TestCase(2,0,1)]
        [TestCase(3,6,2)]
        [TestCase(4,14,2)]
        [TestCase(5,24,3)]
        public void SavedSelectionHonorsExactStarThreshold(int car, int threshold, int hearts)
        {
            var vehicle = GameObject.Find("Hero(Clone)").GetComponent("PlayerVehicle");
            var load = vehicle.GetType().GetMethod("LoadProgress");
            var progressType = load.GetParameters()[0].ParameterType;
            for (int stars=Mathf.Max(0,threshold-1); stars<=threshold+1; stars++)
            {
                int[] awards = new int[16];
                for (int i=0; i<stars; i++) awards[i/3] |= 1 << (i%3);
                string data = "{\"SelectedCar\":"+car+",\"Campaign\":{\"Awards\":["+string.Join(",",awards)+"]}}";
                var progress = JsonUtility.FromJson(data,progressType);
                load.Invoke(vehicle,new[] { progress });
                bool unlocked = stars >= threshold;
                Assert.AreEqual(unlocked ? car : 1,progressType.GetField("SelectedCar").GetValue(progress));
                Assert.AreEqual(unlocked ? hearts : 1,vehicle.GetType().GetProperty("Max").GetValue(vehicle));
            }
        }
    }
}
