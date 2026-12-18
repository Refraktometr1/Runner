using Codebase.Data;
using UnityEngine;
using static CodeBase.Logic.ScenicShapes;

namespace CodeBase.Logic
{
    // Reuse the same meshes throughout a drive. Nothing here owns a collider.
    public sealed class RouteLandmarks : MonoBehaviour
    {
        private Transform _driver, _landmark;
        private readonly Transform[] _beds = new Transform[2];
        private Mesh _feature, _flowers;

        internal void Create(Transform car, int level, Material paint)
        {
            _driver = car;
            int chapter = StageCatalog.Chapter(level);
            var sun = RenderSettings.sun;
            if (!sun) sun = FindFirstObjectByType<Light>();
            if (sun) sun.shadowStrength = .46f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.82f,.90f,1);
            RenderSettings.ambientEquatorColor = new Color(.69f,.72f,.78f);
            RenderSettings.ambientGroundColor = new Color(.58f,.48f,.45f);
            if (chapter == 0) MeadowSky();
            var model = new CourseMeshes();
            if (chapter == 0) Balloon(model);
            if (chapter == 1) Windmill(model);
            if (chapter == 2) Bridge(model);
            if (chapter == 3) BigWheel(model);
            _feature = model.Build(new[] { "Balloon", "Windmill", "Cable bridge", "Sky wheel" }[chapter]);
            _landmark = Place(_feature,paint,84);
            if (chapter == 2) _landmark.localScale = new Vector3(RoadDimensions.WidthScale,1,1);
            // Keep the hubs in the open space below the progress bar as the car approaches.
            if (chapter == 1 || chapter == 3)
            {
                _landmark.localScale = Vector3.one*.78f;
                _landmark.localPosition += Vector3.right*(chapter == 1 ? -2.5f : 2.5f);
            }
            _flowers = Flowers(level);
            for (int i=0; i<_beds.Length; i++) _beds[i] = Place(_flowers,paint,i*136-16);
        }

        private static void MeadowSky()
        {
            var sky = new Color32(161,223,250,255);
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = sky;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = sky;
            RenderSettings.fogStartDistance = 43;
            RenderSettings.fogEndDistance = 106;
        }

        private Transform Place(Mesh mesh, Material paint, float z)
        {
            var part = new GameObject(mesh.name);
            part.transform.SetParent(transform,false);
            part.transform.position = Vector3.forward*z;
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            part.AddComponent<MeshRenderer>().sharedMaterial = paint;
            return part.transform;
        }

        private void LateUpdate()
        {
            if (!_driver) return;
            float z = _driver.position.z;
            if (z > _landmark.position.z+32) _landmark.position += Vector3.forward*384;
            foreach (var bed in _beds)
                if (z > bed.position.z+154) bed.position += Vector3.forward*272;
        }

        private static Mesh Flowers(int level)
        {
            var m = new CourseMeshes();
            int[] petals = { 0xff789a, 0xffefae, 0xffac45, 0xfff6e9, 0xd39df8 };
            var random = new System.Random(917*level);
            for (int i=0; i<15; i++)
            {
                float x = (i%2 == 0 ? 1 : -1)*(level>12 ? 6.72f : 5.24f + RoadDimensions.EdgeOffset);
                float z = i*9+random.Next(5);
                float y = level>12 ? .72f : .31f;
                var green = Tint(i%3 == 0 ? 0x72c552 : 0x299878);
                m.Oval(x,y,z,.58f,.49f,1.25f,green);
                for (int j=0; j<3; j++)
                {
                    float height = y+.54f+random.Next(3)*.12f;
                    float dx = x+(j-1)*.25f;
                    m.Box(dx,height-.19f,z-.3f*j,.053f,.44f,.07f,green);
                    m.Oval(dx,height,z-.3f*j,.19f,.19f,.15f,Tint(petals[(i+level)%5]));
                }
            }
            return m.Build("Flower border");
        }

