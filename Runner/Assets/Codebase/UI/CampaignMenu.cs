using System;
using Codebase.Data;
using CodeBase.Logic.Player;
using UnityEngine;
using UnityEngine.UI;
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
            Art(_page,16);
            var rail = Box(_page,"Menu",-548,0,716,1000);
            Paint(rail,Night,230);
            Paint(Box(rail,"Accent",-301,400,78,11),Coral);
            Label(rail,"R O A D    J O U R N A L",40,400,29,Gold);
            Label(rail,"RUNNER",0,263,144).fontStyle = FontStyle.BoldAndItalic;
            int next = Campaign.Next;
            Label(rail,$"STAGE  {next:00}     /     {StageCatalog.Names[next-1].ToUpperInvariant()}",0,127,34,Mint);
            ActionKey(rail,"Play","DRIVE     >>",0,9,586,()=>_start(next),true,121);
            ActionKey(rail,"Levels","LEVELS",0,-124,586,()=>Grid(false));
            ActionKey(rail,"Garage","GARAGE",-152,-245,281,Garage);
            ActionKey(rail,"Story","STORY",152,-245,281,()=>Grid(true));
            Score(rail,0,-391);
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

        private void Grid(bool gallery)
        {
            Clear(_page);
            _page = Overlay(_hud,gallery ? "Gallery" : "Routes",255);
            Art(_page,16,1);
            Overlay(_page,"Shade",224);
            ActionKey(_page,"Back","<  MENU",-733,413,241,Home,false,88);
            Label(_page,gallery ? "STORY GALLERY" : "SELECT LEVEL",0,411,62).fontStyle = FontStyle.BoldAndItalic;
            Score(_page,717,413);
            for (int chapter=0; chapter<4; chapter++)
            {
                int x = chapter*432-648;
                Label(_page,StageCatalog.Districts[chapter].ToUpperInvariant(),x,302,33,Gold);
                for (int i=1; i<=4; i++)
                    Card(chapter*4+i,x,377-185*i,gallery);
            }
        }

        private void Card(int level, int x, int y, bool gallery)
        {
            bool open = gallery ? Campaign.Completed(level) : Campaign.Open(level);
            string name = (gallery ? "Scene " : "Level ")+level.ToString("00");
            Action go = gallery ? () => StoryPlayer.Show(_hud,level) : () => _start(level);
            var card = ActionKey(_page,name,"",x,y,409,open ? go : null,false,164).transform;
            Art(Box(card,"Cover",-101,0,183,127),level,0,!open);
            Label(card,level.ToString("00"),94,32,60,open ? White : Muted);
            if (!open || gallery)
                Label(card,open ? "WATCH" : "LOCKED",94,-35,26,open ? Mint : Muted);
            else if (!Campaign.Completed(level))
                Label(card,"DRIVE  >>",94,-35,28,Mint);
            else
                for (int i=0; i<3; i++) Star(card,52+42*i,-35,i<Campaign.Score(Campaign.Awards[level-1]),40);
        }
    }
}
