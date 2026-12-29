using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.UI
{
    public sealed class JournalPicture : RawImage
    {
        private Rect _page;
        private Vector2 _focus;

        internal static JournalPicture Create(RectTransform parent, int level, int page)
        {
            var frame = UiKit.Fill(parent,page == 0 ? "Departure" : "Arrival");
            var art = frame.gameObject.AddComponent<JournalPicture>();
            art.raycastTarget = false;
            art.SetPage(level,page);
            if (page == 1) art.color = new Color(1,1,1,0);
            return art;
        }

        private void SetPage(int level, int page)
        {
            // The opening has two full paintings. The finale has two stacked panoramas.
            string sheet;
            if (level == 1)
            {
                sheet = page == 0 ? "FirstLight" : "LastTurn";
                _page = new Rect(0,0,1,1);
            }
            else if (level == 16)
            {
                sheet = "16";
                _page = new Rect(0,(1-page)*.5f,1,.5f);
            }
            else
            {
                // Each pair of stops shares a sheet. Read across the top row first.
                sheet = (level - level%2).ToString("00");
                _page = new Rect(page*.5f,level%2 == 0 ? .5f : 0,.5f,.5f);
            }
            _focus = new Vector2(.5f,page == 0 ? .17f : .65f);
            if (level == 16 && page == 0) _focus.x = .24f; // Parked car on the left.
            if (level == 14 && page == 1) _focus = new Vector2(.08f,1f); // Bird atop the signal.
            texture = Resources.Load<Texture2D>("Hud/Journal"+sheet);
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

            // Keep the wheels in frame on wide phones and sample clear of neighbouring paintings.
            float w = _page.width - 8f/texture.width;
            float h = _page.height - 8f/texture.height;
            float ratio = frame.width * h * texture.height / (frame.height * w * texture.width);
            float width = w*Mathf.Min(ratio,1);
            float height = h*Mathf.Min(1/ratio,1);
            float x = _page.x+4f/texture.width+(w-width)*_focus.x;
            float y = _page.y+4f/texture.height+(h-height)*_focus.y;
            uvRect = new Rect(x,y,width,height);
        }
    }
}
