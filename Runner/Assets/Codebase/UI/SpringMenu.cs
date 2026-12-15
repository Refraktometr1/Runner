using System;
using Codebase.Data;
using UnityEngine;
using UnityEngine.UI;
using static CodeBase.UI.UiKit;

namespace CodeBase.UI
{
    internal static class SpringMenu
    {
        private const int Cocoa = 0x602e1d;

        public static void Show(RectTransform root, Campaign progress, Action<int> drive,
            Action levels, Action garage, Action story)
        {
            var art = Fill(root,"Spring drive").gameObject.AddComponent<MenuLandscape>();
            art.raycastTarget = false;
            art.SetPicture(Resources.Load<Texture2D>("Hud/SpringDrive"));
            var group = Box(root,"Menu",0,0,560,900);
            group.anchorMin = group.anchorMax = new Vector2(.184f,.5f);

            var title = Box(group,"Runner",43,315,684,228);
            Picture(title,"RunnerTitle");
            int stage = progress.Next;
            var tag = Box(group,"Stage",0,86,524,88);
            Plate(tag,CandyFace.Style.Ribbon);
            var location = Caption(tag,$"Stage {stage:00}   •   {StageCatalog.Names[stage-1]}",0,2,42,Cocoa,475);
            location.horizontalOverflow = HorizontalWrapMode.Wrap;
            location.resizeTextForBestFit = true;
            location.resizeTextMinSize = 29;
            location.resizeTextMaxSize = 42;

            Drive(group,()=>drive(stage));
            Tile(group,"Levels",0,levels);
            Tile(group,"Garage",1,garage);
            Tile(group,"Story",2,story);
            Stars(root,progress.Stars);
        }

        private static void Drive(RectTransform parent, Action start)
        {
            var play = Box(parent,"Play",0,-80,548,160);
            Key(play,CandyFace.Style.Drive,start);
            var word = Caption(play,"Drive!",0,5,99,0xfffdf1,470);
            var shade = word.gameObject.AddComponent<Shadow>();
            shade.effectDistance = new Vector2(0,-5);
            shade.effectColor = PosterInk.Ink(0xb6421a);
            var border = word.gameObject.AddComponent<Outline>();
            border.effectDistance = new Vector2(2,2);
            border.effectColor = PosterInk.Ink(0xc64a1c);
        }

        private static void Tile(RectTransform parent, string name, int index, Action action)
        {
            var tile = Box(parent,name,(index-1)*192,-299,171,178);
            Key(tile,CandyFace.Style.Tile,action);
            Icon(tile,index,0,25,106);
            Caption(tile,name,0,-47,40,Cocoa,164);
        }

        private static void Stars(RectTransform root, int stars)
        {
            var panel = Box(root,"Stars",-192,-100,246,89);
            panel.anchorMin = panel.anchorMax = Vector2.one;
            Plate(panel,CandyFace.Style.Ribbon);
            Icon(panel,3,-80,3,89);
            Caption(panel,$"{stars} / 48",36,2,45,Cocoa,159);
        }

        private static Text Caption(Transform parent, string value, int x, int y, int size, int tint, int width)
        {
            var text = Label(parent,value,x,y,size,tint,width);
            text.font = Resources.Load<Font>("Hud/LilitaOne-Regular");
            text.fontStyle = FontStyle.Normal;
            return text;
        }

        private static RawImage Picture(RectTransform frame, string file)
        {
            var picture = frame.gameObject.AddComponent<RawImage>();
            picture.texture = Resources.Load<Texture2D>("Hud/"+file);
            picture.raycastTarget = false;
            return picture;
        }

        private static void Icon(Transform parent, int index, int x, int y, int size)
        {
            var icon = Picture(Box(parent,"Icon",x,y,size,size),"TravelIcons");
            // Four 543-pixel squares across a 2172 x 724 transparent strip.
            icon.uvRect = new Rect(.25f*index,.125f,.25f,.75f);
        }

        private static CandyFace Plate(RectTransform frame, CandyFace.Style style)
        {
            var plate = frame.gameObject.AddComponent<CandyFace>();
            plate.Look = style;
            plate.raycastTarget = style != CandyFace.Style.Ribbon;
            return plate;
        }

        private static void Key(RectTransform frame, CandyFace.Style style, Action action)
        {
            var face = Plate(frame,style);
            var button = frame.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            var colors = button.colors;
            colors.highlightedColor = Color.white;
            colors.pressedColor = new Color(1f,.82f,.63f);
            colors.fadeDuration = .07f;
            button.colors = colors;
            button.onClick.AddListener(action.Invoke);
        }
    }
}
