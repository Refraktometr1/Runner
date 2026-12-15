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
            Vector2 half = rectTransform.rect.size * 0.5f;
            Plate(mesh, half, new Color32(160, 244, 230, 225));
            Plate(mesh, half - Vector2.one * 4f, new Color32(13, 35, 53, 245));
            float direction = Right ? 1f : -1f;
            Chevron(mesh, -19f * direction, direction, new Color32(87, 229, 201, 255));
            Chevron(mesh, 19f * direction, direction, Color.white);
        }

        private static void Plate(VertexHelper mesh, Vector2 half, Color32 tint)
        {
            const float cut = 24f;
            float x = half.x, y = half.y;
            Quad(mesh, new Vector2(-x, y - cut), new Vector2(-x + cut, y),
                new Vector2(x - cut, y), new Vector2(x, y - cut), tint);
            Quad(mesh, new Vector2(-x, -y + cut), new Vector2(-x, y - cut),
                new Vector2(x, y - cut), new Vector2(x, -y + cut), tint);
            Quad(mesh, new Vector2(-x + cut, -y), new Vector2(-x, -y + cut),
                new Vector2(x, -y + cut), new Vector2(x - cut, -y), tint);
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
