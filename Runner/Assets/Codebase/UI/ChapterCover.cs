using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.UI
{
    public sealed class ChapterCover : RawImage
    {
        internal void Set(Texture2D atlas, int chapter)
        {
            texture = atlas;
            raycastTarget = false;
            // Sample inside the painted quarter, clear of its neighbours.
            float x = chapter % 2 == 0 ? 0 : .5f;
            float y = chapter < 2 ? .5f : 0;
            uvRect = new Rect(x+.004f, y+.006f, .492f, .488f);
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            CandyFace.Round(mesh,rectTransform.rect,31,0xffffff,0xffffff,uvRect);
        }
    }
}
