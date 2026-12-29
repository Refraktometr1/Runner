using System.Collections.Generic;
using UnityEngine;

namespace CodeBase.Logic
{
    // One vertex-colored mesh per prop type, shared across the whole route.
    internal sealed class CourseMeshes
    {
        private static readonly Color32 Navy = new Color32(12, 29, 47, 255);
        private static readonly Color32 White = new Color32(255, 250, 234, 255);
        private static readonly Color32 Gold = new Color32(255, 182, 12, 255);
        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Color32> _colors = new List<Color32>();
        private readonly List<int> _indices = new List<int>();

        public static Mesh Coin()
        {
            var mesh = new CourseMeshes();
            var amber = new Color32(219, 81, 4, 255);
            var shine = new Color32(255, 240, 107, 255);
            var center = new Vector3(0, 1.3f, -0.12f);
            var depth = Vector3.forward * 0.24f;
            const int sides = 12;
            Vector3 Point(int i)
            {
                float angle = i * 2f * Mathf.PI / sides;
                return new Vector3(Mathf.Sin(angle), Mathf.Cos(angle), 0);
            }

            for (int i = 0; i < sides; ++i)
            {
                Vector3 a = Point(i), b = Point(i + 1);
                Vector3 rimA = center + a * 0.66f, rimB = center + b * 0.66f;
                Vector3 faceA = center + a * 0.51f, faceB = center + b * 0.51f;
                mesh.Quad(rimA, rimA + depth, rimB + depth, rimB, i < 3 || i >= 9 ? Gold : amber);
                mesh.Quad(faceA, rimA, rimB, faceB, i < 4 || i >= 9 ? shine : amber);
                mesh.Triangle(center, faceA, faceB, Gold);
                mesh.Triangle(center + depth, rimB + depth, rimA + depth, amber);
            }

            var stamp = center + Vector3.back * 0.02f;
            Vector3 up = Vector3.up * 0.39f, right = Vector3.right * 0.24f;
            mesh.Triangle(stamp - right, stamp + up, stamp - up, shine);
            mesh.Triangle(stamp - up, stamp + up, stamp + right, amber);
            return mesh.Build("Coin");
        }

        public static Mesh Barricade()
        {
            var mesh = new CourseMeshes();
            var coral = new Color32(247, 55, 25, 255);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 0.84f;
                mesh.Box(x, 0.13f, 0, 0.5f, 0.26f, 0.96f, Navy);
                mesh.Box(x, 0.87f, 0, 0.24f, 1.54f, 0.28f, Navy);
                mesh.Box(x,1.63f,0,.44f,.12f,.4f,Navy);
                mesh.Oval(x,1.78f,0,.18f,.19f,.18f,Gold);
                mesh.Box(x,1.8f,-.17f,.17f,.14f,.05f,White);
            }

            mesh.Box(0, 0.92f, -0.18f, 2.38f, 1.1f, 0.24f, Navy);
            mesh.Box(0, 0.92f, -0.31f, 2.26f, 0.92f, 0.06f, coral);
            for (int i = 0; i < 3; i++)
            {
                var start = new Vector3(-1.11f + i * 0.75f, 0.46f, -0.35f);
                var end = start + new Vector3(0.39f, 0.92f, 0);
                Vector3 stripe = Vector3.right * 0.32f;
                mesh.Quad(start, end, end + stripe, start + stripe, White);
            }
            mesh.Box(0,.92f,-.37f,.52f,.86f,.04f,Navy);
            mesh.Box(0,1.05f,-.41f,.14f,.42f,.06f,White);
            mesh.Box(0,.69f,-.41f,.15f,.15f,.06f,White);
            return mesh.Build("Barricade");
        }

        public static Mesh Finish()
        {
            var mesh = new CourseMeshes();
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 4.55f;
                mesh.Box(x, 2.4f, 0, 0.36f, 4.8f, 0.52f, Navy);
                mesh.Box(x, 2.4f, -0.27f, 0.19f, 4.8f, 0.05f, Gold);
            }
            mesh.Box(0, 4.45f, 0, 9.8f, 1.24f, 0.64f, Gold);
            for (int i = 0; i < 18; i++)
            for (int row = 0; row < 2; row++)
            {
                float x = -4.25f + i * 0.5f;
                Color32 color = (i + row) % 2 == 0 ? Navy : White;
                mesh.Box(x, 4.2f + row * 0.5f, -0.34f, 0.5f, 0.5f, 0.04f, color);
                mesh.Box(x, 0.045f, row * 0.5f - 0.25f, 0.5f, 0.05f, 0.5f, color);
            }
            mesh.Box(0,5.07f,0,10,.15f,.74f,White);
            for (int s=-1; s<=1; s+=2)
            {
                float x = s*4.7f;
                mesh.Box(x,2.94f,0,.14f,5.88f,.14f,Navy);
                for (int i=0; i<3; i++)
                {
                    Color32 color = new[] { new Color32(250,78,76,255), Gold, new Color32(35,208,166,255) }[i];
                    float offset = i==1 ? .62f : .17f;
                    mesh.Oval(x+s*offset,5.4f+i*.49f,0,.48f,.61f,.48f,color);
                    mesh.Oval(x+s*offset-.16f,5.62f+i*.49f,-.37f,.085f,.12f,.06f,White);
                }
                for (int i=0; i<4; i++)
                {
                    float dx = x+s*i*.9f;
                    mesh.Triangle(new Vector3(dx,4,0),new Vector3(dx+s*.91f,4,0),
                        new Vector3(dx+s*.45f,3.16f,0),i%2 == 0 ? Gold : White);
                }
            }
            return mesh.Build("Finish");
        }

        internal void Box(float x, float y, float z, float width, float height, float depth, Color32 color)
        {
            var a = new Vector3(x - width / 2, y - height / 2, z - depth / 2);
            Vector3 b = a + Vector3.up * height, c = b + Vector3.right * width, d = a + Vector3.right * width;
            Vector3 back = Vector3.forward * depth;
            Color32 shade = (Color)color * new Color(0.81f, 0.82f, 0.87f);
            Quad(a, b, c, d, color);
            Quad(d + back, c + back, b + back, a + back, shade);
            Quad(a + back, b + back, b, a, shade);
            Quad(d, c, c + back, d + back, shade);
            Quad(b, b + back, c + back, c, color);
            Quad(a, d, d + back, a + back, shade);
        }

        internal void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color32 color)
        {
            Triangle(a, b, c, color);
            Triangle(a, c, d, color);
        }

        internal void Triangle(Vector3 a, Vector3 b, Vector3 c, Color32 color)
        {
            int index = _vertices.Count;
            _vertices.Add(a);
            _vertices.Add(b);
            _vertices.Add(c);
            for (int i = 0; i < 3; i++)
            {
                _colors.Add(color);
                _indices.Add(index + i);
            }
        }

        internal Mesh Build(string name)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(_vertices);
            mesh.SetColors(_colors);
            mesh.SetTriangles(_indices, 0);
            return mesh;
        }
    }
}
