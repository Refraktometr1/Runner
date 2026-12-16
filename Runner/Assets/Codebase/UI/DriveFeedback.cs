using CodeBase.Logic;
using CodeBase.Logic.Player;
using UnityEngine;
using UnityEngine.UI;
using static CodeBase.UI.UiKit;

namespace CodeBase.UI
{
    // One reusable graphic. Keep the centre of the car clear while it is protected.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class DriveFeedback : MaskableGraphic
    {
        private PlayerVehicle _car;
        private RoadCourse _course;
        private float _health, _hit = -10, _pickup = -10;

        internal static void Create(Transform hud, PlayerVehicle car, RoadCourse course)
        {
            var view = Fill(hud,"Driving effects").gameObject.AddComponent<DriveFeedback>();
            view.raycastTarget = false;
            view._car = car;
            view._course = course;
            view._health = car.Current;
            car.ChangeHealth += view.Hit;
            course.CoinsChanged += view.Pickup;
            view.enabled = false;
        }

        protected override void OnDestroy()
        {
            if (_car) _car.ChangeHealth -= Hit;
            if (_course) _course.CoinsChanged -= Pickup;
            base.OnDestroy();
        }

        private void Hit()
        {
            if (_car.Current < _health)
            {
                _hit = Time.time;
                enabled = true;
            }
            _health = _car.Current;
        }

        private void Pickup()
        {
            _pickup = Time.time;
            enabled = true;
        }

        private void Update()
        {
            if (!_car || (!_car.IsProtected && Time.time - Mathf.Max(_pickup,_hit) > .42f))
                enabled = false;
            else SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (!_car) return;
            float h = rectTransform.rect.height;
            float impact = Mathf.Clamp01((Time.time-_hit)/.38f);
            var center = new Vector2(0,-.18f*h);
            if (impact < 1)
            {
                var red = new Color32(255,63,44,(byte)(108*(1-impact)));
                var r = rectTransform.rect;
                mesh.AddVert(r.min,red,Vector2.zero);
                mesh.AddVert(new Vector2(r.xMin,r.yMax),red,Vector2.zero);
                mesh.AddVert(r.max,red,Vector2.zero);
                mesh.AddVert(new Vector2(r.xMax,r.yMin),red,Vector2.zero);
                mesh.AddTriangle(0,1,2);
                mesh.AddTriangle(0,2,3);
            }
            if (_car.IsProtected)
            {
                float radius = h*(.162f+.008f*Mathf.Sin(Time.time*14));
                Ring(mesh,center,radius,15,new Color32(27,217,210,112));
                Ring(mesh,center,radius,4,new Color32(185,255,242,255));
            }
            float grab = (Time.time-_pickup)/.42f;
            if (grab < 1) Sparks(mesh,center,grab,h);
        }

        private static void Ring(VertexHelper mesh, Vector2 center, float r, float width, Color32 tint)
        {
            for (int i=0; i<=56; i++)
            {
                float angle = i*Mathf.PI/28;
                Vector2 unit = new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                int k = mesh.currentVertCount;
                mesh.AddVert(center+unit*(r-width/2),tint,Vector2.zero);
                mesh.AddVert(center+unit*(r+width/2),tint,Vector2.zero);
                if (i == 0) continue;
                mesh.AddTriangle(k-2,k-1,k);
                mesh.AddTriangle(k,k-1,k+1);
            }
        }

        private static void Sparks(VertexHelper mesh, Vector2 center, float t, float h)
        {
            for (int i=0; i<8; i++)
            {
                float angle = i*Mathf.PI/4 + .3f;
                var p = center + new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*h*(.08f+.09f*t);
                float size = (1-t)*19;
                int index = mesh.currentVertCount;
                mesh.AddVert(p,Color.white,Vector2.zero);
                for (int n=0; n<=8; n++)
                {
                    float a = n*Mathf.PI/4;
                    var v = new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(n%2 == 0 ? size : size*.35f);
                    mesh.AddVert(p+v,PosterInk.Ink(i%2 == 0 ? 0xffcd23 : 0xfff6bb),Vector2.zero);
                }
                for (int j=1; j<=8; j++) mesh.AddTriangle(index,index+j,index+j+1);
            }
        }
    }
}
