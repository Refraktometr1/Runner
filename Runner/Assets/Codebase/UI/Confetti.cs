using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class Confetti : MaskableGraphic
    {
        private static readonly int[] Colors = { 0xff8258, 0xffcf29, 0x39d6a4, 0x5fcfff, 0xf379c5 };
        private float _time;

        internal static void Drop(Transform parent)
        {
            var shower = UiKit.Fill(parent,"Confetti").gameObject.AddComponent<Confetti>();
            shower.raycastTarget = false;
        }

        private void Update()
        {
            _time += Time.unscaledDeltaTime;
            if (_time > 3f) Destroy(gameObject);
            else SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var r = rectTransform.rect;
            for (int i=0; i<112; i++)
            {
                float t = _time - i%13*.07f;
                if (t < 0) continue;
                float x = Mathf.Repeat(i*.618f,1)*r.width + r.x + 78*Mathf.Sin(t*3+i);
                float y = r.yMax + 22 - r.height*t*(.35f+.09f*t+.025f*(i%9));
                var p = new Vector2(x,y);
                var a = new Vector2(Mathf.Cos(i+t*5),Mathf.Sin(i+t*5))*12;
                var b = Vector2.Perpendicular(a)*(.45f*Mathf.Cos(9*t+i));
                var tint = PosterInk.Ink(Colors[i%Colors.Length]);
                int k = mesh.currentVertCount;
                mesh.AddVert(p-a-b,tint,Vector2.zero);
                mesh.AddVert(p-a+b,tint,Vector2.zero);
                mesh.AddVert(p+a+b,tint,Vector2.zero);
                mesh.AddVert(p+a-b,tint,Vector2.zero);
                mesh.AddTriangle(k,k+1,k+2);
                mesh.AddTriangle(k,k+2,k+3);
            }
        }
    }
}
