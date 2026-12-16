using CodeBase.Logic;
using UnityEngine;
using UnityEngine.UI;
using static CodeBase.UI.UiKit;
using static CodeBase.UI.SpringKit;

namespace CodeBase.UI
{
    public sealed class DriveGuide : MonoBehaviour
    {
        private RoadCourse _course;
        private RectTransform _marker, _bar;
        private Text _hint;
        private float _leftGate, _rightGate;

        internal static void Create(Transform hud, RoadCourse course)
        {
            var rail = Box(hud,"Level progress",0,-176,856,36);
            SafeAnchor.Attach(rail,.5f,1);
            Plate(rail,CandyFace.Style.Ribbon);
            var view = rail.gameObject.AddComponent<DriveGuide>();
            view._course = course;
            view._bar = Box(rail,"Distance",16,1,0,14);
            view._bar.anchorMin = view._bar.anchorMax = view._bar.pivot = new Vector2(0,.5f);
            Paint(view._bar,0x24b692);
            view._marker = Box(rail,"Car",-412,0,67,67);
            Icon(view._marker,1,0,0,67);
            Icon(rail,3,412,0,56);
            if (course.Level == 1) view.Teach(hud);
        }

        private void Teach(Transform hud)
        {
            foreach (var item in TestCourse.Layout(1))
            {
                if (item.Type != TestCourse.Kind.Barricade) continue;
                if (_leftGate == 0) _leftGate = item.Distance;
                else { _rightGate = item.Distance; break; }
            }
            var note = Box(hud,"First drive",0,103,738,92);
            SafeAnchor.Attach(note,.5f,0);
            Plate(note,CandyFace.Style.Ribbon);
            _hint = Caption(note,"Follow the coins to change lanes",0,1,40,Cocoa,710);
        }

        private void Update()
        {
            if (!_course) return;
            float width = 824 * _course.Progress;
            _marker.anchoredPosition = new Vector2(width-412,0);
            _bar.sizeDelta = new Vector2(width,14);
            if (!_hint) return;
            Vector3 p = _course.transform.position;
            if (p.z > _rightGate + 42 || !_course.GetComponent<CodeBase.Logic.Player.HeroMove>().enabled)
                Clear((RectTransform)_hint.transform.parent);
            else if (p.z > _leftGate + 18)
                _hint.text = p.x < -1 ? "Tap right to return to the middle" :
                    p.x > 1 ? "Tap left to return to the middle" : "Nice! Keep following the coins";
            else if (p.z > 104)
                _hint.text = p.x > -2 ? "Tap left to dodge the barrier" : "Perfect! Stay in this lane";
            else if (_course.Coins > 0) _hint.text = "Great! Collect 70% for a star";
        }
    }
}
