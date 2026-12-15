using System;
using UnityEngine;
using UnityEngine.UI;
using static CodeBase.UI.PosterInk;

namespace CodeBase.UI
{
    internal static class UiKit
    {
        public const int Night = 0x13172d, Slate = 0x303453, Gold = 0xffcf62, Coral = 0xff7557;
        public const int White = 0xfff9ea, Muted = 0xb6bdd6, Mint = 0x64e2cf;

        public static RectTransform Box(Transform parent, string name, float x, float y, float w, float h)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.gameObject.layer = parent.gameObject.layer;
            rect.SetParent(parent, false);
            rect.sizeDelta = new Vector2(w,h);
            rect.anchoredPosition = new Vector2(x,y);
            return rect;
        }

        public static RectTransform Fill(Transform parent, string name)
        {
            var panel = Box(parent, name, 0,0,0,0);
            panel.anchorMin = Vector2.zero;
            panel.anchorMax = Vector2.one;
            return panel;
        }

        public static void Paint(RectTransform rect, int color, byte alpha = 255, bool block = false)
        {
            var image = rect.gameObject.AddComponent<Image>();
            var tint = Ink(color);
            tint.a = alpha;
            image.color = tint;
            image.raycastTarget = block;
        }

        public static RectTransform Overlay(Transform parent, string name, byte alpha = 212)
        {
            var overlay = Fill(parent, name);
            Paint(overlay, Night, alpha, true);
            return overlay;
        }

        public static StagePoster Art(Transform parent, int level, int panel = 0, bool locked = false)
        {
            var frame = Fill(parent,"Illustration");
            frame.gameObject.AddComponent<RectMask2D>();
            var art = Fill(frame,"Landscape").gameObject.AddComponent<StagePoster>();
            art.Set(level,panel,locked);
            return art;
        }

        public static Text Label(Transform parent, string value, float x, float y, int size,
            int tint = White, float width = 860, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var label = Box(parent,"Label",x,y,width,size*1.65f).gameObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = size;
            label.fontStyle = FontStyle.Bold;
            label.alignment = align;
            label.text = value;
            label.color = Ink(tint);
            label.raycastTarget = false;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            return label;
        }

        public static Button ActionKey(Transform parent, string name, string title, float x, float y,
            float width, Action action, bool main = false, float height = 100)
        {
            var rect = Box(parent,name,x,y,width,height);
            var face = rect.gameObject.AddComponent<Badge>();
            face.color = Ink(main ? Gold : Slate);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            button.interactable = action != null;
            if (action != null) button.onClick.AddListener(action.Invoke);
            if (title.Length > 0)
                Label(rect,title,0,0,main ? 42 : 34, main ? Night : White,width);
            return button;
        }

        public static void Star(Transform parent, float x, float y, bool lit, float width = 52)
        {
            var star = Box(parent,"Star",x,y,width,width).gameObject.AddComponent<Badge>();
            star.IsStar = true;
            star.color = Ink(lit ? Gold : 0x565975);
            star.raycastTarget = false;
        }

        public static void Clear(RectTransform panel)
        {
            panel.gameObject.SetActive(false);
            UnityEngine.Object.Destroy(panel.gameObject);
        }
    }
}
