using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Runner.PlayModeTests
{
    internal static class MenuInput
    {
        internal static Button Key(string name)
        {
            var button = GameObject.Find(name);
            Assert.IsNotNull(button,name);
            return button.GetComponent<Button>();
        }

        internal static void Tap(string name)
        {
            var button = Key(name);
            Assert.IsTrue(button.interactable,name);
            ExecuteEvents.Execute(button.gameObject,new PointerEventData(EventSystem.current),ExecuteEvents.pointerClickHandler);
        }

        internal static void AssertTappable(string name)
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
}
