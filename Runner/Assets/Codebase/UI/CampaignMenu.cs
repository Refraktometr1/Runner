using System;
using Codebase.Data;
using CodeBase.Logic.Player;
using UnityEngine;
using static CodeBase.UI.UiKit;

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

        private void Score(RectTransform parent, float x, float y)
        {
            Star(parent,x-96,y,true);
            Label(parent,$"{Campaign.Stars} / 48",x+35,y,42,Gold);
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
            Art(_page,16,1);
            Overlay(_page,"Shade",224);
            ActionKey(_page,"Back","<  MENU",-733,413,241,Home,false,88);
            Label(_page,"STORY GALLERY",0,411,62).fontStyle = FontStyle.BoldAndItalic;
            Score(_page,717,413);
            for (int chapter=0; chapter<4; chapter++)
            {
                int x = chapter*432-648;
                Label(_page,StageCatalog.Districts[chapter].ToUpperInvariant(),x,302,33,Gold);
                for (int i=1; i<=4; i++)
                    StoryCard(chapter*4+i,x,377-185*i);
            }
        }

        private void StoryCard(int level, int x, int y)
        {
            bool open = Campaign.Completed(level);
            string name = $"Scene {level:00}";
            Action go = () => StoryPlayer.Show(_hud,level);
            var card = ActionKey(_page,name,"",x,y,409,open ? go : null,false,164).transform;
            Art(Box(card,"Cover",-101,0,183,127),level,0,!open);
            Label(card,level.ToString("00"),94,32,60,open ? White : Muted);
            Label(card,open ? "WATCH" : "LOCKED",94,-35,26,open ? Mint : Muted);
        }
    }
}
