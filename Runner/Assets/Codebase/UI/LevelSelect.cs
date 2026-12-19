using System;
using Codebase.Data;
using UnityEngine;
using UnityEngine.UI;
using static CodeBase.UI.UiKit;
using static CodeBase.UI.SpringKit;

namespace CodeBase.UI
{
    internal static class LevelSelect
    {
        public static void Show(RectTransform root, Campaign progress, Action<int> drive, Action back)
        {
            Picture(Fill(root,"Meadow"),"SpringHills");
            var board = Box(root,"Chapters",0,0,1920,1080);
            var menu = Box(board,"Back",-738,414,242,98);
            Key(menu,CandyFace.Style.Tile,back);
            Caption(menu,"<  Menu",0,2,46,Cocoa,218);
            Picture(Box(board,"Select level",0,413,944,315),"SelectLevelTitle");
            Stars(board,progress.Stars,-222,-126);

            var atlas = Resources.Load<Texture2D>("Hud/ChapterViews");
            for (int chapter = 0; chapter < StageCatalog.Districts.Length; chapter++)
            {
                var column = Chapter(board,chapter,atlas);
                for (int i = 0; i < 4; i++)
                    Route(column,progress,chapter*4+i+1,i,drive);
            }
        }

        private static RectTransform Chapter(Transform board, int chapter, Texture2D atlas)
        {
            string district = StageCatalog.Districts[chapter];
            var panel = Box(board,district,chapter*438-657,-69,415,758);
            Plate(panel,CandyFace.Style.Tile).raycastTarget = false;
            var image = Box(panel,"Cover",0,251,385,224);
            image.gameObject.AddComponent<ChapterCover>().Set(atlas,chapter);

            var banner = Box(panel,"District",0,131,345,76);
            var face = banner.gameObject.AddComponent<RouteFace>();
            face.Look = RouteFace.Style.Banner;
            face.Chapter = chapter;
            face.raycastTarget = false;
            var caption = Caption(banner,district,0,1,47,White,328);
            OutlineWord(caption,RouteFace.Edge[chapter]);
            return panel;
        }

        private static void Route(Transform column, Campaign progress, int level, int row, Action<int> drive)
        {
            bool open = progress.Open(level);
            bool cleared = progress.Completed(level);
            bool ready = open && !cleared;
            var key = Box(column,$"Level {level:00}",0,22-row*111,380,97);
            var face = key.gameObject.AddComponent<RouteFace>();
            face.Chapter = StageCatalog.Chapter(level);
            face.Look = cleared ? RouteFace.Style.Replay : ready ? RouteFace.Style.Ready : RouteFace.Style.Locked;
            Bind(face,open ? () => drive(level) : null);

            int number = cleared ? White : ready ? 0xc95015 : 0x764b36;
            Caption(key,level.ToString("00"),-142,1,38,number,70);
            int ink = ready ? White : open ? Cocoa : 0x78513e;
            var label = Caption(key,StageCatalog.Names[level-1],cleared ? -6 : 6,1,36,ink,cleared ? 184 : 207);
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 25;
            label.resizeTextMaxSize = 36;
            if (ready) OutlineWord(label,0xb74417);
            if (cleared) Rating(key,Campaign.Score(progress.Awards[level-1]));
        }

        private static void Rating(Transform key, int stars)
        {
            for (int i=0; i<3; i++)
            {
                int x = 104+i*29;
                if (i < stars) Icon(key,3,x,1,32);
                else Star(key,x,1,false,28);
            }
        }

        private static void OutlineWord(Text text, int color)
        {
            var outline = text.gameObject.AddComponent<Outline>();
            outline.effectColor = PosterInk.Ink(color);
            outline.effectDistance = new Vector2(2,-3);
        }
    }
}
