using CodeBase.UI;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.Logic.Player
{
    // Draw the touch controls in canvas units so the icons need no font or sprite atlas.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LaneButtonFace : MaskableGraphic
    {
        public bool Right { get; set; }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect = rectTransform.rect;
            CandyFace.Round(mesh,rect,64,0x8b4828,0x753922);
            rect.size -= Vector2.one*12;
            rect.center = Vector2.zero;
            CandyFace.Round(mesh,rect,58,0xfffdee,0xffd584);
            rect.size -= Vector2.one*16;
            rect.center = Vector2.zero;
            CandyFace.Round(mesh,rect,50,0x65dbc0,0x128478);
            float direction = Right ? 1f : -1f;
            Chevron(mesh,-19f*direction,direction,new Color32(179,255,225,255));
            Chevron(mesh,19f*direction,direction,Color.white);
        }

        private static void Chevron(VertexHelper mesh, float x, float direction, Color32 tint)
        {
            Vector2 inner = new Vector2(x + direction * 6f, 0f);
            Vector2 outer = new Vector2(x + direction * 30f, 0f);
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Quad(mesh, inner, new Vector2(x - direction * 28f, sign * 38f),
                    new Vector2(x - direction * 4f, sign * 38f), outer, tint);
            }
        }

        private static void Quad(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color32 tint)
        {
            int start = mesh.currentVertCount;
            mesh.AddVert(a, tint, Vector2.zero);
            mesh.AddVert(b, tint, Vector2.zero);
            mesh.AddVert(c, tint, Vector2.zero);
            mesh.AddVert(d, tint, Vector2.zero);
            mesh.AddTriangle(start, start + 1, start + 2);
            mesh.AddTriangle(start, start + 2, start + 3);
        }
    }
}
