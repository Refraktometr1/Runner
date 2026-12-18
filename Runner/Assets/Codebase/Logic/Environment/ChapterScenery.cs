using Codebase.Data;
using UnityEngine;

namespace CodeBase.Logic
{
    public sealed class ChapterScenery : MonoBehaviour
    {
        private const int Length = 96;
        private readonly Transform[] _tiles = new Transform[3];
        private Transform _hero;
        private Mesh _mesh;
        private Material _paint;

        public void Construct(Transform hero, int level)
        {
            _hero = hero;
            int district = StageCatalog.Chapter(level);
            var sky = district == 1 ? new Color32(146,216,216,255) :
                district == 2 ? new Color32(148,179,216,255) : new Color32(250,143,109,255);
            var camera = Camera.main;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = sky;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 40f;
            RenderSettings.fogEndDistance = 104f;
            RenderSettings.fogColor = sky;
            _mesh = MakeTile(district,level);
            _paint = new Material(Resources.Load<Shader>("Shaders/CurvedUnlit"));
            for (int i = 0; i < _tiles.Length; i++)
            {
                var tile = new GameObject(StageCatalog.Districts[district]);
                tile.transform.SetParent(transform,false);
                tile.transform.position = Vector3.forward * (i*Length-24);
                tile.AddComponent<MeshFilter>().sharedMesh = _mesh;
                tile.AddComponent<MeshRenderer>().sharedMaterial = _paint;
                _tiles[i] = tile.transform;
            }
        }

        private void LateUpdate()
        {
            foreach (Transform tile in _tiles)
                if (_hero.position.z > tile.position.z + Length + 18)
                    tile.position += Vector3.forward * (Length * _tiles.Length);
        }

        private static Mesh MakeTile(int district, int level)
        {
            var mesh = new CourseMeshes();
            var random = new System.Random(933*level);
            int verge = district == 1 ? 0x9fbd54 : district == 2 ? 0x748198 : 0x886888;
            for (int side = -1; side <= 1; side+=2)
            for (int z = 4; z < Length; z+=8)
            {
                mesh.Box(side*21,-.36f,z,33,.54f,8,Tint(verge));
                // The approach crosses the tile seam. Reserve both sides of it for the landmark.
                bool opening = z <= 20 || z >= Length-16;
                if (district == 1) Field(mesh,side,z,random,side == -1 && opening);
                if (district == 2) Highway(mesh,side,z);
                if (district == 3) City(mesh,side,z,random,side == 1 && opening);
            }
            return mesh.Build(StageCatalog.Districts[district]);
        }

        private static Color32 Tint(int rgb) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);

        private static void Field(CourseMeshes m, int side, int z, System.Random r, bool opening)
        {
            float fence = side*(6 + RoadDimensions.EdgeOffset);
            m.Box(fence,.47f,z,.22f,.32f,8,Tint(0xffdc95));
            m.Box(fence,.44f,z,.32f,1.18f,.36f,Tint(0xae6946));
            if (opening) return;
            m.Box(side*17,0,z,14,.32f,7.8f,Tint(0xf5b951));
            float x = side*r.Next(8,16);
            m.Box(x,1,z,.48f,2.3f,.48f,Tint(0x7c4a39));
            for (int layer=0; layer<3; layer++)
            {
                float width = 2.1f-layer*.41f;
                var p = new Vector3(x,1+layer*1.28f,z);
                Vector3 top = p + Vector3.up*(3.1f+width*.4f);
                Vector3 left = p-Vector3.right*width, right = p+Vector3.right*width;
                Vector3 front = p-Vector3.forward*width, rear = p+Vector3.forward*width;
                m.Triangle(left,top,front,Tint(0x275949));
                m.Triangle(front,top,right,Tint(0x33866c));
                m.Triangle(right,top,rear,Tint(0x206456));
                m.Triangle(rear,top,left,Tint(0x469866));
            }
            if (z%32 == 4) m.Box(side*8,.68f,z,2.4f,1.55f,2,Tint(0xf6ce6a));
        }

        private static void Highway(CourseMeshes m, int s, int z)
        {
            float rail = s*(5.7f + RoadDimensions.EdgeOffset);
            m.Box(rail,.6f,z,.38f,.68f,8,Tint(0xbbcddd));
            m.Box(rail,.39f,z,.42f,1.32f,.32f,Tint(0x3b526e));
            m.Box(rail,1,z-.18f,.34f,.21f,.08f,Tint(0xff8639));
            m.Box(s*14,0,z,12,.31f,8,Tint(0x46495b));
            m.Box(s*14,.18f,z,.27f,.06f,4,Tint(0xffefbf));
            if (z%24 == 4)
            {
                m.Box(s*7,4,z,.24f,8,.24f,Tint(0x425066));
                m.Box(s*6,8,z,2.3f,.27f,.46f,Tint(0xfff0ae));
            }
            if (z != 60) return;
            m.Box(s*8,5,z,1,10,3,Tint(0x435068));
            m.Box(s*10,10,z,20,1.5f,6,Tint(0x758598));
            m.Box(s*10,11,z,20,.7f,6,Tint(0xffac49));
        }

        private static void City(CourseMeshes m, int s, int z, System.Random r, bool opening)
        {
            float inset = RoadDimensions.EdgeOffset;
            m.Box(s*(7+inset/2),.14f,z,4-inset,.5f,8,Tint(0xd79581));
            if (opening) return;
            float height = r.Next(5,21);
            int color = z%24 == 4 ? 0x98699c : 0x736393;
            m.Box(s*13,height/2,z,9,height,7.3f,Tint(color));
            m.Box(s*21,height*.7f,z,6,height*1.4f,7.9f,Tint(0x985673));
            m.Box(s*13,height,z,9.4f,.36f,7.6f,Tint(0xff9065));
            for (int y=2; y<height-1; y+=3)
            {
                int light = r.Next(2)==1 ? 0xffc57d : 0xde7870;
                m.Box(s*8.46f,y,z,.17f,.81f,5.6f,Tint(light));
                m.Box(s*12,y,z-3.68f,4,.81f,.15f,Tint(light));
            }
            if (z%16 != 4) return;
            m.Box(s*6,2.5f,z,.25f,5,.25f,Tint(0x322c43));
            m.Box(s*6,5,z,.83f,1,.83f,Tint(0xffefab));
        }

        private void OnDestroy()
        {
            Destroy(_mesh);
            Destroy(_paint);
        }
    }
}
