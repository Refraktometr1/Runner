using System;
using Codebase.Data;
using UnityEngine;
using UnityEngine.UI;
using static CodeBase.UI.UiKit;
using static CodeBase.UI.SpringKit;

namespace CodeBase.UI
{
    internal static class SpringMenu
    {
        public static void Show(RectTransform root, Campaign progress, Action<int> drive,
            Action levels, Action garage, Action story)
        {
            var art = Fill(root,"Spring drive").gameObject.AddComponent<MenuLandscape>();
            art.raycastTarget = false;
            art.SetPicture(Resources.Load<Texture2D>("Hud/SpringDrive"));
            var group = Box(root,"Menu",0,0,560,900);
            SafeAnchor.Attach(group,.184f,.5f);

            var title = Box(group,TravelJournal.Title,40,310,662,271);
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
            SettingsPanel.Add(root);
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
    }
}
