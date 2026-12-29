using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.UI
{
    // Coordinates on a 1600 x 900 illustration, with the origin at the bottom left.
    internal sealed class PosterInk
    {
        private readonly VertexHelper _mesh;
        private readonly Rect _bounds;

        public PosterInk(VertexHelper mesh, Rect bounds)
        {
            _mesh = mesh;
            _bounds = bounds;
        }

        public static Color32 Ink(int hex) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);

        public void Shape(int color, params float[] xy)
        {
            int start = _mesh.currentVertCount;
            for (int i = 0; i < xy.Length; i += 2)
            {
                Point(xy[i], xy[i+1], color);
                if (i >= 4) _mesh.AddTriangle(start, start+i/2-1, start+i/2);
            }
        }

        public void Block(int color, float x, float y, float width, float height) =>
            Shape(color, x,y, x,y+height, x+width,y+height, x+width,y);

        public void Gradient(int low, int high, float y, float height)
        {
            int start = _mesh.currentVertCount;
            Point(0,y,low);
            Point(0,y+height,high);
            Point(1600,y+height,high);
            Point(1600,y,low);
            _mesh.AddTriangle(start,start+1,start+2);
            _mesh.AddTriangle(start,start+2,start+3);
        }

        public void Oval(int color, float x, float y, float w, float h)
        {
            int start = _mesh.currentVertCount;
            for (int i = 0; i < 48; i++)
            {
                float t = i * Mathf.PI / 24;
                Point(x+w*Mathf.Cos(t), y+h*Mathf.Sin(t), color);
                if (i >= 2) _mesh.AddTriangle(start,start+i-1,start+i);
            }
        }

        private void Point(float x, float y, int hex) =>
            _mesh.AddVert(new Vector2(_bounds.xMin + x * _bounds.width / 1600,
                _bounds.yMin + y * _bounds.height / 900), Ink(hex), Vector2.zero);
    }
}
