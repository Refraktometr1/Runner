using UnityEngine;

namespace CodeBase.UI
{
    // Anchor only controls. Backgrounds and full-screen effects stay edge to edge.
    public sealed class SafeAnchor : MonoBehaviour
    {
        private RectTransform _item;
        private Vector2 _anchor;

        internal static void Attach(RectTransform item, float x, float y)
        {
            var anchor = item.gameObject.AddComponent<SafeAnchor>();
            anchor._item = item;
            anchor._anchor = new Vector2(x,y);
            anchor.LateUpdate();
        }

        private void LateUpdate()
        {
            var area = Screen.safeArea;
            if (area.width <= 0 || area.height <= 0) return;
            var screen = new Vector2(Screen.width,Screen.height);
            var point = Rect.NormalizedToPoint(area,_anchor)/screen;
            if (_item.anchorMin != point || _item.anchorMax != point)
                _item.anchorMin = _item.anchorMax = point;
        }
    }
}
