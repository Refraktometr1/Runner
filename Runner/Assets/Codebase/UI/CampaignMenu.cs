using System;
using Codebase.Data;
using CodeBase.Logic.Player;
using UnityEngine;
using static CodeBase.UI.UiKit;
using static CodeBase.UI.SpringKit;

namespace CodeBase.UI
{
    internal sealed class CampaignMenu
    {
        private readonly Transform _hud;
        private readonly PlayerProgress _progress;
        private readonly PlayerVehicle _vehicle;
        private readonly Action<int> _start;
        private readonly Action _save;
        private RectTransform _page;
        private Campaign Campaign => _progress.Campaign;

        public CampaignMenu(Transform hud, PlayerProgress progress, PlayerVehicle vehicle,
            Action<int> start, Action save)
        {
            _hud = hud;
            _progress = progress;
            _vehicle = vehicle;
            _start = start;
            _save = save;
        }

        public void Home()
        {
            if (_page != null) Clear(_page);
            _page = Overlay(_hud,"Main menu",255);
            SpringMenu.Show(_page,Campaign,_start,Levels,Garage,Gallery);
        }

        private void Garage()
        {
            Clear(_page);
            GarageView.Show(_hud,_vehicle,_progress,_save,Home);
        }

        private void Levels()
        {
            Clear(_page);
            _page = Overlay(_hud,"Routes",255);
            LevelSelect.Show(_page,Campaign,_start,Home);
        }

        private void Gallery()
        {
            Clear(_page);
            _page = Overlay(_hud,"Gallery",255);
            Picture(Fill(_page,"Meadow"),"SpringHills");
            var book = Box(_page,"Album",0,0,1920,1080);
            Pill(book,"Back","<  Menu",-743,421,245,Home);
            Plate(Box(book,"Title",0,421,680,134),CandyFace.Style.Ribbon);
            Icon(book,2,-244,423,128);
            Caption(book,"Story gallery",54,426,74,Cocoa,514);
            Stars(book,Campaign.Stars,-217,-119);
            for (int chapter=0; chapter<4; chapter++)
            {
                int x = chapter*438-657;
                var column = Box(book,"Chapter",x,-65,416,797);
                Plate(column,CandyFace.Style.Tile);
                var tab = Box(column,"District",0,332,374,88);
                var face = tab.gameObject.AddComponent<RouteFace>();
                face.Look = RouteFace.Style.Banner;
                face.Chapter = chapter;
                Caption(tab,StageCatalog.Districts[chapter],0,3,46,White,350);
                for (int i=0; i<4; i++) StoryCard(column,chapter*4+i+1,202-i*163);
            }
        }

        private void StoryCard(RectTransform column, int level, int y)
        {
            bool open = Campaign.Completed(level);
            var card = Box(column,$"Scene {level:00}",0,y,378,149);
            Key(card,CandyFace.Style.Tile,open ? () => StoryPlayer.Show(_hud,level) : null);
            if (open)
            {
                var frame = Box(card,"Postcard",-74,0,181,107);
                JournalPicture.Create(frame,level,0);
            }
            else
            {
                Icon(card,2,-76,0,100);
                card.GetChild(0).GetComponent<UnityEngine.UI.RawImage>().color = new Color(1,1,1,.42f);
            }
            Caption(card,level.ToString("00"),90,23,52,Cocoa,129);
            Caption(card,open ? "Watch" : "Locked",90,-29,33,open ? 0x217757 : 0x955832,134);
        }
    }
}
