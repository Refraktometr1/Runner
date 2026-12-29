using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using static Runner.PlayModeTests.MenuInput;

namespace Runner.PlayModeTests
{
    public class CoinSoundTests
    {
        private readonly DriveFeatureTests _session = new DriveFeatureTests();

        [UnitySetUp]
        public IEnumerator Load() => _session.Load();

        [UnityTearDown]
        public IEnumerator Unload() => _session.Unload();

        [UnityTest]
        public IEnumerator CoinNotesRiseThenResetAtTheNextTrail()
        {
            yield return DriveFeatureTests.Drive();
            var hero = GameObject.Find("Hero(Clone)");
            var course = hero.GetComponent("RoadCourse");
            var count = course.GetType().GetProperty("Coins");
            var voices = GameObject.Find("GameBootstrapper").GetComponents<AudioSource>()
                .Where(source => source.clip && source.clip.name == "Coin").ToArray();
            Assert.AreEqual(2, voices.Length);
            float previous = 0, first = 0;
            float deadline = Time.realtimeSinceStartup + 12f;
            for (int i = 0; i < 6; i++)
            {
                while ((int)count.GetValue(course) <= i)
                {
                    Assert.Less(Time.realtimeSinceStartup, deadline);
                    yield return new WaitForFixedUpdate();
                }
                float pitch = voices[i % 2].pitch;
                if (i == 0) first = pitch;
                if (i == 5) Assert.AreEqual(first, pitch, .001f);
                else if (i > 0) Assert.That(pitch / previous, Is.InRange(1.05f, 1.07f));
                previous = pitch;
                if (i == 4) hero.SendMessage("MoveLeft");
            }
            Tap("Pause");
            for (int i = 0; i < 3; i++) Tap("Effects down");
            foreach (var voice in voices) Assert.Zero(voice.volume);
            Tap("Close settings");
        }
    }
}
