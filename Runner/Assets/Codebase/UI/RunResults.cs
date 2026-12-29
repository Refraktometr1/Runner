using System;
using Codebase.Data;
using UnityEngine;
using static CodeBase.UI.UiKit;
using static CodeBase.UI.SpringKit;
using CodeBase.Infrastructure;

namespace CodeBase.UI
{
    internal sealed class RunResults
    {
        private readonly Transform _hud;
        private readonly int _level;
        private readonly Action<int> _go;

        public RunResults(Transform hud, int level, Action<int> go)
        {
            _hud = hud;
            _level = level;
            _go = go;
            var menu = Pill(hud,"Exit level","Menu",-706,-91,242,Home,false,96);
            SafeAnchor.Attach(menu,.5f,1);
        }

        private void Home() => _go(0);

        private RectTransform Sheet(string name, int width, int height)
        {
            DriveAudio.Current.StopDrive();
            var panel = Overlay(_hud,name,158);
            Plate(Box(panel,"Paper",0,0,width,height),CandyFace.Style.Tile);
            return panel;
        }

        public void Defeat()
        {
            var panel = Sheet("Defeat",1110,700);
            DriveAudio.Current.Result(false);
            Icon(panel,1,0,218,183);
            Caption(panel,"Out of hearts",0,67,97,0xb63e25,1000);
            Caption(panel,$"Level {_level:00}   •   {StageCatalog.Names[_level-1]}",0,-35,48,Cocoa,980);
            Caption(panel,"Follow the coin trails to dodge obstacles.",0,-110,39,Cocoa,970);
            Pill(panel,"Retry","Retry",225,-226,402,()=>_go(_level),true,129);
            Pill(panel,"Home","Main menu",-225,-226,402,Home,false,119);
        }

        public void Victory(int earned, int best, int stars, int coins, int total, bool first)
        {
            var panel = Sheet("Victory",1484,818);
            Caption(panel,$"Level {_level:00} complete!",0,288,93,0xae401b,1210);
            string[] goals = { "Finish", $"70% coins   •   {coins}/{total}", "No damage" };
            for (int i=0; i<3; i++)
            {
                int x = (i-1)*437;
                bool lit = (earned & (1<<i))!=0;
                if (lit) Icon(panel,3,x,108,191);
                else Star(panel,x,108,false,158);
                Caption(panel,goals[i],x,-23,38,Cocoa,427);
            }
            Caption(panel,$"Best   {Campaign.Score(best)} / 3       •       Total   {stars} / 48",0,-126,46,0x207456,1000);
            Pill(panel,"Home","Menu",-522,-271,271,Home);
            Pill(panel,"Replay","Retry",-233,-271,271,()=>_go(_level));
            Pill(panel,"Replay story","Story",56,-271,271,PlayStory);
            if (_level == Campaign.Count)
                Pill(panel,"Credits","Credits",432,-271,436,Credits,true,134);
            else
                Pill(panel,"Next level","Next level  »",432,-271,436,()=>_go(_level+1),true,134);
            if (first) StoryPlayer.Show(_hud,_level,() => Celebrate(panel,true));
            else Celebrate(panel,false);
        }

        private void Celebrate(RectTransform panel, bool first)
        {
            DriveAudio.Current.Result(true);
            if (first && _level == Campaign.Count) Credits();
            else Confetti.Drop(panel);
        }

        private void PlayStory() => StoryPlayer.Show(_hud,_level,_level == Campaign.Count ? Credits : null);

        private void Credits() => StoryPlayer.Credits(_hud,Home);
    }
}
