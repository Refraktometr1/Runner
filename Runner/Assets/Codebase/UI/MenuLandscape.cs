using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.UI
{
    public sealed class MenuLandscape : RawImage
    {
        internal void SetPicture(Texture2D picture)
        {
            texture = picture;
            Fit();
        }

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();
            Fit();
        }

        private void Fit()
        {
            var frame = rectTransform.rect;
            if (!texture || frame.width <= 0 || frame.height <= 0) return;
            float ratio = frame.width * texture.height / (frame.height * texture.width);
            // Keep the driver's ears and wheels in view on wide phones.
            float width = Mathf.Clamp(ratio,.91f,1);
            float height = Mathf.Clamp(1/ratio,.84f,1);
            uvRect = new Rect(0,(1-height)*.34f,width,height);
        }
    }
}
