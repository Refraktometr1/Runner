using UnityEngine;

namespace CodeBase.Logic
{
    internal static class ScenicShapes
    {
        internal static Color32 Tint(int rgb) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);

        internal static void Oval(this CourseMeshes mesh, float x, float y, float z,
            float w, float h, float d, Color32 tint)
        {
            Vector3 Point(int i, int j)
            {
                float a = i*Mathf.PI*.25f;
                float b = j*Mathf.PI*.25f;
                return new Vector3(x+w*Mathf.Cos(a)*Mathf.Cos(b),y+h*Mathf.Sin(b),z+d*Mathf.Sin(a)*Mathf.Cos(b));
            }
            for (int j=-2; j<2; j++)
            for (int i=0; i<8; i++)
            {
                Color32 color = Color.Lerp(tint,j<0 ? new Color(.27f,.22f,.38f) : Color.white,
                    j<0 ? -.12f*j : .14f*j);
                mesh.Quad(Point(i,j),Point(i,j+1),Point(i+1,j+1),Point(i+1,j),color);
            }
        }

        internal static void Stroke(this CourseMeshes mesh, Vector3 p, Vector3 q, float width, int rgb)
        {
            var normal = Vector3.Cross(Vector3.forward,q-p).normalized*width*.5f;
            mesh.Quad(p-normal,p+normal,q+normal,q-normal,Tint(rgb));
        }
    }
}
