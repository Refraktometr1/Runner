using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CodeBase.Logic.Player
{
    public sealed class LaneButton : Button
    {
        private const float ControlScale = 1.4f;
        private RectTransform _rect;
        private bool _right;

        public static void CreatePair(Transform hud, HeroMove hero)
        {
            Create(hud, false, hero.MoveLeft);
            Create(hud, true, hero.MoveRight);
        }

        private static void Create(Transform hud, bool right, UnityAction move)
        {
            var obj = new GameObject(right ? "Move Right" : "Move Left", typeof(RectTransform));
            obj.layer = hud.gameObject.layer;
            obj.transform.SetParent(hud, false);
            var face = obj.AddComponent<LaneButtonFace>();
            face.Right = right;
            var button = obj.AddComponent<LaneButton>();
            button._right = right;
            button._rect = face.rectTransform;
            // Scale the fixed-size chevrons and touch target together, keeping the safe-edge padding.
            button._rect.sizeDelta = new Vector2(196f, 156f);
            button._rect.localScale = Vector3.one * ControlScale;
            Vector2 offset = new Vector2(52f, 48f) + button._rect.sizeDelta * (ControlScale * 0.5f);
            button._rect.anchoredPosition = new Vector2(right ? -offset.x : offset.x, offset.y);
            button.AlignToSafeArea();
            button.targetGraphic = face;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            ColorBlock palette = button.colors;
            palette.pressedColor = new Color(0.45f, 0.95f, 0.82f);
            palette.fadeDuration = 0.05f;
            button.colors = palette;
            button.onClick.AddListener(move);
        }

        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            // Respond on contact. Button handles the pointer type and interactable state.
            base.OnPointerClick(eventData);
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            // Releasing a finger must not trigger a second lane change.
        }

        private void LateUpdate() => AlignToSafeArea();

        private void AlignToSafeArea()
        {
            Rect safe = Screen.safeArea;
            if (safe.width <= 0f || safe.height <= 0f)
                return;

            var anchor = new Vector2((_right ? safe.xMax : safe.xMin) / Screen.width,
                safe.yMin / Screen.height);
            if (_rect.anchorMin != anchor || _rect.anchorMax != anchor)
                _rect.anchorMin = _rect.anchorMax = anchor;
        }
    }
}
