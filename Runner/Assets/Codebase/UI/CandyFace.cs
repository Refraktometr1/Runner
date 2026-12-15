using UnityEngine;
using UnityEngine.UI;
using static CodeBase.UI.PosterInk;

namespace CodeBase.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class CandyFace : MaskableGraphic
    {
        internal enum Style { Ribbon, Tile, Drive }
        internal Style Look;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var r = rectTransform.rect;
            float w = r.width, h = r.height;
            float radius = Look == Style.Tile ? 45 : h/2;
            float depth = Look == Style.Ribbon ? 5 : 12;
            void Layer(float inset, float y, int top, int bottom) =>
                Round(mesh, new Rect(r.x+inset,r.y+inset+y,w-2*inset,h-2*inset), radius-inset, top, bottom);

            Layer(0,-depth,0x99502b,0x793921);
            Layer(1,0,0x9d5425,0x783925);
            Layer(6,-depth+1,0xffebaf,0xf2ae57);
            Layer(6,0,0xffffff,0xfff4d7);
            if (Look == Style.Drive)
            {
                Layer(13,0,0xffb634,0xd83917);
                Layer(15,5,0xffd64c,0xfe6224);
                Layer(20,5,0xffae23,0xff5728);
                if (w > 2*h) Glint(mesh,w,h);
            }
            else
            {
                Layer(10,0,0xfffef1,0xffe6a4);
                Layer(11,3,0xfffffa,0xfff1cb);
            }
        }

        private static void Glint(VertexHelper mesh, float w, float h)
        {
            float x = -w/2 + h/2;
            float y = h/2-34;
            Round(mesh,new Rect(x,y,77,9),4.5f,0xfff5bd,0xffe998);
            Round(mesh,new Rect(x+85,y,11,9),4.5f,0xfff5bd,0xffe998);
        }

        internal static void Round(VertexHelper mesh, Rect r, float radius, int top, int bottom, Rect uv = default)
        {
            const int steps = 12;
            int first = mesh.currentVertCount;
            Color32 light = Ink(top), shade = Ink(bottom);
            for (int corner=0; corner<4; corner++)
            {
                float cx = corner == 0 || corner == 3 ? r.xMax-radius : r.xMin+radius;
                float cy = corner < 2 ? r.yMax-radius : r.yMin+radius;
                for (int i=0; i<=steps; i++)
                {
                    float angle = (corner + i/(float)steps)*Mathf.PI*.5f;
                    var point = new Vector2(cx+radius*Mathf.Cos(angle),cy+radius*Mathf.Sin(angle));
                    var tint = Color32.Lerp(shade,light,(point.y-r.yMin)/r.height);
                    int index = mesh.currentVertCount;
                    mesh.AddVert(point,tint,Rect.NormalizedToPoint(uv,Rect.PointToNormalized(r,point)));
                    if (index >= first+2) mesh.AddTriangle(first,index,index-1);
                }
            }
        }
    }
}
