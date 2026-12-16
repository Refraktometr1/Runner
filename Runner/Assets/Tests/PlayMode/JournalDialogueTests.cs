using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using static Runner.PlayModeTests.MenuInput;

namespace Runner.PlayModeTests
{
    public class JournalDialogueTests
    {
        [UnityTest]
        public IEnumerator EachPageIdentifiesItsSpeakerAndShowsTheWholeLine()
        {
            var hud = Object.Instantiate(Resources.Load<GameObject>("Hud/Hud"));
            try
            {
                hud.GetComponent<CanvasScaler>().screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
                var player = System.Type.GetType("CodeBase.UI.StoryPlayer, Assembly-CSharp",true);
                var show = player.GetMethod("Show");
                for (int level=1; level<=16; level++)
                {
                    show.Invoke(null,new object[] { hud.transform,level,null });
                    yield return null;
                    CheckLine(level,1);
                    Tap("Continue");
                    yield return null;
                    CheckLine(level,2);
                    Tap("Skip");
                    yield return null;
                }
            }
            finally
            {
                Object.Destroy(hud);
            }
        }

        private static void CheckLine(int level, int page)
        {
            Canvas.ForceUpdateCanvases();
            var footer = GameObject.Find("Journal/Safe area/Caption");
            var labels = footer.GetComponentsInChildren<Text>();
            string id = $"Level {level}, panel {page}";
            StringAssert.IsMatch($"^(Milo|Pip) +• +{page} / 2$",labels[0].text,id);
            var caption = labels[1];
            Assert.IsNotEmpty(caption.text,id);
            Assert.AreEqual(caption.text.Length,caption.cachedTextGenerator.characterCountVisible,id);
            foreach (char ch in caption.text)
                Assert.IsTrue(caption.font.HasCharacter(ch),id+" missing "+ch);
            if (level == 16 && page == 2) StringAssert.Contains("good morning",caption.text);
        }
    }
}
