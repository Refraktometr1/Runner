using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class GarageStand : MaskableGraphic
    {
        private const int Sides = 96;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            // The stand faces up. Local Z measures depth below the tyres.
            Ring(mesh,.96f,.22f,0x934727);
            Ring(mesh,1f,.16f,0xd67532);
            Ring(mesh,1f,.075f,0xffbb49);
            Ring(mesh,.993f,.048f,0xfff6b4);
            Ring(mesh,.975f,.026f,0xffe387);
            Ring(mesh,.932f,.02f,0xf9ab42);
            Ring(mesh,.928f,.019f,0xfffcdd);
            Ring(mesh,.899f,.016f,0xfff5ce);
            Ring(mesh,.893f,.014f,0xffd793);
            Ring(mesh,.885f,.012f,0xfff1ca);
            Ring(mesh,.8f,.01f,0xffebbc);
            Ring(mesh,.62f,.009f,0xf2c58d);
            Ring(mesh,.5f,.008f,0xcd9163);
            Ring(mesh,0f,.003f,0xa46b53);
        }

        private void Ring(VertexHelper mesh, float fraction, float depth, int color)
        {
            int start = mesh.currentVertCount;
            float radius = rectTransform.rect.width*.5f*fraction;
            for (int i=0; i<Sides; i++)
            {
                float angle = i * (Mathf.PI*2/Sides);
                var point = new Vector3(radius*Mathf.Cos(angle),radius*Mathf.Sin(angle),depth);
                mesh.AddVert(point,PosterInk.Ink(color),Vector2.zero);
                if (start == 0) continue;
                int a = start+i, b = start+(i+1)%Sides;
                mesh.AddTriangle(a-Sides,b-Sides,a);
                if (fraction > 0) mesh.AddTriangle(a,b-Sides,b);
            }
        }
    }
}