        private static void Balloon(CourseMeshes m)
        {
            m.Oval(10,11,0,4.6f,5.1f,4.6f,Tint(0xff625c));
            m.Oval(10,11,0,4.79f,2.35f,4.79f,Tint(0xffd653));
            m.Oval(10,11,0,4.84f,.78f,4.84f,Tint(0xfff3d0));
            m.Box(10,4.85f,0,1.95f,1.22f,1.9f,Tint(0xb76933));
            for (int s=-1; s<=1; s+=2)
                m.Stroke(new Vector3(10+s*.84f,5,-.5f),new Vector3(10+s*2,8,-.5f),.15f,0x734636);
        }

        private static void Windmill(CourseMeshes m)
        {
            m.Box(-10,4,0,4.75f,8,4.7f,Tint(0xffefc0));
            m.Oval(-10,8,0,3,2.75f,3,Tint(0xde5242));
            m.Box(-10,2,-2.4f,1.65f,4,.26f,Tint(0x7f4839));
            var center = new Vector3(-10,7.9f,-3.1f);
            for (int i=0; i<4; i++)
            {
                float a = .57f+i*Mathf.PI/2;
                var dir = new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);
                // The shaft, frame and sail meet at shared edges. No decals compete for depth.
                var start = center+dir*1.6f;
                var inner = center+dir*2;
                var tip = center+dir*5.7f;
                var side = Vector3.Cross(Vector3.forward,dir)*.55f;
                m.Stroke(center+dir*.5f,start,.35f,0x774732);
                m.Stroke(start,inner,1.28f,0xfc9b3a);
                m.Stroke(inner-side,tip-side,.18f,0xfc9b3a);
                m.Stroke(inner+side,tip+side,.18f,0xfc9b3a);
                m.Stroke(inner,tip,.92f,0xfffee2);
                m.Stroke(tip,center+dir*6,1.28f,0xfc9b3a);
            }
            m.Oval(-10,7.9f,-3.27f,.84f,.84f,.45f,Tint(0xf45540));
        }

        private static void Bridge(CourseMeshes m)
        {
            for (int s=-1; s<=1; s+=2)
            {
                m.Box(6.65f*s,7,0,1.2f,14,1.5f,Tint(0xe9543e));
                m.Box(6.65f*s,14,0,1.27f,.68f,1.58f,Tint(0xffd94e));
                for (int k=1; k<=5; k++)
                for (int d=-1; d<=1; d+=2)
                {
                    float x = s*6.4f;
                    var p = new Vector3(x,13,0);
                    var q = new Vector3(x,1,d*k*5);
                    // Reverse winding makes the cable visible from either side with backface culling.
                    var w = Vector3.right*.17f;
                    m.Quad(p-w,p+w,q+w,q-w,Tint(0xffedd7));
                    m.Quad(p+w,p-w,q-w,q+w,Tint(0xffedd7));
                }
            }
            for (int y=9; y<=12; y+=3) m.Box(0,y,0,13,.82f,1.43f,Tint(0xe9543e));
        }

        private static void BigWheel(CourseMeshes m)
        {
            var center = new Vector3(12,10,0);
            var previous = center+Vector3.right*6.7f;
            for (int i=1; i<=16; i++)
            {
                float a = i*Mathf.PI/8;
                var p = center+new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*6.7f;
                m.Stroke(previous,p,.38f,0xfff5a5);
                var inset = Vector3.forward*.15f;
                m.Stroke(center+inset,p+inset,.2f,0xffbad3);
                m.Oval(p.x,p.y,-.3f,.78f,.78f,.76f,Tint(i%2 == 0 ? 0xfe5184 : 0x79f5fb));
                previous = p;
            }
            m.Oval(12,10,-.3f,1.21f,1.21f,.84f,Tint(0xffdf4b));
            var support = center+Vector3.forward*.42f;
            for (int s=-1; s<=1; s+=2) m.Stroke(support,new Vector3(12+3*s,0,support.z),.64f,0xb27fd3);
        }

        private void OnDestroy()
        {
            Destroy(_flowers);
            Destroy(_feature);
        }
    }
}
