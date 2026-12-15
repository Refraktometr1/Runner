using System;
using UnityEngine;
using UnityEngine.UI;
using static CodeBase.UI.UiKit;

namespace CodeBase.UI
{
    internal static class SpringKit
    {
        internal const int Cocoa = 0x602e1d;

        internal static void Stars(RectTransform root, int stars, float x = -192, float y = -100)
        {
            var panel = Box(root,"Stars",x,y,246,89);
            panel.anchorMin = panel.anchorMax = Vector2.one;
            Plate(panel,CandyFace.Style.Ribbon);
            Icon(panel,3,-80,3,89);
            Caption(panel,$"{stars} / 48",36,2,45,Cocoa,159);
        }

        internal static Text Caption(Transform parent, string value, int x, int y, int size, int tint, int width)
        {
            var text = Label(parent,value,x,y,size,tint,width);
            text.font = Resources.Load<Font>("Hud/LilitaOne-Regular");
            text.fontStyle = FontStyle.Normal;
            return text;
        }

        internal static RawImage Picture(RectTransform frame, string file)
        {
            var picture = frame.gameObject.AddComponent<RawImage>();
            picture.texture = Resources.Load<Texture2D>("Hud/"+file);
            picture.raycastTarget = false;
            return picture;
        }

        internal static void Icon(Transform parent, int index, int x, int y, int size)
        {
            var icon = Picture(Box(parent,"Icon",x,y,size,size),"TravelIcons");
            // Four 543-pixel squares across a 2172 x 724 transparent strip.
            icon.uvRect = new Rect(.25f*index,.125f,.25f,.75f);
        }

        internal static CandyFace Plate(RectTransform frame, CandyFace.Style style)
        {
            var plate = frame.gameObject.AddComponent<CandyFace>();
            plate.Look = style;
            plate.raycastTarget = style != CandyFace.Style.Ribbon;
            return plate;
        }

        internal static void Key(RectTransform frame, CandyFace.Style style, Action action)
        {
            Bind(Plate(frame,style),action);
        }

        internal static void Bind(Graphic face, Action action)
        {
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            var colors = button.colors;
            colors.highlightedColor = Color.white;
            colors.disabledColor = Color.white;
            colors.pressedColor = new Color(1f,.82f,.63f);
            colors.fadeDuration = .07f;
            button.colors = colors;
            button.interactable = action != null;
            if (action != null) button.onClick.AddListener(action.Invoke);
        }
    }
}
