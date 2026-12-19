using UnityEngine;
using UnityEngine.UI;
using static CodeBase.UI.CandyFace;

namespace CodeBase.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class RouteFace : MaskableGraphic
    {
        internal enum Style { Banner, Locked, Ready, Replay }
        internal Style Look;
        internal int Chapter;

        private static readonly int[] Light = { 0xff8962, 0x91d947, 0x4dbfff, 0xf88acf };
        private static readonly int[] Middle = { 0xf75b3f, 0x4aa843, 0x2585d3, 0xc454ab };
        internal static readonly int[] Edge = { 0x9a3529, 0x2e7035, 0x225385, 0x873769 };

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect = rectTransform.rect;
            float w = rect.width, h = rect.height;
            void Layer(float inset, float y, int top, int bottom) =>
                Round(mesh,new Rect(rect.x+inset,rect.y+inset+y,w-2*inset,h-2*inset),h/2-inset,top,bottom);

            if (Look == Style.Banner)
            {
                Layer(0,-4,Edge[Chapter],Edge[Chapter]);
                Layer(0,0,Edge[Chapter],Edge[Chapter]);
                Layer(4,0,0xfff5bb,Middle[Chapter]);
                Layer(7,-2,Light[Chapter],Middle[Chapter]);
                return;
            }
            if (Look == Style.Ready)
            {
                Layer(0,-6,0xc3561a,0xa74415);
                Layer(0,0,0xd66018,0xef691e);
                Layer(4,0,0xffec86,0xffa92b);
                Layer(8,-1,0xffac30,0xff6426);
                Play(mesh,w/2-46);
            }
            else
            {
                bool locked = Look == Style.Locked;
                Layer(0,-4,0xe3bb81,0xdeb47e);
                Layer(0,0,locked ? 0xe3c592 : 0xf2b554,0xd7ad72);
                Layer(3,0,locked ? 0xfff7dc : 0xfffffb,locked ? 0xf6e4c2 : 0xffefb9);
                if (locked) Padlock(mesh,w/2-44);
            }
            NumberBadge(mesh,-w/2+48);
        }

        private void NumberBadge(VertexHelper mesh, float x)
        {
            var badge = new Rect(x-33,-33,66,66);
            if (Look == Style.Locked)
                Round(mesh,badge,33,0xe5c79e,0xecd3ad);
            else if (Look == Style.Ready)
                Round(mesh,badge,33,0xfffef4,0xffe9ad);
            else
                Round(mesh,badge,33,Light[Chapter],Middle[Chapter]);
        }

        private static void Play(VertexHelper mesh, float x)
        {
            int start = mesh.currentVertCount;
            var white = PosterInk.Ink(0xfffef0);
            mesh.AddVert(new Vector2(x-10,18),white,Vector2.zero);
            mesh.AddVert(new Vector2(x+18,0),white,Vector2.zero);
            mesh.AddVert(new Vector2(x-10,-18),white,Vector2.zero);
            mesh.AddTriangle(start,start+1,start+2);
        }

        private static void Padlock(VertexHelper mesh, float x)
        {
            const int edge = 0x926441;
            Round(mesh,new Rect(x-15,-8,30,33),15,edge,edge);
            Round(mesh,new Rect(x-8,-5,16,23),8,0xfff3d6,0xf7e5c1);
            Round(mesh,new Rect(x-21,-24,42,34),10,edge,edge);
            Round(mesh,new Rect(x-17,-20,34,26),7,0xffdf84,0xf5b346);
            Round(mesh,new Rect(x-5,-10,10,10),5,edge,edge);
            Round(mesh,new Rect(x-3,-15,6,10),3,edge,edge);
        }
    }
}
