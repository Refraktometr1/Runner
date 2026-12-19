using CodeBase.UI;
using static CodeBase.UI.SpringKit;
using static CodeBase.UI.UiKit;
using UnityEngine;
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
        private bool _protected;

        public static void Create(Transform hud, PlayerVehicle vehicle, RoadCourse course)
        {
            var rect = Top(hud,"Hearts",0,256);
            Plate(Top(hud,"Heart plate",0,256),CandyFace.Style.Ribbon);
            rect.SetAsLastSibling();
            var view = rect.gameObject.AddComponent<VehicleHud>();
            view.raycastTarget = false;
            view._vehicle = vehicle;
            view._course = course;
            Counter(hud, "Level", -304, Cocoa).text = $"LEVEL  {course.Level:00}";
            view._coins = Counter(hud, "Coins", 304, 0xa04a12);
            DriveGuide.Create(hud,course);
            DriveFeedback.Create(hud,vehicle,course);
            course.CoinsChanged += view.RefreshCoins;
            vehicle.ChangeHealth += view.Refresh;
            view.RefreshCoins();
            view.Refresh();
        }

        protected override void OnDestroy()
        {
            if (_vehicle != null)
                _vehicle.ChangeHealth -= Refresh;
            if (_course != null)
                _course.CoinsChanged -= RefreshCoins;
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
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (_vehicle == null)
                return;

            for (int i = 0; i < _vehicle.Max; ++i)
            {
                float x = (i - (_vehicle.Max - 1) * 0.5f) * 76f;
                DrawHeart(mesh, x, 1.16f, new Color32(143, 51, 38, 255));
                Color32 fill = i >= _vehicle.Current ? new Color32(224, 192, 146, 255)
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

        private static RectTransform Top(Transform parent, string name, int x, int width)
        {
            var rect = Box(parent,name,x,-91,width,90);
            SafeAnchor.Attach(rect,.5f,1);
            return rect;
        }

        private static Text Counter(Transform hud, string name, int x, int color)
        {
            var rect = Top(hud,name,x,316);
            Plate(rect,CandyFace.Style.Ribbon);
            var label = Caption(rect,"",0,2,40,color,300);
            label.name = "Value";
            return label;
        }

        private void RefreshCoins() => _coins.text = $"COINS  {_course.Coins} / {_course.TotalCoins}";
    }
}
