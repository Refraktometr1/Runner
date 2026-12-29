using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class Badge : MaskableGraphic
    {
        public bool IsStar;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect bounds = rectTransform.rect;
            if (IsStar)
            {
                mesh.AddVert(bounds.center,color,Vector2.zero);
                for (int i = 0; i < 10; i++)
                {
                    float angle = Mathf.PI * i / 5;
                    float r = bounds.width * (i % 2 == 0 ? .5f : .245f);
                    mesh.AddVert(bounds.center + new Vector2(Mathf.Sin(angle),Mathf.Cos(angle))*r,color,Vector2.zero);
                    mesh.AddTriangle(0,1+i,1+(i+1)%10);
                }
                return;
            }

            float w = bounds.width/2, h = bounds.height/2, cut = Mathf.Min(19, h/2);
            void Point(float x, float y) => mesh.AddVert(new Vector2(x,y),color,Vector2.zero);
            Point(-w,-h+cut);
            Point(-w,h);
            Point(w-cut,h);
            Point(w,h-cut);
            Point(w,-h);
            Point(-w+cut,-h);
            for (int i = 2; i < 6; i++) mesh.AddTriangle(0,i-1,i);
        }
    }
}
