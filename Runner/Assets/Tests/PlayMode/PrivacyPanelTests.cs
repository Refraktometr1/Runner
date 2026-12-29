using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using static Runner.PlayModeTests.MenuInput;

namespace Runner.PlayModeTests
{
    public class PrivacyPanelTests
    {
        private readonly DriveFeatureTests _session = new DriveFeatureTests();

        [UnitySetUp]
        public IEnumerator Load() => _session.Load();

        [UnityTearDown]
        public IEnumerator Unload() => _session.Unload();

        [UnityTest]
        public IEnumerator PrivacyPolicyIsReadableOfflineAndReturnsToSettings()
        {
            Tap("Settings");
            yield return null;
            AssertTappable("Privacy policy");
            Tap("Privacy policy");
            yield return null;
            Canvas.ForceUpdateCanvases();
            AssertTappable("Close privacy");
            var policy = Resources.Load<TextAsset>("Hud/Privacy").text.Trim();
            StringAssert.Contains("Milo & Pip",policy);
            StringAssert.Contains("clear the game's storage",policy);
            StringAssert.Contains("refraktometrstudios@gmail.com",policy);
            var body = GameObject.Find("Privacy").GetComponentsInChildren<Text>().Single(t => t.text == policy);
            int minimumPixels = Mathf.FloorToInt(32 * body.pixelsPerUnit);
            Assert.GreaterOrEqual(body.cachedTextGenerator.fontSizeUsedForBestFit,minimumPixels);
            Assert.GreaterOrEqual(body.cachedTextGenerator.characterCountVisible,policy.Length);
            Tap("Close privacy");
            AssertTappable("Close settings");
            Tap("Close settings");
            AssertTappable("Play");
        }
    }
}
