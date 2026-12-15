using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CodeBase.Logic.Player
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class VehicleHud : MaskableGraphic
    {
        private static readonly Vector2[] Heart =
        {
            new Vector2(0, -26), new Vector2(-27, 1), new Vector2(-27, 15),
            new Vector2(-17, 25), new Vector2(-8, 25), new Vector2(0, 17),
            new Vector2(8, 25), new Vector2(17, 25), new Vector2(27, 15), new Vector2(27, 1)
        };

        private PlayerVehicle _vehicle;
        private RoadCourse _course;
        private Text _coins;
        private UnityAction _retry;
        private UnityAction _next;
        private bool _protected;
        private bool _showingRetry;

        public static void Create(Transform hud, PlayerVehicle vehicle, RoadCourse course,
            UnityAction retry, UnityAction next)
        {
            var rect = Child(hud, "Hearts", new Vector2(232, 76));
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0, -88f);
            var view = rect.gameObject.AddComponent<VehicleHud>();
            view.raycastTarget = false;
            view._vehicle = vehicle;
            view._course = course;
            view._retry = retry;
            view._next = next;
            Counter(hud, "Level", -300f, Color.white).text = $"LEVEL  {course.Level:00}";
            view._coins = Counter(hud, "Coins", 300f, new Color32(255, 216, 83, 255));
            course.CoinsChanged += view.RefreshCoins;
            course.Finished += view.ShowVictory;
            vehicle.ChangeHealth += view.Refresh;
            view.RefreshCoins();
            view.Refresh();
        }

        protected override void OnDestroy()
        {
            if (_vehicle != null)
                _vehicle.ChangeHealth -= Refresh;
            if (_course != null)
            {
                _course.CoinsChanged -= RefreshCoins;
                _course.Finished -= ShowVictory;
            }
            base.OnDestroy();
        }

        private void Update()
        {
            if (_vehicle != null && _protected != _vehicle.IsProtected)
                Refresh();
        }

        private void Refresh()
        {
            _protected = _vehicle.IsProtected;
            SetVerticesDirty();
            if (_vehicle.Current <= 0 && !_showingRetry)
            {
                _showingRetry = true;
                ShowRetry();
            }
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (_vehicle == null)
                return;

            for (int i = 0; i < _vehicle.Max; ++i)
            {
                float x = (i - (_vehicle.Max - 1) * 0.5f) * 76f;
                DrawHeart(mesh, x, 1.16f, new Color32(12, 31, 47, 235));
                Color32 fill = i >= _vehicle.Current ? new Color32(71, 88, 103, 255)
                    : _protected ? new Color32(87, 229, 201, 255) : new Color32(255, 84, 100, 255);
                DrawHeart(mesh, x, 1f, fill);
            }
        }

        private static void DrawHeart(VertexHelper mesh, float x, float scale, Color32 tint)
        {
            int center = mesh.currentVertCount;
            var offset = new Vector2(x, 0);
            mesh.AddVert(offset, tint, Vector2.zero);
            foreach (Vector2 point in Heart)
                mesh.AddVert(offset + point * scale, tint, Vector2.zero);
            for (int i = 0; i < Heart.Length; ++i)
                mesh.AddTriangle(center, center + 1 + i, center + 1 + (i + 1) % Heart.Length);
        }

        private static Text Counter(Transform hud, string name, float x, Color color)
        {
            var rect = Child(hud, name, new Vector2(304, 76));
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(x, -88);
            var plate = rect.gameObject.AddComponent<Image>();
            plate.color = new Color32(12, 31, 47, 225);
            plate.raycastTarget = false;
            return Label(rect, "Value", 38, 0f, color);
        }

        private void RefreshCoins() => _coins.text = $"COINS  {_course.Coins} / {_course.TotalCoins}";

        private void ShowVictory()
        {
            var overlay = Overlay("Victory");
            Label(overlay, $"Level {_course.Level:00} complete", 68, 146f, Color.white);
            Label(overlay, _coins.text, 46, 44f, _coins.color);
            ActionButton(overlay, "Replay", -206f, _retry);
            ActionButton(overlay, _course.Level == TestCourse.Count ? "Level 1" : "Next level", 206f, _next);
        }

        private void ShowRetry()
        {
            var overlay = Overlay("Defeat");
            Label(overlay, "Out of hearts", 68, 86f, Color.white);
            ActionButton(overlay, "Retry", 0f, _retry);
        }

        private RectTransform Overlay(string name)
        {
            var overlay = Child(transform.parent, name, Vector2.zero);
            overlay.anchorMin = Vector2.zero;
            overlay.anchorMax = Vector2.one;
            overlay.gameObject.AddComponent<Image>().color = new Color32(9, 24, 38, 190);
            overlay.gameObject.AddComponent<CanvasGroup>();
            return overlay;
        }

        private static void ActionButton(RectTransform overlay, string name, float x, UnityAction action)
        {
            var rect = Child(overlay, name, new Vector2(360, 120));
            rect.anchoredPosition = new Vector2(x, -98f);
            var face = rect.gameObject.AddComponent<Image>();
            face.color = new Color32(87, 229, 201, 255);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            Label(rect, name.ToUpperInvariant(), 48, 0f, new Color32(13, 35, 53, 255));
            button.onClick.AddListener(() =>
            {
                overlay.GetComponent<CanvasGroup>().interactable = false;
                action();
            });
        }

        private static Text Label(Transform parent, string caption, int size, float y, Color tint)
        {
            var rect = Child(parent, caption, new Vector2(660f, 108f));
            rect.anchoredPosition = new Vector2(0, y);
            var label = rect.gameObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = size;
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.text = caption;
            label.color = tint;
            label.raycastTarget = false;
            return label;
        }

        private static RectTransform Child(Transform parent, string name, Vector2 size)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.gameObject.layer = parent.gameObject.layer;
            rect.SetParent(parent, false);
            rect.sizeDelta = size;
            return rect;
        }
    }
}
